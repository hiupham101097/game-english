import assert from "node:assert/strict";
import { once } from "node:events";
import { mkdir, mkdtemp, readFile } from "node:fs/promises";
import { join, resolve } from "node:path";
import { pathToFileURL } from "node:url";
import { createStudio } from "./server.mjs";
import { makeAssistant } from "./assist.mjs";

const proposed = {
  title: "Đọc bảng giờ tàu",
  passage: "The A2 train leaves at ten. It stops at the museum before noon.",
  prompt: "Where is the train going?",
  options: ["The airport", "The museum", "The market"],
  answer: "The museum",
  hint: "Tìm nơi tàu dừng trước buổi trưa.",
  explanation: "Đoạn văn nói tàu dừng ở bảo tàng.",
};
const qaRoot = resolve("Logs", "content-studio-verification");
await mkdir(qaRoot, { recursive: true });
const report = await mkdtemp(join(qaRoot, "run-"));
const livePath = join(report, "StudioLearning.json");
const assistant = makeAssistant({ GEMINI_API_KEY: "test-only" }, async (url, config) => {
  assert.match(url, /generativelanguage\.googleapis\.com/u);
  const input = JSON.parse(config.body);
  assert.equal(JSON.parse(input.contents[0].parts[0].text).level, "A2");
  return new Response(JSON.stringify({
    candidates: [{ finishReason: "STOP", content: { parts: [{ text: JSON.stringify(proposed) }] } }],
  }));
});
const studio = createStudio({ draftPath: join(report, "draft.json"), livePath, assistant });
studio.listen(0, "127.0.0.1");
await once(studio, "listening");
const origin = "http://127.0.0.1:" + studio.address().port;
const headers = { "Content-Type": "application/json", "X-Studio-Write": "1", Origin: origin };

