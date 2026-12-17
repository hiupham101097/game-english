import { levels, ages, goals, skills, limits, validateEntry } from "./schema.mjs";

const query = selector => document.querySelector(selector);
const params = new URLSearchParams(location.search);
const kind = params.get("view") === "plans" ? "plans" : "questions";
const questions = kind === "questions";
const itemName = questions ? "câu hỏi" : "lộ trình";
const form = query("#entry-form");
const field = name => form.elements.namedItem(name);
const newButton = query("#new");
const publish = query("#publish");
const list = query("#items");
const search = query("#search");
const filter = query("#filter-level");
const dialog = query("#confirm");
const steps = query("#steps");
const releaseText = new Intl.DateTimeFormat("vi-VN", { dateStyle: "short", timeStyle: "short" });
let state;
let current;
let dirty = false;
let busy = false;
let lastTrigger;

function el(tag, text, className) {
  const element = document.createElement(tag);
  if (text) element.textContent = text;
  if (className) element.className = className;
  return element;
}

function addOptions(select, options) {
  for (const [value, label] of Object.entries(options)) select.add(new Option(label, value));
}

function notice(id, message) {
  const target = query(id);
  target.textContent = message;
  target.hidden = !message;
}

function buttons() {
  newButton.disabled = !state || busy;
  publish.disabled = !state || busy || dirty ||
    (state.published ? state.published.revision === state.draft.revision : state.draft.revision === 0);
  form.querySelector("button[type=submit]").disabled = busy;
  query("#remove").disabled = busy;
  query("#close").disabled = busy;
}

function markDirty() {
  dirty = true;
  buttons();
}

function flagRequest(inProgress) {
  busy = inProgress;
  form.inert = inProgress;
  buttons();
}

async function request(path, method = "GET", body) {
  const option = { method };
  if (body) {
    option.headers = { "Content-Type": "application/json", "X-Studio-Write": "1" };
    option.body = JSON.stringify(body);
  }
  const response = await fetch(path, option);
  const result = await response.json();
  if (!response.ok) throw new Error(result.message);
  return result;
}

function confirm(title, copy, action) {
  query("#confirm-title").textContent = title;
  query("#confirm-copy").textContent = copy;
  query("#confirm-action").textContent = action;
  dialog.returnValue = "";
  return new Promise(resolve => {
    dialog.addEventListener("close", () => resolve(dialog.returnValue === "yes"), { once: true });
    dialog.showModal();
  });
}

function storeFilters() {
  const url = new URL(location.href);
  if (search.value) url.searchParams.set("q", search.value);
  else url.searchParams.delete("q");
  if (filter.value) url.searchParams.set("level", filter.value);
  else url.searchParams.delete("level");
  history.replaceState(null, "", url);
  showList();
}

function showList() {
  if (!state) return;
  const needle = search.value.trim().toLocaleLowerCase("vi");
  const entries = state.draft[kind];
  const matches = entries.filter(entry => (!filter.value || filter.value === entry.level) &&
    entry.title.toLocaleLowerCase("vi").includes(needle));
  query("#count").textContent = `${matches.length}${matches.length !== entries.length ? "/" + entries.length : ""} ${itemName}`;
  list.replaceChildren();
  for (const entry of matches) {
    const li = el("li");
    const button = el("button", null, "entry");
    button.type = "button";
    button.dataset.id = entry.id;
    button.setAttribute("aria-pressed", String(current?.id === entry.id));
    const meta = el("span");
    meta.append(el("strong", entry.title),
      el("small", `${ages[entry.age]} · ${goals[entry.goal]}${questions ? "" : " · " + entry.steps.length + " bước"}`));
    const arrow = el("span", "›");
    arrow.setAttribute("aria-hidden", "true");
    button.append(el("span", entry.level, "badge"), meta, arrow);
    button.addEventListener("click", () => switchEditor(entry, button));
    li.append(button);
    list.append(li);
  }
  const empty = query("#empty");
  empty.hidden = matches.length > 0;
  empty.querySelector("strong").textContent = entries.length ? "Không tìm thấy nội dung" : "Chưa có " + itemName;
  empty.querySelector("p").textContent = entries.length ? "Thử đổi từ khóa hoặc cấp CEFR." :
    questions ? "Thêm đoạn đọc, ba lựa chọn và lời giải." : "Sắp xếp các bước nghe, nói, đọc và viết theo mục tiêu.";
}

function showState() {
  const live = state.published;
  const status = live ? "Xuất bản lần cuối " + releaseText.format(new Date(live.publishedAt)) : "Chưa xuất bản nội dung";
  query("#release-state").textContent = status +
    (state.draft.revision > (live?.revision ?? 0) ? " · Có thay đổi trong bản nháp" : "");
  query("#export").hidden = !live;
  query("#ai-unavailable").hidden = state.aiAvailable;
  query("#ai-controls").hidden = !state.aiAvailable;
  showList();
  buttons();
}

