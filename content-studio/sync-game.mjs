import { homedir } from "node:os";
import { join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { mkdir, readFile, writeFile, rename, rm, copyFile } from "node:fs/promises";
import { randomUUID } from "node:crypto";
import { parseEnv } from "node:util";
import { validateCatalog } from "./public/schema.mjs";
import { validateGuardians } from "./guardian-schema.mjs";

export async function sync(origin, token, folder, request = fetch) {
  const url = new URL(origin);
  if ((url.protocol !== "https:" && !(url.protocol === "http:" && url.hostname === "127.0.0.1")) ||
      url.username || url.password || url.search || url.hash || url.pathname !== "/")
    throw new Error("Nhập địa chỉ HTTPS gốc của Studio.");
  if (!token || token.length < 32) throw new Error("Thiếu GAME_SYNC_TOKEN.");
  const response = await request(new URL("/api/game",url), {
    headers:{Authorization:"Bearer "+token},redirect:"error",signal:AbortSignal.timeout(30000)
  });
  if (!response.ok) throw new Error("Không đồng bộ được. HTTP " + response.status);
  const data = await response.json();
  const files = [];
  if (data.learning) {
    const {publishedAt,...catalog} = data.learning;
    if (!Number.isFinite(Date.parse(publishedAt)) || validateCatalog(catalog))
      throw new Error("Bộ bài học không hợp lệ.");
    files.push(["StudioLearning.json",data.learning]);
  }
  if (data.guardians) {
    if (!validateGuardians(data.guardians) || !Number.isSafeInteger(data.guardians.revision))
      throw new Error("Bộ nhiệm vụ không hợp lệ.");
    files.push(["StudioGuardians.json",data.guardians]);
  }
  if (!files.length) return [];
  await mkdir(folder,{recursive:true});
  const run = randomUUID();
  const changes = [];
  // Audio is immutable. Finish every new recording before installing its catalog.
  const keys = new Set((data.learning?.activities ?? []).filter(a=>a.skill==="Listening").map(a=>a.audio));
  for(const id of keys){
    const file=join(folder,"studio-"+id+".pcm");
    const previous=await readFile(file).catch(e=>{if(e.code!=="ENOENT")throw e;return null});
    if(previous && previous.length>=16000 && previous.length<=1440000 && previous.length%2===0)continue;
    const clip=await request(new URL("/api/game/audio/"+id,url),{
      headers:{Authorization:"Bearer "+token},redirect:"error",signal:AbortSignal.timeout(30000)
    });
    if(!clip.ok || clip.headers.get("content-type")!=="application/octet-stream")throw Error("Không tải được bản ghi.");
    const bytes=Buffer.from(await clip.arrayBuffer());
    if(bytes.length<16000 || bytes.length>1440000 || bytes.length%2)throw Error("Bản ghi không hợp lệ.");
    const tmp=file+"."+run+".tmp";
    try{await writeFile(tmp,bytes,{flag:"wx"});await rename(tmp,file)}
    finally{await rm(tmp,{force:true})}
  }
  for (const [name,value] of files) {
    const file = join(folder,name);
    const raw = JSON.stringify(value,null,2)+"\n";
    if (name === "StudioGuardians.json" && Buffer.byteLength(raw)>262144)
      throw new Error("Nhiệm vụ vượt giới hạn của game.");
    const old = await readFile(file,"utf8").catch(e=>{if (e.code!=="ENOENT") throw e;return null;});
    if (old === raw) continue;
    changes.push({name,file,raw,old,tmp:file+"."+run+".tmp"});
  }
  const committed = [];
  try {
    for (const item of changes) {
      await writeFile(item.tmp,item.raw,{flag:"wx"});
      if (item.old !== null) await copyFile(item.file,item.file+".bak");
    }
    for (const item of changes) {
      await rename(item.tmp,item.file);
      committed.push(item);
    }
  } catch (err) {
    for (const item of committed) {
      if (item.old === null) await rm(item.file,{force:true});
      else await copyFile(item.file+".bak",item.file);
    }
    throw err;
  } finally {
    for (const item of changes) await rm(item.tmp,{force:true});
  }
  return committed.map(item=>item.name);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  try {
    const token = process.env.GAME_SYNC_TOKEN ||
      parseEnv(await readFile(new URL(".dev.vars",import.meta.url),"utf8")).GAME_SYNC_TOKEN;
    const folder = join(homedir(),"AppData","LocalLow","English Adventure","English Adventure World");
    const changed = await sync(process.argv[2],token,folder);
    console.log(changed.length ? "Đã cập nhật "+changed.join(", ")+". Mở lại game." : "Không có nội dung mới.");
  } catch (e) { console.error(e.message); process.exitCode = 1; }
}
