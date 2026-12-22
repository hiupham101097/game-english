import { randomBytes } from "node:crypto";
import { writeFile } from "node:fs/promises";
const key = () => randomBytes(32).toString("hex");
try {
  await writeFile(".dev.vars", "STUDIO_PASSWORD="+key()+"\nGAME_SYNC_TOKEN="+key()+"\n", {flag:"wx",mode:0o600});
  console.log("Đã tạo .dev.vars. Đăng nhập bằng admin và giá trị STUDIO_PASSWORD.");
} catch (error) {
  if (error.code !== "EEXIST") throw error;
  console.log("Giữ nguyên .dev.vars.");
}