function syncScope() {
  const work = field("goal").querySelector('[value="Work"]');
  work.disabled = field("age").value === "Child";
  if (work.disabled && field("goal").value === "Work") field("goal").value = "Any";
}

function showSteps() {
  const rows = Array.from(steps.children);
  rows.forEach((row, index) => {
    const name = "Bước " + (index + 1);
    row.querySelector("legend").textContent = name;
    row.querySelector('[data-action="up"]').disabled = index === 0;
    row.querySelector('[data-action="down"]').disabled = index === rows.length - 1;
    row.querySelector('[data-action="remove"]').disabled = rows.length === 1;
    row.querySelectorAll("[data-action]").forEach(button =>
      button.setAttribute("aria-label", button.textContent + " " + name.toLowerCase()));
  });
  query("#add-step").disabled = rows.length >= limits.steps;
}

function addStep({ skill = "Listening", instruction = "" } = {}) {
  const row = query("#step-template").content.firstElementChild.cloneNode(true);
  const select = row.querySelector("[data-skill]");
  addOptions(select, skills);
  select.value = skill;
  const input = row.querySelector("[data-instruction]");
  input.maxLength = limits.instruction;
  input.value = instruction;
  steps.append(row);
  showSteps();
  return select;
}

async function switchEditor(entry, trigger) {
  if (busy) return;
  if (dirty && !await confirm("Bỏ thay đổi đang soạn?", "Các thay đổi chưa vào bản nháp.", "Bỏ thay đổi")) return;
  dirty = false;
  notice("#form-error", "");
  current = entry;
  query("#editor").hidden = !entry;
  query("#intro").hidden = Boolean(entry);
  if (!entry) {
    showList();
    const lastId = lastTrigger?.dataset.id;
    (lastId ? list.querySelector(`[data-id="${lastId}"]`) ?? newButton : newButton).focus();
    buttons();
    return;
  }
  lastTrigger = trigger;
  form.reset();
  query(".assist").open = false;
  notice("#ai-status", "");
  query("#editor-title").textContent = (entry.title ? "Sửa " : "Thêm ") + itemName;
  query("#remove").hidden = !state.draft[kind].some(item => item.id === entry.id);
  for (const name of ["title", "level", "age", "goal"]) field(name).value = entry[name];
  syncScope();
  fillContent(entry);
  showList();
  buttons();
  query("#editor-title").focus();
}

function fillContent(entry) {
  if (questions) {
    for (const name of ["passage", "prompt", "hint", "explanation"]) field(name).value = entry[name] ?? "";
    entry.options?.forEach((option, index) => { field("option" + index).value = option; });
    field("correct").value = String(entry.options?.indexOf(entry.answer) ?? "");
  } else {
    steps.replaceChildren();
    (entry.steps ?? [{}]).forEach(addStep);
  }
}

function formEntry() {
  const read = name => field(name).value.trim();
  const entry = {
    id: current.id, title: read("title"), level: read("level"), age: read("age"), goal: read("goal"),
  };
  if (questions) {
    const options = [read("option0"), read("option1"), read("option2")];
    return { ...entry, passage: read("passage"), prompt: read("prompt"), options,
      answer: options[Number(field("correct").value)], hint: read("hint"), explanation: read("explanation") };
  }
  return { ...entry, steps: Array.from(steps.children, row => ({
    skill: row.querySelector("[data-skill]").value,
    instruction: row.querySelector("[data-instruction]").value.trim(),
  })) };
}

async function saveDraft(entries, message) {
  if (busy) return;
  flagRequest(true);
  notice("#form-error", "");
  notice("#status", "");
  try {
    state = await request("/api/draft", "PUT", { ...state.draft, [kind]: entries });
    dirty = false;
    flagRequest(false);
    await switchEditor(null);
    showState();
    notice("#status", message);
  } catch (error) {
    notice("#form-error", error.message);
  } finally {
    flagRequest(false);
  }
}

query(`[data-view="${kind}"]`).setAttribute("aria-current", "page");
query("#catalog-title").textContent = questions ? "Câu hỏi đọc" : "Lộ trình học";
newButton.textContent = "Thêm " + itemName;
if (!questions) query("#context-note").textContent =
  "Lộ trình phù hợp sẽ hiện sau bài đánh giá và trong mục Bài của bạn ở Thư viện.";