try {
  const guard = await (await fetch(origin + "/api/guardians")).json();
  assert.equal(guard.draft?.items.length,18, JSON.stringify(guard.message));
  const invalid = structuredClone(guard.draft);
  invalid.items[0].others[0] = invalid.items[0].answers[0];
  assert.equal((await fetch(origin + "/api/guardians", {method:"PUT",headers,body:JSON.stringify(invalid)})).status,422);
  const initial = await (await fetch(origin + "/api/state")).json();
  assert.equal(initial.draft.revision, 0);
  assert.equal(initial.published, null);
  assert.equal((await fetch(origin + "/api/publish", {
    method: "POST", headers: { ...headers, Origin: "https://example.com" }, body: "{}",
  })).status, 403);
  assert.equal((await fetch(origin + "/api/draft", {
    method: "PUT", headers, body: JSON.stringify({ ...initial.draft, questions: [{}] }),
  })).status, 422);
  assert.equal((await fetch(origin + "/api/publish", {
    method: "POST", headers, body: JSON.stringify({ revision: 12 }),
  })).status, 409);
  console.log("API: origin protection, validation and revision conflicts passed");

  const { chromium } = await import(pathToFileURL(resolve("Logs/content-studio-tools/node_modules/playwright-core/index.mjs")));
  const browser = await chromium.launch({ channel: "msedge", headless: true });
  try {
    const page = await browser.newPage({ viewport: { width: 1280, height: 840 } });
    page.setDefaultTimeout(7000);
    const uncaught = [];
    page.on("pageerror", error => uncaught.push(error.message));
    page.on("dialog", prompt => prompt.accept());
    await page.goto(origin);
    await page.keyboard.press("Tab");
    assert.equal(await page.locator(":focus").textContent(), "Tới nội dung");
    await page.getByRole("button", { name: "Thêm câu hỏi" }).click();
    await page.getByRole("combobox", { name: "Cấp CEFR", exact: true }).last().selectOption("A2");
    await page.getByRole("combobox", { name: "Độ tuổi", exact: true }).selectOption("Adult");
    await page.getByRole("combobox", { name: "Mục tiêu", exact: true }).selectOption("Travel");
    await page.getByText("Soạn nháp với AI").click();
    await page.getByLabel("Chủ đề cho AI").fill("Tàu đi bảo tàng");
    await page.getByRole("button", { name: "Tạo đề xuất" }).click();
    const confirm = page.getByRole("dialog");
    await page.getByText("Đã điền đề xuất.").waitFor();
    assert.equal(await page.getByLabel("Tiêu đề", { exact: true }).inputValue(), proposed.title);
    assert.equal(await page.getByRole("radio", { name: "Đáp án B" }).isChecked(), true);
    await page.screenshot({ path: join(report, "question-editor.png"), fullPage: true });
    await page.getByRole("button", { name: "Lưu bản nháp" }).click();
    await page.getByText("Đã lưu bản nháp.", { exact: true }).waitFor();
    await assert.rejects(readFile(livePath));
    await page.reload();
    await page.getByRole("button", { name: /Đọc bảng giờ tàu/u }).waitFor();
    await page.getByLabel("Tìm theo tiêu đề").fill("bảng giờ");
    await page.waitForURL(/q=/u, { timeout: 7000 });
    await page.getByRole("button", { name: /Đọc bảng giờ tàu/u }).waitFor();
    await page.getByRole("combobox", { name: "Cấp CEFR", exact: true }).first().selectOption("C2");
    await page.getByText("Không tìm thấy nội dung").waitFor();
    await page.getByRole("combobox", { name: "Cấp CEFR", exact: true }).first().selectOption("");
    await page.getByRole("link", { name: "Lộ trình", exact: true }).click();
    await page.getByRole("button", { name: "Thêm lộ trình" }).click();
    await page.getByLabel("Tiêu đề", { exact: true }).fill("Chuyến tàu cuối tuần");
    await page.getByRole("combobox", { name: "Cấp CEFR", exact: true }).last().selectOption("A2");
    await page.getByRole("combobox", { name: "Độ tuổi", exact: true }).selectOption("Adult");
    await page.getByRole("combobox", { name: "Mục tiêu", exact: true }).selectOption("Travel");
    await page.getByRole("combobox", { name: "Kỹ năng", exact: true }).first().selectOption("Speaking");
    await page.getByLabel("Việc người chơi cần làm").first().fill("Hỏi người đi cùng về giờ tàu.");
    await page.getByRole("button", { name: "Thêm bước" }).click();
    await page.getByRole("combobox", { name: "Kỹ năng", exact: true }).last().selectOption("Reading");
    await page.getByLabel("Việc người chơi cần làm").last().fill("Đọc bảng giờ tàu và tìm điểm đến.");
    await page.getByRole("button", { name: "Lên bước 2", exact: true }).click();
    assert.equal(await page.getByRole("combobox", { name: "Kỹ năng", exact: true }).first().inputValue(), "Reading");
    await page.getByRole("button", { name: "Lưu bản nháp" }).click();
    await page.getByText("Đã lưu bản nháp.", { exact: true }).waitFor();
    await page.getByRole("button", { name: "Xuất bản vào game" }).click();
    await confirm.getByRole("button", { name: "Xuất bản", exact: true }).click();
    await page.getByText("Đã xuất bản. Mở lại Thư viện để dùng nội dung mới.").waitFor();
    const download = await fetch(origin + "/api/export");
    assert.match(download.headers.get("content-disposition"), /StudioLearning\.json/u);
    const live = await download.json();
    assert.deepEqual(live, JSON.parse(await readFile(livePath, "utf8")));
    assert.equal(live.questions[0].answer, "The museum");
    assert.deepEqual(live.plans[0].steps.map(step => step.skill), ["Reading", "Speaking"]);

    for (const width of [375, 768, 1280, 1920]) {
      for (const colorScheme of ["light", "dark"]) {
        await page.setViewportSize({ width, height: 860 });
        await page.emulateMedia({ colorScheme, reducedMotion: "reduce" });
        assert.equal(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), true);
        await page.screenshot({ path: join(report, `studio-${width}-${colorScheme}.png`) });
      }
    }

    await page.getByRole("button", { name: /Chuyến tàu cuối tuần/u }).click();
    await page.setViewportSize({ width: 375, height: 860 });
    assert.equal(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), true);
    await page.screenshot({ path: join(report, "plan-editor-mobile.png"), fullPage: true });
    await page.getByRole("button", { name: "Xóa khỏi bản nháp" }).click();
    await confirm.getByRole("button", { name: "Xóa khỏi bản nháp" }).click();
    await page.getByText("Đã xóa khỏi bản nháp.", { exact: true }).waitFor();
    assert.equal(JSON.parse(await readFile(livePath, "utf8")).plans.length, 1);
    await page.goto(origin + "/guardians.html");
    await page.getByLabel("Tên quái").waitFor();
    await page.getByLabel("Tên quái").fill("Thần Cây");
    await page.getByLabel("Huy hiệu").fill("Mầm Non");
    await page.getByLabel("Lời thoại").first().fill("I lost a red scarf. Can you help me find it?");
    await page.getByLabel("Khu vực").selectOption("Dungeon");
    await page.getByLabel("Cấp độ").selectOption("C2");
    await page.locator("#save").click();
    await page.getByText("Đã lưu bản nháp.", {exact:true}).waitFor();
    await page.reload();
    await page.getByLabel("Tên quái").waitFor();
    assert.equal(await page.getByLabel("Tên quái").inputValue(), "Thần Cây");
    assert.equal(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), true);
    await page.screenshot({path:join(report,"guardian-mobile.png")});
    await page.setViewportSize({width:1280,height:820});
    await page.locator("#publish").click();
    await page.getByText("Đã xuất bản. Mở lại game để cập nhật.",{exact:true}).waitFor();
    await page.screenshot({path:join(report,"guardian-editor.png")});
    assert.equal(JSON.parse(await readFile(join(report,"StudioGuardians.json"),"utf8")).items[0].badge,"Mầm Non");
    assert.equal((await fetch(origin + "/api/guardians", {method:"PUT",headers,body:JSON.stringify(guard.draft)})).status,409);
    assert.deepEqual(uncaught, []);
    console.log("Web: keyboard focus, AI draft, save, search, order, publish, export and draft deletion passed");
    console.log("Published Windows QA fixture: " + livePath);
  } finally {
    await browser.close();
  }
} finally {
  studio.close();
}
