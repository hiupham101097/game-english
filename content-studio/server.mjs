import { initialGuardians, validateGuardians } from "./guardian-schema.mjs";
import { createServer } from "node:http";
import { randomUUID } from "node:crypto";
import { mkdir, readFile, rename, rm, writeFile } from "node:fs/promises";
import { dirname, join } from "node:path";
import { homedir } from "node:os";
import { fileURLToPath } from "node:url";
import { emptyCatalog, validateCatalog } from "./public/schema.mjs";
import { assistRequest, makeAssistant } from "./assist.mjs";

const root = dirname(fileURLToPath(import.meta.url));
const maxBytes = 2 * 1024 * 1024;
const contentFile = "StudioLearning.json";
const gameFolder = join(homedir(), "AppData", "LocalLow", "English Adventure", "English Adventure World");
const draftFile = join(root, "data", "draft.json");
const guardianBase = join(root, "..", "Assets", "_Project", "Resources", "GuardianQuests.json");
const media = new Map([
  ...["guardians.html", "guardians.mjs", "guardians.css"].map(name =>
    ["/" + name, [join(root, "public", name), ({html:"text/html",mjs:"text/javascript",css:"text/css"})[name.split(".")[1]] + "; charset=utf-8"]]),
  ["/", [join(root, "public", "index.html"), "text/html; charset=utf-8"]],
  ["/styles.css", [join(root, "public", "styles.css"), "text/css; charset=utf-8"]],
  ["/studio.mjs", [join(root, "public", "studio.mjs"), "text/javascript; charset=utf-8"]],
  ["/schema.mjs", [join(root, "public", "schema.mjs"), "text/javascript; charset=utf-8"]],
  ["/forest.png", [join(root, "..", "Assets", "_Project", "Resources", "Visuals", "AdventureForest.png"), "image/png"]],
]);

class RequestError extends Error {
  constructor(status, message) {
    super(message);
    this.status = status;
  }
}

async function readCatalog(path, allowTimestamp = false) {
  let source;
  try {
    source = await readFile(path, "utf8");
  } catch (error) {
    if (error.code === "ENOENT") return null;
    throw error;
  }
  const catalog = JSON.parse(source);
  const { publishedAt, ...data } = catalog ?? {};
  if (validateCatalog(data) || (allowTimestamp ? !Number.isFinite(Date.parse(publishedAt)) : publishedAt !== undefined))
    throw new Error("Catalog on disk is invalid.");
  return catalog;
}

async function writeCatalog(path, data) {
  await mkdir(dirname(path), { recursive: true });
  const temporary = path + "." + randomUUID() + ".tmp";
  try {
    await writeFile(temporary, JSON.stringify(data, null, 2) + "\n", { encoding: "utf8", flag: "wx" });
    await rename(temporary, path);
  } finally {
    await rm(temporary, { force: true });
  }
}

async function jsonBody(request) {
  if (request.headers["content-type"]?.split(";")[0] !== "application/json")
    throw new RequestError(415, "Yêu cầu cần dùng dữ liệu JSON.");
  if (Number(request.headers["content-length"]) > maxBytes)
    throw new RequestError(413, "Dữ liệu quá lớn.");
  const parts = [];
  let size = 0;
  for await (const chunk of request.iterator({ destroyOnReturn: false })) {
    size += chunk.length;
    if (size > maxBytes) throw new RequestError(413, "Dữ liệu quá lớn.");
    parts.push(chunk);
  }
  try {
    return JSON.parse(Buffer.concat(parts).toString("utf8"));
  } catch {
    throw new RequestError(400, "Dữ liệu JSON không hợp lệ.");
  }
}

