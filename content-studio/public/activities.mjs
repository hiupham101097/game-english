import {levels,ages,goals,skills,validateActivity} from "./schema.mjs";
const $=id=>document.getElementById(id);
const add=(id,choices)=>Object.entries(choices).forEach(([k,v])=>$(id).add(new Option(v,k)));
add("skill",{Listening:skills.Listening,Speaking:skills.Speaking,Writing:skills.Writing});
add("age",ages);add("goal",goals);add("level",Object.fromEntries(levels.map(x=>[x,x])));
let state,entry,dirty=false,busy=false,audio,pending,url,serial=0,loading=false;
const entries=()=>state.draft.activities??[];
const text=id=>$(id).value.trim();
const lines=id=>text(id).split(/\r?\n/).map(s=>s.trim()).filter(Boolean);
function buttons(){
  $("editor").inert=$("skill").disabled=$("add").disabled=$("list").disabled=busy||!state;
  $("save").disabled=busy||!dirty||loading;
  $("publish").disabled=busy||dirty||!state||state.draft.revision===(state.published?.revision??0);
  $("remove").hidden=!entry;
}
function status(msg,bad=false){
  $("state").textContent=msg;$("state").classList.toggle("error",bad);
  $("message").textContent=bad?msg:"";
}
async function request(path,method="GET",body){
  const binary=body instanceof ArrayBuffer;
  const res=await fetch(path,{method,headers:body?{"X-Studio-Write":"1","Content-Type":binary?"application/octet-stream":"application/json"}:{},
    body:body?(binary?body:JSON.stringify(body)):undefined});
  if(res.ok&&path.startsWith("/api/audio/"))return res.arrayBuffer();
  const data=await res.json();
  if(!res.ok)throw Error(data.message);return data;
}
async function run(fn){
  if(busy)return;
  busy=true;buttons();
  try{await fn()}catch(e){status(e.message,true)}
  finally{busy=false;buttons()}
}
function resetPreview(){
  $("preview").pause();$("preview").hidden=true;
  if(url)URL.revokeObjectURL(url);
  serial++;
}
function preview(pcm){
  const bytes=new ArrayBuffer(44),view=new DataView(bytes);
  for(const [i,s] of [[0,"RIFF"],[8,"WAVEfmt "],[36,"data"]])for(let j=0;j<s.length;j++)view.setUint8(i+j,s.charCodeAt(j));
  for(const [i,n] of [[4,36+pcm.byteLength],[16,16],[24,16000],[28,32000],[40,pcm.byteLength]])view.setUint32(i,n,true);
  for(const [i,n] of [[20,1],[22,1],[32,2],[34,16]])view.setUint16(i,n,true);
  url=URL.createObjectURL(new Blob([bytes,pcm],{type:"audio/wav"}));
  $("preview").src=url;$("preview").hidden=false;
}
$("file").onchange=async()=>{
  const file=$("file").files[0];if(!file)return;
  resetPreview();const turn=serial;
  pending=audio=null;loading=true;buttons();
  try{
    if(file.size>16000000)throw Error("Tệp vượt quá 16 MB.");
    const context=new OfflineAudioContext(1,1,16000);
    const decoded=await context.decodeAudioData(await file.arrayBuffer());
    if(decoded.duration<.5||decoded.duration>45)throw Error("Chọn bản ghi từ 0,5 đến 45 giây.");
    const pcm=new Int16Array(decoded.length);
    const channels=Array.from({length:decoded.numberOfChannels},(_,i)=>decoded.getChannelData(i));
    for(let i=0;i<pcm.length;i++){
      const sample=channels.reduce((sum,c)=>sum+c[i],0)/channels.length;
      pcm[i]=Math.round(Math.max(-1,Math.min(1,sample))*32767);
    }
    if(turn!==serial)return;
    if(!pcm.some(x=>Math.abs(x)>32))throw Error("Bản ghi không có tín hiệu.");
    pending=pcm.buffer;preview(pending);status("Nghe lại bản ghi trước khi lưu.");
  }catch(e){if(turn===serial)status(e.message,true)}
  finally{if(turn===serial){loading=false;buttons()}}
};
function answers(selected){
  const values=lines("options");
  $("answer").replaceChildren(new Option("Chọn đáp án",""),...values.map(x=>new Option(x,x)));
  if(values.includes(selected))$("answer").value=selected;
}
$("options").oninput=()=>answers(text("answer"));
let skill="Listening";
function open(id){
  resetPreview();pending=null;loading=false;
  entry=entries().find(x=>x.id===id&&x.skill===skill);
  const items=entries().filter(x=>x.skill===skill);
  $("list").replaceChildren(new Option("Bài mới",""),...items.map(x=>new Option(x.level+" · "+x.title,x.id)));
  $("list").value=entry?.id??"";
  $("count").textContent=items.length+" bài "+skills[skill].toLowerCase();
  $("heading").textContent=skills[skill]+" · "+(entry?"Chỉnh sửa":"Bài mới");
  const listen=skill==="Listening";
  $("listening").hidden=$("listening").disabled=!listen;
  $("production").hidden=$("production").disabled=listen;
  $("minimum").hidden=$("maximum").hidden=$("min").disabled=$("max").disabled=skill!=="Writing";
  $("prompt").maxLength=listen?80:160;
  const defaults={age:"Any",goal:"Any",level:"A1",min:5,max:60};
  for(const key of ["title","level","age","goal","prompt","transcript","explanation","model","min","max"])
    $(key).value=entry?.[key]??defaults[key]??"";
  for(const key of ["options","criteria"])$(key).value=entry?.[key]?.join("\n")??"";
  answers(entry?.answer);$("file").value="";audio=entry?.audio;
  if(audio){
    const turn=serial;
    request("/api/audio/"+audio).then(pcm=>{if(turn===serial)preview(pcm)}).catch(()=>{if(turn===serial)status("Không tải được bản ghi.",true)});
  }
  dirty=false;buttons();
}
const discard=()=>!dirty||confirm("Bỏ thay đổi chưa lưu?");
$("skill").onchange=()=>{if(!discard()){$("skill").value=skill;return}skill=text("skill");open()};
$("list").onchange=()=>{if(discard())open(text("list"));else $("list").value=entry?.id??""};
$("add").onclick=()=>{if(discard()){open();$("title").focus()}};
$("editor").oninput=()=>{dirty=true;buttons()};
window.onbeforeunload=e=>{if(dirty){e.preventDefault();e.returnValue=true}};
async function save(items,id){
  state=await request("/api/draft","PUT",{...state.draft,activities:items});
  open(id);status("Đã lưu bản nháp.");
}
$("editor").onsubmit=e=>{
  e.preventDefault();
  if(!dirty||loading)return;
  run(async()=>{
    const a={id:entry?.id??crypto.randomUUID(),skill,title:text("title"),age:text("age"),goal:text("goal"),level:text("level"),prompt:text("prompt")};
    if(skill==="Listening")Object.assign(a,{audio:pending?crypto.randomUUID():audio,transcript:text("transcript"),options:lines("options"),answer:text("answer"),explanation:text("explanation")});
    else{
      Object.assign(a,{criteria:lines("criteria"),model:text("model")});
      if(skill==="Writing")Object.assign(a,{min:Number(text("min")),max:Number(text("max"))});
    }
    const problem=validateActivity(a);if(problem)throw Error(problem);
    if(pending){
      status("Đang tải âm thanh…");audio=(await request("/api/audio","POST",pending)).id;a.audio=audio;pending=null;
    }
    await save(entry?entries().map(x=>x.id===a.id?a:x):[...entries(),a],a.id);
  });
};
$("remove").onclick=()=>{if(entry&&confirm("Xóa bài này khỏi bản nháp?"))run(()=>save(entries().filter(x=>x.id!==entry.id)))};
$("publish").onclick=()=>{if(confirm("Xuất bản tất cả thay đổi của bài luyện, câu hỏi và lộ trình?"))run(async()=>{
  state=await request("/api/publish","POST",{revision:state.draft.revision});status("Đã xuất bản. Game cập nhật khi đăng nhập.");
})};
run(async()=>{state=await request("/api/state");open();status("Nội dung bổ sung trong Thư viện · Luyện thêm")});
