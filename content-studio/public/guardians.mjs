const byId = id => document.getElementById(id);
const form = byId("editor");
const area = byId("area"), level = byId("level");
let state, dirty = false, busy = false;

function status(message, error = false) {
  byId("state").textContent = message;
  byId("state").classList.toggle("error", error);
  for (const button of document.querySelectorAll("button[type=submit]")) button.disabled = busy || !dirty;
  byId("publish").disabled = busy || dirty || !state || state.draft.revision === state.published;
}
function render() {
  if (!state) return;
  const quest = state.draft.items.find(q => q.region === area.value && q.level === level.value);
  const fields = byId("fields");
  fields.replaceChildren();
  function section(title, specs) {
    const group = document.createElement("fieldset");
    const legend = document.createElement("legend");
    legend.textContent = title;
    group.append(legend);
    for (const [label,key,max,index] of specs) {
      const wrap = document.createElement("label");
      wrap.textContent = label;
      const field = document.createElement(max > 48 ? "textarea" : "input");
      if (max > 48) wrap.className = "wide";
      const obj = index == null ? quest : quest[key];
      const prop = index ?? key;
      field.value = obj[prop];
      field.required = true;
      field.maxLength = max;
      field.addEventListener("input", () => {
        obj[prop] = field.value.trim();
        dirty = true;
        status("Có thay đổi chưa lưu.");
      });
      wrap.append(field);
      group.append(wrap);
    }
    fields.append(group);
  }
  section(area.selectedOptions[0].text + " · " + level.value, [["Tên quái","monster",12],["Huy hiệu","badge",12]]);
  for (const n of [0,1]) section("Lượt " + (n+1), [
    ["Lời thoại","lines",180,n],["Đáp án đúng","answers",48,n],["Đáp án nhiễu","others",48,n],
    ["Giải thích",n === 0 ? "firstNote" : "note",220]]);
  section("Luyện nói", [["Tình huống","speaking",145],["Ý cần có","focus",220],["Câu mẫu","example",220]]);
}
async function request(action) {
  if (busy) return;
  busy = true;
  form.inert = area.disabled = level.disabled = true;
  status("Đang xử lý…");
  try {
    const res = await fetch("/api/guardians" + (action === "publish" ? "/publish" : ""), action ? {
      method:action === "publish" ? "POST" : "PUT", headers:{"Content-Type":"application/json","X-Studio-Write":"1"},
      body:JSON.stringify(state.draft)
    } : {});
    const body = await res.json();
    if (!res.ok) throw new Error(body.message);
    state = body;
    dirty = false;
    render();
    status(action === "publish" ? "Đã xuất bản. Mở lại game để cập nhật." :
      action ? "Đã lưu bản nháp." : "18 nhiệm vụ · 3 khu vực · A1–C2");
  } catch (e) { status(e.message, true); }
  finally {
    busy = false;
    form.inert = area.disabled = level.disabled = false;
    status(byId("state").textContent, byId("state").classList.contains("error"));
    if (action) byId("state").scrollIntoView({block:"nearest"});
  }
}
area.onchange = level.onchange = render;
form.onsubmit = e => { e.preventDefault(); if (dirty) request("save"); };
byId("publish").onclick = () => request("publish");
addEventListener("beforeunload", e => { if (dirty) { e.preventDefault(); e.returnValue = ""; } });
request();
