import {Buffer} from "node:buffer";
import {progress} from "./progress.mjs";
import { authorize } from "./auth.mjs";
import { assistRequest, makeAssistant } from "./assist.mjs";
import { emptyCatalog, validateCatalog } from "./public/schema.mjs";
import { initialGuardians, validateGuardians } from "./guardian-schema.mjs";
import base from "../Assets/_Project/Resources/GuardianQuests.json";

const headers = {
  "Cache-Control":"private, no-store",
  "X-Content-Type-Options":"nosniff",
  "Referrer-Policy":"no-referrer",
  "Content-Security-Policy":"default-src 'none'; script-src 'self'; style-src 'self'; img-src 'self'; media-src 'self' blob:; connect-src 'self'; frame-ancestors 'none'; base-uri 'none'; form-action 'self'",
};
const json = (data,status=200,extra={}) => Response.json(data,{status,headers:{...headers,...extra}});
const error = (status,message) => json({message},status);
const conflict = () => error(409,"Bản nháp đã thay đổi. Tải lại trước khi lưu.");
const seed = {learning:emptyCatalog(), guardians:initialGuardians(base)};
const create = "CREATE TABLE IF NOT EXISTS studio (kind TEXT, slot TEXT, revision INTEGER NOT NULL, body TEXT NOT NULL, PRIMARY KEY(kind,slot))";

async function state(db,kind,aiAvailable) {
  const {results} = await db.prepare("SELECT slot,body FROM studio WHERE kind=?").bind(kind).all();
  const entries = Object.fromEntries(results.map(r=>[r.slot,JSON.parse(r.body)]));
  const draft = entries.draft ?? seed[kind];
  const published = entries.live ?? null;
  return kind === "guardians" ? {draft,published:published?.revision ?? null} : {draft,published,aiAvailable};
}

async function api(req,env,path,sync) {
  const {method} = req;
  const db = env.DB;
  const assist = makeAssistant(env,async (url,options)=>{
    const resp=await fetch(url,{...options,redirect:"manual"});
    if(resp.status===400){
      const msg=(await resp.json().catch(()=>null))?.error?.message ?? "";
      const reason=/location/i.test(msg)?"Khu vực chưa được hỗ trợ":/key/i.test(msg)?"Kiểm tra khóa AI":/schema/i.test(msg)?"Cấu trúc đề":"Yêu cầu không hợp lệ";
      throw Object.assign(new Error(),{name:reason});
    }
    return resp;
  });
  if (method !== "GET" && (req.headers.get("origin") !== new URL(req.url).origin ||
      req.headers.get("x-studio-write") !== "1")) return error(403,"Nguồn yêu cầu không hợp lệ.");
  await db.prepare(create).run();
  const audioTable="CREATE TABLE IF NOT EXISTS audio (id TEXT PRIMARY KEY,pcm TEXT NOT NULL)";
  if(path==="/api/audio" && method==="POST"){
    if(req.headers.get("content-type")!=="application/octet-stream")return error(415,"Cần dữ liệu âm thanh.");
    const size=Number(req.headers.get("content-length"));
    if(!Number.isInteger(size)||size<16000||size>1440000||size%2)return error(413,"Âm thanh cần dài 0,5–45 giây.");
    const pcm=await req.arrayBuffer();
    if(pcm.byteLength!==size || !new Int16Array(pcm).some(x=>Math.abs(x)>32))return error(422,"Không có tín hiệu âm thanh.");
    await db.prepare(audioTable).run();
    const id=crypto.randomUUID();
    await db.prepare("INSERT INTO audio VALUES(?,?)").bind(id,Buffer.from(pcm).toString("base64")).run();
    return json({id},201);
  }
  if(method==="GET" && (path.startsWith("/api/game/audio/")||path.startsWith("/api/audio/"))){
    const id=path.split("/").pop();
    if(sync){
      const row=await db.prepare("SELECT body FROM studio WHERE kind='learning' AND slot='live'").first();
      if(!row||!JSON.parse(row.body).activities?.some(a=>a.audio===id))return error(404,"Chưa xuất bản.");
    }
    const clip=await db.prepare("SELECT pcm FROM audio WHERE id=?").bind(id).first("pcm");
    return clip?new Response(Buffer.from(clip,"base64"),{headers:{...headers,"Content-Type":"application/octet-stream"}}):error(404,"Không tìm thấy âm thanh.");
  }
  if (sync) {
    if (path !== "/api/game") {
      const kind = path.split("/")[3];
      if (!["learning","guardians"].includes(kind)) return error(404,"Không tìm thấy.");
      const row=await db.prepare("SELECT body FROM studio WHERE slot='live' AND kind=?").bind(kind).first();
      return row ? json(JSON.parse(row.body)) : new Response(null,{status:204,headers});
    }
    const {results} = await db.prepare("SELECT kind,body FROM studio WHERE slot='live'").all();
    return json(Object.fromEntries(results.map(r=>[r.kind,JSON.parse(r.body)])));
  }
  const kind = path.startsWith("/api/guardians") ? "guardians" : "learning";
  if (method === "GET") {
    if (path === "/api/state" || path === "/api/guardians") return json(await state(db,kind,!!assist));
    if (path === "/api/export") {
      const {published} = await state(db,kind,false);
      return published ? json(published,200,{"Content-Disposition":"attachment; filename=StudioLearning.json"}) :
        error(404,"Chưa có nội dung xuất bản.");
    }
    return error(404,"Không tìm thấy.");
  }
  if (req.headers.get("content-type")?.split(";")[0] !== "application/json") return error(415,"Cần dữ liệu JSON.");
  const max = 1800000;
  if (Number(req.headers.get("content-length")) > max) return error(413,"Dữ liệu quá lớn.");
  const chunks = [];
  let bytes = 0;
  for await (const chunk of req.body ?? []) {
    bytes += chunk.byteLength;
    if (bytes > max) return error(413,"Dữ liệu quá lớn.");
    chunks.push(chunk);
  }
  let body;
  try { body = JSON.parse(await new Blob(chunks).text()); }
  catch { return error(400,"Dữ liệu JSON không hợp lệ."); }
  if (path === "/api/assist" && method === "POST") {
    if (!assist) return error(503,"Chưa cấu hình AI.");
    const input = assistRequest(body);
    if (!input) return error(422,"Kiểm tra chủ đề, nhóm tuổi và mục tiêu.");
    try { return json({entry:await assist(input)}); }
    catch (e) {
      const reason=e.message?.match(/HTTP [0-9]{3}/)?.[0] ?? e.name;
      return error(502,"AI chưa trả về bản nháp dùng được (" + reason + ").");
    }
  }
  const save = method === "PUT" && ["/api/draft","/api/guardians"].includes(path);
  const publish = method === "POST" && ["/api/publish","/api/guardians/publish"].includes(path);
  if (!save && !publish) return error(404,"Không tìm thấy.");
  if (!Number.isSafeInteger(body?.revision) || body.revision < 0) return conflict();
  const current = (await state(db,kind,false)).draft;
  if (current.revision !== body.revision) return conflict();
  if (save) {
    const problem = kind === "learning" ? validateCatalog(body) :
      !validateGuardians(body) || bytes > 250000 ? "Kiểm tra các nhiệm vụ và đáp án." : null;
    if (problem) return error(422,problem);
    if(kind==="learning" && body.activities?.some(a=>a.audio)){
      await db.prepare(audioTable).run();
      const ids=[...new Set(body.activities.filter(a=>a.audio).map(a=>a.audio))];
      const rows=await db.prepare("SELECT COUNT(*) AS n FROM audio WHERE id IN ("+ids.map(()=>"?").join(",")+")").bind(...ids).first();
      if(rows.n!==ids.length)return error(422,"Có bài nghe chưa tải âm thanh lên.");
    }
  }
  const next = save ? {...body,revision:body.revision+1} : kind === "learning" ?
    {...current,publishedAt:new Date().toISOString()} : current;
  // Only commit when the draft revision is still current, including the first save.
  const result = await db.prepare(`INSERT INTO studio(kind,slot,revision,body)
    SELECT ?,?,?,? WHERE COALESCE((SELECT revision FROM studio WHERE kind=? AND slot='draft'),0)=?
    ON CONFLICT(kind,slot) DO UPDATE SET revision=excluded.revision,body=excluded.body`)
    .bind(kind,save?"draft":"live",next.revision,JSON.stringify(next),kind,body.revision).run();
  if (result.meta.changes !== 1) return conflict();
  return json(await state(db,kind,!!assist));
}