export function createStudio({ draftPath = draftFile, livePath = join(gameFolder, contentFile),
  assistant = makeAssistant() } = {}) {
  const questDraft = join(dirname(draftPath), "guardian-draft.json");
  const questLive = join(dirname(livePath), "StudioGuardians.json");
  async function guardians() {
    const read = async path => {
      try { return JSON.parse(await readFile(path, "utf8")); }
      catch (error) { if (error.code !== "ENOENT") throw error; return null; }
    };
    const saved = await read(questDraft);
    const live = await read(questLive);
    const base = await read(guardianBase);
    const draft = saved && saved.revision >= (live?.revision ?? 0) ? saved : live ?? initialGuardians(base);
    if (!validateGuardians(draft)) throw new RequestError(422,"Dữ liệu nhiệm vụ không hợp lệ.");
    return {draft, published:live?.revision ?? null};
  }
  let pendingWrite = Promise.resolve();
  function queueWrite(operation) {
    const result = pendingWrite.then(operation);
    pendingWrite = result.catch(() => {});
    return result;
  }

  async function getState() {
    const published = await readCatalog(livePath, true);
    const { publishedAt, ...liveDraft } = published ?? emptyCatalog();
    const saved = await readCatalog(draftPath);
    const draft = saved && saved.revision >= liveDraft.revision ? saved : liveDraft;
    return { draft, published, aiAvailable: Boolean(assistant) };
  }

  const server = createServer(async (request, response) => {
    response.setHeader("Cache-Control", "no-store");
    response.setHeader("X-Content-Type-Options", "nosniff");
    response.setHeader("Content-Security-Policy",
      "default-src 'none'; script-src 'self'; style-src 'self'; img-src 'self'; connect-src 'self'; base-uri 'none'; form-action 'self'; frame-ancestors 'none'");
    function json(status, body) {
      response.writeHead(status, { "Content-Type": "application/json; charset=utf-8" });
      response.end(JSON.stringify(body));
    }

    try {
      const host = "127.0.0.1:" + server.address().port;
      if (request.headers.host !== host) throw new RequestError(403, "Hãy mở web qua địa chỉ 127.0.0.1.");
      const path = String(request.url).split("?")[0];
      if (request.method === "GET" && media.has(path)) {
        const [file, contentType] = media.get(path);
        const body = await readFile(file);
        response.writeHead(200, { "Content-Type": contentType });
        return response.end(body);
      }
      if (request.method === "GET" && path === "/api/state") return json(200, await getState());
      if (request.method === "GET" && path === "/api/export") {
        const published = await readCatalog(livePath, true);
        if (!published) throw new RequestError(404, "Chưa có nội dung xuất bản.");
        response.setHeader("Content-Disposition", `attachment; filename="${contentFile}"`);
        return json(200, published);
      }

      if (request.method === "GET" && path === "/api/guardians") return json(200, await guardians());
      const questSave = request.method === "PUT" && path === "/api/guardians";
      const questPublish = request.method === "POST" && path === "/api/guardians/publish";
      const save = request.method === "PUT" && path === "/api/draft";
      const publish = request.method === "POST" && path === "/api/publish";
      const assist = request.method === "POST" && path === "/api/assist";
      if (!save && !publish && !assist && !questSave && !questPublish) throw new RequestError(404, "Không tìm thấy.");
      if (request.headers.origin !== "http://" + host || request.headers["x-studio-write"] !== "1")
        throw new RequestError(403, "Yêu cầu ghi cần được gửi từ web quản trị trên máy này.");
      const body = await jsonBody(request);
      if (questSave || questPublish) return json(200, await queueWrite(async () => {
        const {draft, published} = await guardians();
        if (body?.revision !== draft.revision) throw new RequestError(409,"Bản nháp đã thay đổi. Tải lại trang trước khi lưu.");
        if (questPublish) {
          await writeCatalog(questLive, draft);
          return {draft, published:draft.revision};
        }
        if (!validateGuardians(body)) throw new RequestError(422,"Kiểm tra độ dài, đáp án trùng, dấu gạch chéo hoặc ký tự < >.");
        const next = {revision:draft.revision + 1, items:body.items};
        await writeCatalog(questDraft, next);
        return {draft:next, published};
      }));
      if (assist) {
        if (!assistant) throw new RequestError(503, "Máy này chưa cấu hình khóa AI.");
        const input = assistRequest(body);
        if (!input) throw new RequestError(422, "Kiểm tra chủ đề, nhóm tuổi và mục tiêu.");
        try {
          return json(200, { entry: await assistant(input) });
        } catch {
          throw new RequestError(502, "AI chưa trả về bản nháp dùng được. Thử lại hoặc tiếp tục soạn tay.");
        }
      }
      return json(200, await queueWrite(async () => {
        const { draft, published, aiAvailable } = await getState();
        if (body?.revision !== draft.revision)
          throw new RequestError(409, "Bản nháp đã thay đổi ở cửa sổ khác. Hãy tải lại trước khi lưu.");
        if (save) {
          const error = validateCatalog(body);
          if (error) throw new RequestError(422, error);
          const next = { ...body, revision: draft.revision + 1 };
          await writeCatalog(draftPath, next);
          return { draft: next, published, aiAvailable };
        }
        if (published?.revision === draft.revision) return { draft, published, aiAvailable };
        const next = { ...draft, publishedAt: new Date().toISOString() };
        await writeCatalog(livePath, next);
        return { draft, published: next, aiAvailable };
      }));
    } catch (error) {
      if (!(error instanceof RequestError)) console.error(error.message);
      if (!response.headersSent)
        json(error.status ?? 500, { message: error.status ? error.message : "Chưa đọc hoặc ghi được nội dung. Kiểm tra thư mục lưu rồi thử lại." });
    }
  });
  return server;
}

if (process.argv[1] && process.argv[1] === fileURLToPath(import.meta.url)) {
  const port = Number(process.env.ENGLISH_STUDIO_PORT ?? 4173);
  const studio = createStudio();
  studio.on("error", error => {
    console.error(error.code === "EADDRINUSE" ? `Cổng ${port} đang được dùng.` : error.message);
    process.exitCode = 1;
  });
  studio.listen(port, "127.0.0.1", () => console.log(`http://127.0.0.1:${studio.address().port}`));
}
