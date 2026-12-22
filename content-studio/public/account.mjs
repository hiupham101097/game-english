const $=s=>document.querySelector(s);
async function post(action,data={}){
  const res=await fetch("/api/auth/"+action,{method:"POST",headers:{"Content-Type":"application/json","X-Studio-Write":"1"},body:JSON.stringify(data)});
  const result=await res.json();
  if(!res.ok) throw new Error(result.message);
  return result;
}
async function run(button,work){
  button.disabled=true;
  try { await work(); }
  catch(e){ const msg=e instanceof TypeError?"Không thể kết nối. Hãy thử lại.":e.message;
    if($("#notice")) $("#notice").textContent=msg; else alert(msg);
  }finally{button.disabled=false;}
}
const form=$("form");
if($("#switch")){
  let create=false;
  const {password,confirm}=form.elements;
  $("#switch").onclick=()=>{
    create=!create;
    confirm.disabled=confirm.parentElement.hidden=!create;
    password.autocomplete=create?"new-password":"current-password";
    password.placeholder=create?"Ít nhất 6 ký tự":"";
    password.value=confirm.value="";
    $("#notice").textContent="";
    $("h1").textContent=$("[type=submit]").textContent=create?"Tạo tài khoản":"Đăng nhập";
    $("#switch").textContent=create?"Quay lại đăng nhập":"Tạo tài khoản";
    form.elements.username.focus();
  };
  $(".show input").onchange=e=>password.type=confirm.type=e.target.checked?"text":"password";
  form.onsubmit=e=>{
    e.preventDefault();
    run($("[type=submit]"),async()=>{
      if(create && password.value!==confirm.value) throw new Error("Mật khẩu nhập lại chưa khớp.");
      await post(create?"register":"login",Object.fromEntries(new FormData(form)));
      location.replace("/");
    });
  };
}
if($("#logout")) $("#logout").onclick=()=>run($("#logout"),async()=>{await post("logout");location.replace("/");});
if($("#saved")){
  fetch("/api/me").then(r=>r.json()).then(data=>$("#user").textContent=data.username);
  Promise.all([import("./learning-report.mjs"),fetch("/api/progress").then(r=>{if(!r.ok)throw Error();return r.json();})]).then(([report,data])=>{
    if(data.updated) report.show(data);
    else $("#next").textContent="Đăng nhập trong game bằng tài khoản này và hoàn thành bài đầu tiên để xem tiến độ.";
    $("#saved").textContent=data.updated ? "Đã lưu lúc "+new Date(data.updated).toLocaleString("vi-VN")+" · Hồ sơ "+(data.active+1) : "Chưa có tiến độ được lưu.";
  }).catch(()=>$("#saved").textContent="Chưa đọc được tiến độ. Hãy tải lại trang.");
}
