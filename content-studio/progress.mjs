// Account identity comes only from the authenticated session.
export async function progress(req,db,user,json,error){
  if(req.method!=="GET" && req.method!=="PUT") return error(405,"Phương thức không hỗ trợ.");
  await db.prepare("CREATE TABLE IF NOT EXISTS progress (username TEXT PRIMARY KEY,revision INTEGER NOT NULL,body TEXT NOT NULL,updated INTEGER NOT NULL)").run();
  if(req.method==="GET"){
    const row=await db.prepare("SELECT body,updated FROM progress WHERE username=?").bind(user).first();
    return json(row ? {...JSON.parse(row.body),updated:row.updated} : {revision:0,active:0,items:[],updated:0});
  }
  if(req.headers.get("origin")!==new URL(req.url).origin || req.headers.get("x-studio-write")!=="1")
    return error(403,"Nguồn yêu cầu không hợp lệ.");
  if(req.headers.get("content-type")?.split(";")[0]!=="application/json") return error(415,"Cần dữ liệu JSON.");
  const limit=1500000;
  if(!req.headers.has("content-length") || Number(req.headers.get("content-length"))>limit) return error(413,"Bản lưu quá lớn.");
  const data=await req.json().catch(()=>null);
  const {revision,active,items}=data??{};
  const keys=new Set();
  if(!Number.isSafeInteger(revision)||revision<0||revision>=2147483647||![0,1,2].includes(active)||
    !Array.isArray(items)||items.length>10000||items.some(item=>{
      if(typeof item?.key!=="string"||!item.key.length||item.key.length>512||keys.has(item.key)||typeof item.value!=="string")return true;
      keys.add(item.key);
      return false;
    })) return error(422,"Bản lưu không hợp lệ.");
  const body=JSON.stringify({revision:revision+1,active,items:items.map(({key,value})=>({key,value}))});
  if(new TextEncoder().encode(body).length>limit) return error(413,"Bản lưu quá lớn.");
  const result=await db.prepare(`INSERT INTO progress(username,revision,body,updated)
    SELECT ?,?,?,? WHERE COALESCE((SELECT revision FROM progress WHERE username=?),0)=?
    ON CONFLICT(username) DO UPDATE SET revision=excluded.revision,body=excluded.body,updated=excluded.updated`)
    .bind(user,revision+1,body,Date.now(),user,revision).run();
  if(!result.meta.changes)return error(409,"Tiến độ đã thay đổi trên máy khác.");
  return json({revision:revision+1});
}