const levelOptions = Object.fromEntries(levels.map(level => [level, level]));
addOptions(filter, levelOptions);
addOptions(field("level"), levelOptions);
addOptions(field("age"), ages);
addOptions(field("goal"), goals);
query("#question-fields").hidden = !questions;
query("#question-fields").querySelectorAll("input, textarea").forEach(control => { control.disabled = !questions; });
query("#plan-fields").hidden = questions;
for (const [name, limit] of Object.entries({ title: limits.title, passage: limits.passage, prompt: limits.prompt,
  option0: limits.option, option1: limits.option, option2: limits.option, hint: limits.feedback, explanation: limits.feedback }))
  field(name).maxLength = limit;
search.value = (params.get("q") ?? "").slice(0, 80);
filter.value = levels.includes(params.get("level")) ? params.get("level") : "";

search.addEventListener("input", storeFilters);
filter.addEventListener("change", storeFilters);
window.addEventListener("beforeunload", event => {
  if (dirty || busy) {
    event.preventDefault();
    event.returnValue = "";
  }
});
newButton.addEventListener("click", () => switchEditor({
  id: crypto.randomUUID(), title: "", level: filter.value || "A1", age: "Any", goal: "Any",
}, newButton));
query("#close").addEventListener("click", () => switchEditor(null));
field("age").addEventListener("change", syncScope);
form.addEventListener("input", event => { if (event.target.id !== "topic") markDirty(); });
query("#generate").addEventListener("click", async () => {
  const topic = query("#topic").value.trim();
  if (!topic) {
    notice("#ai-status", "Nhập chủ đề để AI soạn bản nháp.");
    query("#topic").focus();
    return;
  }
  const draft = formEntry();
  const existingContent = questions
    ? [draft.title, draft.passage, draft.prompt, draft.hint, draft.explanation, ...draft.options]
    : [draft.title, ...draft.steps.map(step => step.instruction)];
  if (existingContent.some(Boolean) && !await confirm("Thay nội dung đang soạn bằng đề xuất AI?",
    "Bản nháp đã lưu vẫn giữ nguyên cho tới khi bạn bấm lưu lần nữa.", "Tạo đề xuất")) return;
  flagRequest(true);
  notice("#ai-status", "AI đang soạn đề xuất…");
  try {
    const { entry } = await request("/api/assist", "POST", {
      kind, topic, level: field("level").value, age: field("age").value, goal: field("goal").value,
    });
    field("title").value = entry.title;
    fillContent(entry);
    markDirty();
    notice("#ai-status", "Đã điền đề xuất. Bạn có thể chỉnh trước khi lưu.");
  } catch (error) {
    notice("#ai-status", error.message);
  } finally {
    flagRequest(false);
    field("title").focus();
  }
});
query("#add-step").addEventListener("click", () => { addStep().focus(); markDirty(); });
steps.addEventListener("click", event => {
  const button = event.target.closest("[data-action]");
  if (!button) return;
  const row = button.closest(".step");
  const previous = row.previousElementSibling;
  const next = row.nextElementSibling;
  if (button.dataset.action === "up" && previous) steps.insertBefore(row, previous);
  if (button.dataset.action === "down" && next) steps.insertBefore(next, row);
  if (button.dataset.action === "remove") row.remove();
  showSteps();
  (row.isConnected ? row : next ?? previous).querySelector("select").focus();
  markDirty();
});
form.addEventListener("submit", event => {
  event.preventDefault();
  const entry = formEntry();
  const error = validateEntry(kind, entry);
  if (error) {
    notice("#form-error", error);
    return;
  }
  const entries = state.draft[kind].slice();
  const index = entries.findIndex(item => item.id === entry.id);
  if (index < 0) entries.push(entry);
  else entries[index] = entry;
  saveDraft(entries, "Đã lưu bản nháp.");
});
query("#remove").addEventListener("click", async () => {
  if (await confirm("Xóa " + itemName + " khỏi bản nháp?",
    "Thay đổi sẽ vào game ở lần xuất bản tiếp theo.", "Xóa khỏi bản nháp"))
    await saveDraft(state.draft[kind].filter(entry => entry.id !== current.id), "Đã xóa khỏi bản nháp.");
});
publish.addEventListener("click", async () => {
  if (dirty || busy || !await confirm("Xuất bản nội dung đã lưu?",
    "Game trên máy này sẽ nhận câu hỏi và lộ trình mới khi mở lại Thư viện.", "Xuất bản")) return;
  flagRequest(true);
  notice("#error", "");
  notice("#status", "");
  try {
    state = await request("/api/publish", "POST", { revision: state.draft.revision });
    showState();
    notice("#status", "Đã xuất bản. Mở lại Thư viện để dùng nội dung mới.");
  } catch (error) {
    notice("#error", error.message);
  } finally {
    flagRequest(false);
  }
});
try {
  state = await request("/api/state");
  showState();
} catch (error) {
  query("#release-state").textContent = "Chưa mở được dữ liệu";
  notice("#error", error.message + " Tải lại trang để thử lại.");
}