export default {
  async fetch(req,env) {
    const url = new URL(req.url);
    if (url.protocol !== "https:" && !["127.0.0.1","localhost","[::1]"].includes(url.hostname))
      return error(403,"Hãy dùng HTTPS.");
    if (![env.STUDIO_PASSWORD,env.GAME_SYNC_TOKEN].every(x=>x?.length>=32) || env.GAME_SYNC_TOKEN===env.STUDIO_PASSWORD)
      return error(503,"Kiểm tra khóa dịch vụ.");
    try {
      const path=url.pathname;
      const open=["/login.html","/account.css","/account.mjs","/learning-report.mjs","/forest.png"].includes(path);
      if(!open){
        const user=await authorize(req,env,path,json,error);
        if(user instanceof Response) return user;
        if(path.startsWith("/api/game")) {
          if (!user || req.method!=="GET") return error(401,"Cần đăng nhập.");
          return await api(req,env,path,true);
        }
        if(path.startsWith("/api/")){
          if(!user) return error(401,"Cần đăng nhập.");
          if(path==="/api/progress") return await progress(req,env.DB,user,json,error);
          if(path==="/api/me") return json({username:user});
          if(user!=="admin") return error(403,"Cần quyền quản trị.");
          return await api(req,env,path,false);
        }
        if(!user) url.pathname="/login.html";
        else if(user!=="admin") url.pathname="/account.html";
        else if(path==="/") url.pathname="/index.html";
      }
      if (!["GET","HEAD"].includes(req.method)) return error(405,"Phương thức không hỗ trợ.");
      if (url.pathname === "/") url.pathname = "/index.html";
      const res = await env.ASSETS.fetch(new Request(url,{method:req.method}));
      const page = new Response(res.body,res);
      for (const [k,v] of Object.entries(headers)) page.headers.set(k,v);
      return page;
    } catch { return error(500,"Không thể đọc hoặc lưu dữ liệu. Kiểm tra kết nối D1."); }
  },
};
