import { createHash, randomUUID } from "node:crypto";
import { createReadStream, createWriteStream } from "node:fs";
import { copyFile, mkdir, mkdtemp, readdir, realpath, rename, rm, stat } from "node:fs/promises";
import { spawnSync } from "node:child_process";
import { basename, dirname, join } from "node:path";
import { pipeline } from "node:stream/promises";
import { fileURLToPath } from "node:url";

const root = fileURLToPath(new URL("../.local-speech/", import.meta.url));
const assets = [
  ["whisper.zip", "https://github.com/ggml-org/whisper.cpp/releases/download/b4938/whisper-bin-x64.zip",
    "c2a4b60edb11f7e11a9191ffb50929535527d4d91c9903dbe3e554583bbbc63d"],
  ["llama.zip", "https://github.com/ggml-org/llama.cpp/releases/download/b6397/llama-b6397-bin-win-cpu-x64.zip",
    "134675b6f047dc7935302cb80cbb015a9bff03ccd5f7ec87af7ef0982f9b811e"],
  ["models/ggml-small.en-q5_1.bin", "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-small.en-q5_1.bin",
    "bfdff4894dcb76bbf647d56263ea2a96645423f1669176f4844a1bf8e478ad30"],
  ["models/qwen2.5-1.5b-instruct-q4_k_m.gguf", "https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF/resolve/91cad51170dc346986eccefdc2dd33a9da36ead9/qwen2.5-1.5b-instruct-q4_k_m.gguf",
    "6a1a2eb6d15622bf3c96857206351ba97e1af16c30d7a74ee38970e434e9407e"],
  ["licenses/whisper.cpp.txt", "https://raw.githubusercontent.com/ggml-org/whisper.cpp/b4938/LICENSE"],
  ["licenses/whisper-model.txt", "https://raw.githubusercontent.com/openai/whisper/main/LICENSE"],
  ["licenses/llama.cpp.txt", "https://raw.githubusercontent.com/ggml-org/llama.cpp/b6397/LICENSE"],
  ["licenses/qwen.txt", "https://huggingface.co/Qwen/Qwen2.5-1.5B-Instruct-GGUF/resolve/91cad51170dc346986eccefdc2dd33a9da36ead9/LICENSE"],
];

async function valid(path, checksum) {
  if (!(await stat(path).catch(() => null))?.size) return false;
  if (!checksum) return true;
  const hash = createHash("sha256");
  for await (const part of createReadStream(path)) hash.update(part);
  return hash.digest("hex") === checksum;
}

async function download([name, url, checksum]) {
  const destination = join(root, name);
  if (await valid(destination, checksum)) return;
  await mkdir(dirname(destination), { recursive: true });
  const temporary = destination + "." + randomUUID() + ".download";
  try {
    const response = await fetch(url, { signal: AbortSignal.timeout(15 * 60_000) });
    if (!response.ok) throw new Error(`${name}: HTTP ${response.status}`);
    await pipeline(response.body, createWriteStream(temporary, { flags: "wx" }));
    if (!await valid(temporary, checksum)) throw new Error(`${name}: checksum differs`);
    await rename(temporary, destination);
    console.log(`Ready ${name}`);
  } finally {
    await rm(temporary, { force: true });
  }
}

async function extract(engine, executable) {
  const output = join(root, engine);
  await mkdir(output, { recursive: true });
  const scratch = await mkdtemp(join(root, "unpack-"));
  try {
    const result = spawnSync("tar.exe", ["-xf", join(root, engine + ".zip"), "-C", scratch], { encoding: "utf8" });
    if (result.status !== 0) throw new Error(result.stderr || `Could not expand ${engine}.`);
    const entries = await readdir(scratch, { recursive: true });
    const main = entries.find(path => basename(path).toLowerCase() === executable);
    if (!main) throw new Error(`Missing ${executable} in ${engine} release.`);
    for (const entry of entries) {
      if (dirname(entry) !== dirname(main)) continue;
      if (basename(entry) !== executable && !entry.toLowerCase().endsWith(".dll")) continue;
      await copyFile(join(scratch, entry), join(output, basename(entry)));
    }
    console.log(`Ready ${executable}`);
  } finally {
    const resolved = await realpath(scratch);
    if (dirname(resolved) === await realpath(root) && basename(resolved).startsWith("unpack-"))
      await rm(resolved, { recursive: true, force: true });
  }
}

const prerequisites = await Promise.allSettled(assets.map(download));
const errors = prerequisites.filter(result => result.status === "rejected").map(result => result.reason);
if (errors.length) throw new AggregateError(errors, "Local speech setup failed.");
await Promise.all([extract("whisper", "whisper-cli.exe"), extract("llama", "llama-cli.exe")]);
