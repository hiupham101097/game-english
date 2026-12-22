import test from "node:test";
import assert from "node:assert/strict";
import { readFile, mkdtemp, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { Miniflare, convertV4MiniflareOptions } from "miniflare";
import { after } from "node:test";
import { sync } from "./sync-game.mjs";

const vars = {STUDIO_PASSWORD:crypto.randomUUID(), GAME_SYNC_TOKEN:crypto.randomUUID()};
const root = ".cloudflare/output/v1/workers/default/";
const config = JSON.parse(await readFile(root+"worker.config.json","utf8"));
const mf = new Miniflare(convertV4MiniflareOptions({
  host:"127.0.0.1", port:process.env.UNITY_TEST_SERVER ? 18791 : 0, workers:[{name:"studio",modules:true, scriptPath:root+"bundle/index.js",
  compatibilityDate:config.compatibilityDate, compatibilityFlags:config.compatibilityFlags,
  bindings:vars, d1Databases:["DB"],
  assets:{directory:root+"assets",binding:"ASSETS",run_worker_first:config.assets.runWorkerFirst,
    routerConfig:{has_user_worker:true,invoke_user_worker_ahead_of_assets:true},assetConfig:{html_handling:"none"}}}]
}));
after(()=>mf.dispose());
const origin = (await mf.ready).origin;

let admin="";
const game = "Bearer "+vars.GAME_SYNC_TOKEN;
const call = (path,method="GET",body,auth=admin,source=origin) =>
  fetch(origin+path,{ method,headers:{[auth.startsWith("Bearer ")?"Authorization":"Cookie"]:auth, Origin:source,"X-Studio-Write":"1",
    "Content-Type":"application/json"},body:body?JSON.stringify(body):undefined });
const login=await call("/api/auth/login","POST",{username:"admin",password:vars.STUDIO_PASSWORD});
assert.equal(login.status,200);
admin=login.headers.get("set-cookie").split(";")[0];
async function upload(){
  const wav=await readFile("../Assets/_Project/Resources/LearningAudio/LibraryA2.wav");
  const pos=wav.indexOf("data")+8;
  const samples=wav.subarray(pos,pos+wav.readUInt32LE(pos-4));
  const rate=wav.readUInt32LE(24), channels=wav.readUInt16LE(22);
  const pcm=Buffer.alloc(Math.floor(samples.length/(2*channels)*16000/rate)*2);
  for(let i=0;i<pcm.length/2;i++)pcm.writeInt16LE(samples.readInt16LE(2*channels*Math.floor(i*rate/16000)),2*i);
  const r=await fetch(origin+"/api/audio",{method:"POST",headers:{Origin:origin,Cookie:admin,"X-Studio-Write":"1","Content-Type":"application/octet-stream"},body:pcm});
  assert.equal(r.status,201);
  return (await r.json()).id;
}
async function examples(){
  const base={age:"Adult",level:"A2",goal:"Travel"};
  const open={...base,prompt:"Name a form of transport and suggest a day.",model:"We can go by train on Tuesday.",criteria:["Name a form of transport","Suggest a day"]};
  return [{...base,id:crypto.randomUUID(),title:"Studio Audio QA",skill:"Listening",audio:await upload(),
    transcript:JSON.parse(await readFile("../Assets/_Project/Resources/LibraryLessons.json","utf8")).lessons[1].listening.transcript,prompt:"Where will the group meet?",options:["Museum","Station","Park"],answer:"Museum",explanation:"At the museum nghĩa là tại bảo tàng."},
    {...open,id:crypto.randomUUID(),title:"Studio Voice QA",skill:"Speaking"},
    {...open,id:crypto.randomUUID(),title:"Studio Text QA",skill:"Writing",min:4,max:30}];
}
if(process.env.UNITY_TEST_SERVER){
  const draft=(await (await call("/api/state")).json()).draft;
  draft.activities=await examples();
  assert.equal((await call("/api/draft","PUT",draft)).status,200);
  assert.equal((await call("/api/publish","POST",{revision:1})).status,200);
  console.log("Unity test server ready");await new Promise(()=>{});
}
test("player credentials, privileges, sync and revocation",async()=>{
  const reg=(password,confirm=password,username="player")=>call("/api/auth/register","POST",{username,password,confirm},"");
  assert.equal((await reg("12345")).status,422);
  assert.equal((await reg("123456","654321")).status,422);
  assert.equal((await reg("123456","123456","Admin")).status,409);
  const created=await reg("123456");
  assert.equal(created.status,200);
  assert.equal((await reg("123456")).status,409);
  const cookie=created.headers.get("set-cookie").split(";")[0];
  for(const path of ["/api/state","/api/assist","/api/publish"]) assert.equal((await call(path,"POST",{},cookie)).status,403);
  assert.equal((await call("/api/game/learning","GET",null,cookie)).status,204);
  const save={revision:0,active:2,items:[{key:"EnglishAdventure.Test",value:"B1"}]};
  assert.equal((await call("/api/progress","PUT",save,"")).status,401);
  assert.equal((await call("/api/progress","PUT",save,game)).status,401);
  assert.equal((await call("/api/progress","PUT",save,cookie,"https://example.org")).status,403);
  assert.equal((await call("/api/progress","PUT",{...save,active:3},cookie)).status,422);
  const writes=await Promise.all([1,2].map(()=>call("/api/progress","PUT",save,cookie)));
  assert.deepEqual(writes.map(r=>r.status).sort(),[200,409]);
  assert.equal((await (await call("/api/progress")).json()).revision,0);
  const restored=await (await call("/api/progress","GET",null,cookie)).json();
  assert.deepEqual(restored.items,save.items);
  assert.equal(restored.active,2);
  assert.equal(restored.revision,1);
  await call("/api/auth/logout","POST",{},cookie);
  assert.equal((await call("/api/me","GET",null,cookie)).status,401);
  for(const password of ["654321","123456"]) assert.equal((await call("/api/auth/login","POST",{username:"player",password},"")).status,password==="123456"?200:401);
});
test("admin and game permissions", async()=>{
  for (const path of ["/api/state","/api/guardians"]) {
    assert.equal((await call(path,"GET",null,"")).status,401);
    assert.equal((await call(path,"GET",null,game)).status,401);
    assert.equal((await call(path)).status,200);
  }
  assert.equal((await call("/api/game")).status,200);
  assert.equal((await call("/api/draft","PUT",{},admin,"https://example.org")).status,403);
  assert.equal((await call("/api/publish","POST",{},game)).status,401);
});
test("D1 concurrency, publication and isolated Windows sync", async()=>{
  const state = await (await call("/api/state")).json();
  const draft = state.draft;
  assert.ok(draft.plans.length === 0 && draft.questions.every(q=>q.title==="Meet at the park"),
    "Refusing to replace non-test local content");
  const before = await (await call("/api/game","GET",null,game)).json();
  draft.questions = [{ id:crypto.randomUUID(),title:"Meet at the park",level:"A1",age:"Any",goal:"Any",
    passage:"We meet at the park on Friday.", prompt:"Where do we meet?",options:["The park","The pool","The shop"],
    answer:"The park",hint:"Tìm từ chỉ địa điểm.",explanation:"At the park nghĩa là ở công viên." }];
  const results = await Promise.all([call("/api/draft","PUT",draft),call("/api/draft","PUT",draft)]);
  assert.deepEqual(results.map(r=>r.status).sort(),[200,409]);
  assert.deepEqual(await (await call("/api/game","GET",null,game)).json(),before);
  assert.equal((await call("/api/publish","POST",draft)).status,409);
  assert.equal((await call("/api/publish","POST",{revision:draft.revision+1})).status,200);
  const quests = (await (await call("/api/guardians")).json()).draft;
  assert.equal((await call("/api/guardians","PUT",{...quests,items:[]})).status,422);
  quests.items[0].monster = "Thần Cây";
  const saved = await call("/api/guardians","PUT",quests);
  assert.equal(saved.status,200);
  assert.equal((await call("/api/guardians/publish","POST",{revision:quests.revision+1})).status,200);
  assert.deepEqual((await (await call("/api/game/learning","GET",null,game)).json()).questions,draft.questions);
  assert.deepEqual((await (await call("/api/game/guardians","GET",null,game)).json()).items,quests.items);
  const dir = await mkdtemp(join(tmpdir(),"studio-cloud-test-"));
  await writeFile(join(dir,"StudioLearning.json"),"previous");
  assert.equal((await sync(origin,vars.GAME_SYNC_TOKEN,dir)).length,2);
  assert.equal(await readFile(join(dir,"StudioLearning.json.bak"),"utf8"),"previous");
  const read = async name=>JSON.parse(await readFile(join(dir,name),"utf8"));
  assert.deepEqual((await read("StudioLearning.json")).questions,draft.questions);
  assert.deepEqual((await read("StudioGuardians.json")).items,quests.items);
  assert.deepEqual(await sync(origin,vars.GAME_SYNC_TOKEN,dir),[]);
  await assert.rejects(sync(origin,vars.GAME_SYNC_TOKEN,dir,async()=>Response.json({guardians:{items:[]}})));
  assert.deepEqual((await read("StudioGuardians.json")).items,quests.items);
});
test("skill history keeps profiles and ages separate, handles old and damaged records",async()=>{
  const {histories,report}=await import("./public/learning-report.mjs");
  const item=(key,h)=>({key,value:JSON.stringify({attempts:3,passed:2,assisted:1,stage:1,start:100,retry:0,...h})});
  const key="EnglishAdventure.History.v1.Adult.B1.Listening";
  const items=[item(key,{day1:1,day7:-1}),item("Learner1."+key,{}),item(key.replace("Adult","Teen"),{}),
    item(key.replace("Listening","Speaking"),{passed:4}),{key:key.replace("Listening","Reading"),value:"{"}];
  const groups=histories(items,0);
  assert.equal(groups.size,2);
  const result=report(groups.get("B1 · Người lớn"),107);
  assert.deepEqual(result.reviews[0],["Nghe","Đạt","Sai","—"]);
  assert.deepEqual(result.scores[0],["Nghe","2/3","1"]);
  assert.deepEqual(result.scores[1],["Nói","—","—"]);
  assert.match(result.next,/Nghe/);
  assert.deepEqual(report(histories(items,1).get("B1 · Người lớn"),107).reviews[0],["Nghe","—","—","—"]);
  assert.equal(histories(items,2).size,0);
});
test("activities require valid rubric, audio, revision and publication",async()=>{
  const draft=(await(await call("/api/state")).json()).draft;
  const activities=await examples();
  const path="/api/game/audio/"+activities[0].audio;
  assert.equal((await call(path,"GET",null,game)).status,404);
  assert.equal((await call(path,"GET",null,"")).status,401);
  for(const broken of [{...activities[0],audio:crypto.randomUUID()},{...activities[1],criteria:["One","one"]},{...activities[2],min:200}]){
    assert.equal((await call("/api/draft","PUT",{...draft,activities:[broken]})).status,422);
  }
  assert.equal((await call("/api/draft","PUT",{...draft,activities})).status,200);
  assert.equal((await call(path,"GET",null,game)).status,404);
  assert.equal((await call("/api/publish","POST",{revision:draft.revision+1})).status,200);
  const live=await call(path,"GET",null,game);
  assert.equal(live.status,200);
  const bytes=Buffer.from(await live.arrayBuffer());
  assert.ok(bytes.byteLength>=16000);
  const out=await mkdtemp(join(tmpdir(),"studio-audio-"));
  await sync(origin,vars.GAME_SYNC_TOKEN,out);
  assert.deepEqual(await readFile(join(out,"studio-"+activities[0].audio+".pcm")),bytes);
  assert.deepEqual((await (await call("/api/game/learning","GET",null,game)).json()).activities,activities);
});
if (process.env.STUDIO_BROWSER_TEST === "1") {
  test("published Worker UI with browser login", async () => {
    const { chromium } = await import("../Logs/content-studio-tools/node_modules/playwright-core/index.mjs");
    const browser = await chromium.launch({ channel:"msedge",headless:true });
    try {
      const page = await browser.newPage({});
      page.setDefaultTimeout(20000);
      const errors = [];
      page.on("pageerror",e=>errors.push(e.message));
      await page.goto(origin);
      await page.locator("[name=username]").fill("admin");
      await page.locator("[name=password]").fill(vars.STUDIO_PASSWORD);
      await page.locator("[type=submit]").click();
      await page.getByText("Meet at the park",{exact:true}).first().waitFor();
      await page.getByRole("link",{name:"Nhiệm vụ"}).click();
      await page.getByLabel("Tên quái").waitFor();
      await page.getByLabel("Tên quái").fill("Linh Mộc");
      await page.locator("#save").click();
      await page.getByText("Đã lưu bản nháp.",{exact:true}).waitFor();
      await page.locator("#publish").click();
      await page.getByText("Đã xuất bản. Game tự cập nhật khi mở lại.").waitFor();
      assert.equal((await (await call("/api/game","GET",null,game)).json()).guardians.items[0].monster,"Linh Mộc");
      await page.getByRole("link",{name:"Nghe, nói, viết"}).click();
      await page.locator("#count").getByText("1 bài nghe").waitFor();
      await page.locator("#list").selectOption({index:1});
      await page.locator("#preview").waitFor();
      await page.locator("#file").setInputFiles("../Assets/_Project/Resources/LearningAudio/LibraryA2.wav");
      await page.getByText("Nghe lại bản ghi trước khi lưu.").waitFor();
      await page.locator("#save").click();
      await page.getByText("Đã lưu bản nháp.").waitFor();
      await page.locator("#skill").selectOption("Speaking");
      await page.locator("#list").selectOption({index:1});
      await page.locator("#criteria").fill("Name a train station\nSuggest a day");
      await page.locator("#save").click();
      await page.waitForFunction(()=>document.querySelector("#publish").disabled===false);
      await page.locator("#skill").selectOption("Writing");
      await page.locator("#list").selectOption({index:1});
      await page.locator("#max").fill("45");
      await page.locator("#save").click();
      await page.waitForFunction(()=>document.querySelector("#publish").disabled===false);
      for(const width of [375,1280]){
        await page.setViewportSize({width,height:820});
        assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
        await page.screenshot({path:"../Logs/activities-"+width+".png",fullPage:true});
      }
      page.on("dialog",dialog=>dialog.accept());
      await page.locator("#publish").click();
      await page.getByText("Đã xuất bản. Game cập nhật khi đăng nhập.").waitFor();
      const live=await (await call("/api/game/learning","GET",null,game)).json();
      assert.equal(live.activities[1].criteria[0],"Name a train station");
      assert.equal(live.activities[2].max,45);
      await page.locator("#remove").click();
      await page.getByText("0 bài viết").waitFor();
      await page.locator("#logout").click();
      await page.locator("#switch").waitFor();
      await page.setViewportSize({width:375,height:720});
      await page.locator("#switch").click();
      await page.locator("[name=username]").fill("newplayer");
      await page.locator("[name=password]").fill("abc123");
      await page.locator("[name=confirm]").fill("abc123");
      assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
      await page.locator("[type=submit]").click();
      await page.getByText("newplayer",{exact:true}).waitFor();
      assert.equal(await page.locator("#user").textContent(),"newplayer");
      const save=await page.evaluate(async()=>{
        const value=JSON.stringify({attempts:7,passed:5,assisted:2,stage:2,start:100,retry:0,day1:1,day7:-1});
        const items=["Listening","Speaking","Reading","Writing"].map(skill=>({key:"Learner2.EnglishAdventure.History.v1.Teen.B1."+skill,value}));
        return (await fetch("/api/progress",{method:"PUT",headers:{"Content-Type":"application/json","X-Studio-Write":"1"},
          body:JSON.stringify({revision:0,active:2,items})})).status;
      });
      assert.equal(save,200);
      await page.reload();
      await page.getByText("5/7",{exact:true}).first().waitFor();
      assert.equal(await page.locator("#reviews tr").count(),4);
      for(const width of [375,1280]){
        await page.setViewportSize({width,height:820});
        assert.equal(await page.evaluate(()=>document.documentElement.scrollWidth<=innerWidth),true);
        await page.screenshot({path:"../Logs/progress-"+width+".png",fullPage:true});
      }
      await page.locator("#profile").selectOption("0");
      assert.equal(await page.locator("#results").isVisible(),false);
      assert.deepEqual(errors,[]);
    } finally { await browser.close(); }
  });
}
