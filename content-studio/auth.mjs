import {randomBytes,createHash,timingSafeEqual} from "node:crypto";
const token = ()=>randomBytes(32).toString("hex");
const hash = s=>createHash("sha256").update(s).digest("hex");
const same = (a,b)=>timingSafeEqual(Buffer.from(hash(a)),Buffer.from(hash(b)));
const name = "__Host-studio";
const cookie = (id,ttl)=>name+"="+id+"; Secure; HttpOnly; SameSite=Strict; Path=/; Max-Age="+ttl;
const sessionId = req=>hash(req.headers.get("cookie")?.match(/(?:^|; *)__Host-studio=([a-f0-9]{64})(?:;|$)/)?.[1] || "");
async function derive(password,salt){
  const enc = new TextEncoder();
  const key = await crypto.subtle.importKey("raw",enc.encode(password),"PBKDF2",false,["deriveBits"]);
  return Buffer.from(await crypto.subtle.deriveBits({name:"PBKDF2",hash:"SHA-256",salt:enc.encode(salt),iterations:100000},key,256)).toString("hex");
}
async function init(db){
  await db.batch([
    "CREATE TABLE IF NOT EXISTS members(username TEXT PRIMARY KEY,salt TEXT,digest TEXT,device TEXT UNIQUE)",
    "CREATE TABLE IF NOT EXISTS sessions(id TEXT PRIMARY KEY,username TEXT,expires INTEGER)",
    "CREATE TABLE IF NOT EXISTS attempts(ip TEXT PRIMARY KEY,n INTEGER,untilTime INTEGER)"
  ].map(sql=>db.prepare(sql)));
}
export async function authorize(req,env,path,json,error){
  const db=env.DB, now=Date.now();
  if(path.startsWith("/api/game") && !req.headers.has("cookie")){
    const key=req.headers.get("authorization")?.match(/^Bearer (\S{32,256})$/)?.[1];
    if(!key || req.method!=="GET") return error(401,"Cần khóa đồng bộ.");
    if(same(key,env.GAME_SYNC_TOKEN)) return "sync";
    await init(db);
    return await db.prepare("SELECT 1 FROM members WHERE device=?").bind(hash(key)).first() ? "sync" : error(401,"Khóa không hợp lệ.");
  }
  if(!path.startsWith("/api/auth/") && !req.headers.has("cookie")) return null;
  await init(db);
  if(path.startsWith("/api/auth/")){
    if(req.method!=="POST" || req.headers.get("origin")!==new URL(req.url).origin || req.headers.get("x-studio-write")!=="1")
      return error(403,"Yêu cầu không hợp lệ.");
    if(path==="/api/auth/logout"){
      await db.prepare("DELETE FROM sessions WHERE id=?").bind(sessionId(req)).run();
      return json({},200,{"Set-Cookie":cookie("",0)});
    }
    const register=path==="/api/auth/register";
    if(!register && path!=="/api/auth/login") return error(404,"Không tìm thấy.");
    if(!req.headers.has("content-length") || Number(req.headers.get("content-length"))>4096) return error(413,"Yêu cầu quá dài.");
    const body=await req.json().catch(()=>null);
    const username=typeof body?.username==="string"?body.username.trim().toLowerCase():"";
    const password=body?.password;
    if(!/^[a-z0-9_.-]{3,32}$/.test(username)) return error(422,"Tên gồm 3–32 chữ cái không dấu, số hoặc . _ -");
    if(typeof password!=="string" || [...password].length<6 || password.length>128 || !password.trim()) return error(422,"Mật khẩu cần từ 6 đến 128 ký tự.");
    const ip=hash(req.headers.get("cf-connecting-ip")||"local");
    const rate=await db.prepare("INSERT INTO attempts VALUES (?,1,?) ON CONFLICT(ip) DO UPDATE SET n=CASE WHEN untilTime<=? THEN 1 ELSE n+1 END, untilTime=CASE WHEN untilTime<=? THEN excluded.untilTime ELSE untilTime END RETURNING n").bind(ip,now+60000,now,now).first();
    if(rate.n>12) return error(429,"Thử lại sau một phút.");
    let valid=false;
    if(register){
      if(password!==body.confirm) return error(422,"Mật khẩu nhập lại chưa khớp.");
      const salt=token();
      if(username==="admin" || !(await db.prepare("INSERT OR IGNORE INTO members(username,salt,digest) VALUES(?,?,?)").bind(username,salt,await derive(password,salt)).run()).meta.changes)
        return error(409,"Tên tài khoản đã được sử dụng.");
      valid=true;
    }else if(username==="admin") valid=same(password,env.STUDIO_PASSWORD);
    else {
      const row=await db.prepare("SELECT salt,digest FROM members WHERE username=?").bind(username).first();
      valid=same(await derive(password,row?.salt||token()),row?.digest||"");
    }
    if(!valid) return error(401,"Tên tài khoản hoặc mật khẩu chưa đúng.");
    const id=token(), ttl=43200;
    await db.batch([db.prepare("DELETE FROM sessions WHERE expires<=? OR id=?").bind(now,sessionId(req)),
      db.prepare("DELETE FROM attempts WHERE untilTime<=?").bind(now),
      db.prepare("INSERT INTO sessions VALUES(?,?,?)").bind(hash(id),username,now+ttl*1000)]);
    return json({username},200,{"Set-Cookie":cookie(id,ttl)});
  }
  return (await db.prepare("SELECT username FROM sessions WHERE id=? AND expires>?").bind(sessionId(req),now).first())?.username;
}
