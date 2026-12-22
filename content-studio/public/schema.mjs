export const levels = ["A1", "A2", "B1", "B2", "C1", "C2"];
export const ages = { Any: "Mọi độ tuổi", Child: "Dưới 13 tuổi", Teen: "13–17 tuổi", Adult: "Từ 18 tuổi" };
export const goals = { Any: "Mọi mục tiêu", Daily: "Giao tiếp hằng ngày", School: "Học ở trường", Travel: "Du lịch", Work: "Công việc" };
export const skills = { Listening: "Nghe", Speaking: "Nói", Reading: "Đọc", Writing: "Viết" };
export const limits = { title: 52, passage: 320, prompt: 100, option: 60, feedback: 220, instruction: 140, steps: 8 };

export const emptyCatalog = () => ({ schemaVersion: 1, revision: 0, questions: [], plans: [] });

function checkRecord(entry, fields) {
  return entry && typeof entry === "object" && !Array.isArray(entry) &&
    Object.keys(entry).length === fields.length && fields.every(field => Object.hasOwn(entry, field));
}

function validText(value, length, lines = 1) {
  return typeof value === "string" && value.trim() === value && value.length > 0 &&
    value.length <= length && !/[\u0000-\u0009\u000b-\u001f\u007f]/u.test(value) &&
    value.split("\n").length <= lines;
}

export function validateEntry(kind, entry) {
  const isQuestion = kind === "questions";
  const fields = ["id", "title", "level", "age", "goal",
    ...(isQuestion ? ["passage", "prompt", "options", "answer", "hint", "explanation"] : ["steps"])];
  if (!checkRecord(entry, fields)) return "Dữ liệu thiếu trường hoặc có trường không hỗ trợ.";
  if (typeof entry.id !== "string" || !/^[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}$/u.test(entry.id) ||
      !levels.includes(entry.level) ||
      !Object.hasOwn(ages, entry.age) || !Object.hasOwn(goals, entry.goal))
    return "Cấp CEFR, nhóm tuổi hoặc mục tiêu không hợp lệ.";
  if (entry.age === "Child" && entry.goal === "Work") return "Chọn mục tiêu khác cho nhóm dưới 13 tuổi.";
  if (!validText(entry.title, limits.title)) return "Nhập tiêu đề hợp lệ.";

  if (isQuestion) {
    if (!validText(entry.passage, limits.passage, 4)) return "Nhập đoạn đọc tối đa 320 ký tự và 4 dòng.";
    if (!validText(entry.prompt, limits.prompt)) return "Nhập câu hỏi trên một dòng.";
    if (!Array.isArray(entry.options) || entry.options.length !== 3 ||
        !entry.options.every(text => validText(text, limits.option)))
      return "Nhập đủ ba lựa chọn, mỗi lựa chọn trên một dòng.";
    if (new Set(entry.options.map(option => option.toLowerCase())).size !== 3)
      return "Ba lựa chọn phải khác nhau.";
    if (!entry.options.includes(entry.answer)) return "Chọn một đáp án đúng.";
    if (!validText(entry.hint, limits.feedback, 4) || !validText(entry.explanation, limits.feedback, 4))
      return "Nhập gợi ý và giải thích, mỗi phần tối đa 4 dòng.";
  } else if (!Array.isArray(entry.steps) || !entry.steps.length || entry.steps.length > limits.steps ||
      !entry.steps.every(step => checkRecord(step, ["skill", "instruction"]) &&
        Object.hasOwn(skills, step.skill) && validText(step.instruction, limits.instruction, 3))) {
    return "Lộ trình cần 1–8 bước. Mỗi bước cần kỹ năng và hướng dẫn tối đa 3 dòng.";
  }
  return null;
}

export function validateActivity(a) {
  const common=["id","skill","level","age","goal","title","prompt"];
  const listening=a?.skill==="Listening";
  const fields=listening?["audio","transcript","options","answer","explanation"]:
    a?.skill==="Writing"?["criteria","model","min","max"]:["criteria","model"];
  if(!checkRecord(a,[...common,...fields]) || !["Listening","Speaking","Writing"].includes(a.skill) ||
      !levels.includes(a.level)||!Object.hasOwn(ages,a.age)||!Object.hasOwn(goals,a.goal)||
      (a.age==="Child" && a.goal==="Work")||!uuid(a.id)) return "Kiểm tra đối tượng và kỹ năng.";
  if(!validText(a.title,52)||!validText(a.prompt,listening?80:160))return "Kiểm tra tên và đề bài.";
  if(listening){
    if(!uuid(a.audio)||!validText(a.transcript,320,4)||!validText(a.explanation,220,4))return "Cần bản ghi, lời thoại và giải thích.";
    if(!distinct(a.options,3,3,60)||!a.options.includes(a.answer))return "Cần ba phương án khác nhau và một đáp án đúng.";
  } else {
    if(!distinct(a.criteria,2,5,100))return "Nhập 2–5 tiêu chí khác nhau, tối đa 100 ký tự mỗi ý.";
    if(!validText(a.model,1200,16))return "Nhập bài mẫu hợp lệ.";
    if(a.skill==="Writing" && (!Number.isInteger(a.min)||!Number.isInteger(a.max)||a.min<1||a.min>a.max||a.max>180))
      return "Giới hạn bài viết từ 1 đến 180 từ.";
  }
  return null;
}
function uuid(x){return typeof x==="string" && /^[a-f0-9]{8}(?:-[a-f0-9]{4}){3}-[a-f0-9]{12}$/.test(x);}
function distinct(xs,min,max,limit){
  return Array.isArray(xs)&&xs.length>=min&&xs.length<=max&&xs.every(x=>validText(x,limit))&&
    new Set(xs.map(x=>x.toLowerCase())).size===xs.length;
}

export function validateCatalog(data) {
  if (!checkRecord(data, ["schemaVersion", "revision", "questions", "plans",...(data?.activities===undefined?[]:["activities"])]) || data.schemaVersion !== 1 ||
      !Number.isSafeInteger(data.revision) || data.revision < 0)
    return "Phiên bản dữ liệu không hợp lệ.";
  if(data.activities!==undefined){
    if(!Array.isArray(data.activities)||data.activities.length>100)return "Tối đa 100 bài luyện thêm.";
    const seen=new Set();
    for(const a of data.activities){
      const problem=validateActivity(a);
      if(problem)return problem;
      if(seen.has(a.id))return "Mã bài bị trùng.";
      seen.add(a.id);
    }
  }
  for (const kind of ["questions", "plans"]) {
    const entries = data[kind];
    if (!Array.isArray(entries) || entries.length > 250) return "Mỗi danh sách được lưu tối đa 250 mục.";
    const ids = new Set();
    const audiences = new Set();
    for (const entry of entries) {
      const error = validateEntry(kind, entry);
      if (error) return error;
      if (ids.has(entry.id)) return "Có mục bị trùng mã.";
      ids.add(entry.id);
      const audience = [entry.level, entry.age, entry.goal].join("/");
      if (kind === "plans" && audiences.has(audience))
        return "Đã có lộ trình cho tổ hợp cấp độ, nhóm tuổi và mục tiêu này.";
      audiences.add(audience);
    }
  }
  return null;
}
