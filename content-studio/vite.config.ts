import { defineConfig } from "vite";
import { cloudflare } from "@cloudflare/vite-plugin";
import { copyFileSync, mkdirSync, readFileSync, writeFileSync } from "node:fs";
mkdirSync(".cloud-assets", {recursive:true});
for (const name of ["activities.html","activities.mjs","activities.css","login.html","account.html","account.mjs","learning-report.mjs","account.css","index.html","styles.css","studio.mjs","schema.mjs","guardians.html","guardians.css","guardians.mjs"])
  writeFileSync(".cloud-assets/"+name, readFileSync("public/"+name,"utf8")
    .replace('<a href="/guardians.html"', '<a href="/activities.html">Nghe, nói, viết</a><a href="/guardians.html"')
    .replace('<div class="release">','<button type="button" id="logout">Đăng xuất</button><script type="module" src="/account.mjs"></script><div class="release">')
    .replaceAll("Xuất bản vào game","Xuất bản lên Cloudflare")
    .replaceAll("Game trên máy này sẽ nhận câu hỏi và lộ trình mới khi mở lại Thư viện.","Game tự cập nhật khi mở lại.")
    .replaceAll("Xuất bản, sau đó mở lại Thư viện trong game.","Game tự cập nhật khi mở lại.")
    .replaceAll("Đã xuất bản. Mở lại Thư viện để dùng nội dung mới.","Đã xuất bản. Game tự cập nhật khi mở lại.")
    .replaceAll("Đã xuất bản. Mở lại game để cập nhật.","Đã xuất bản. Game tự cập nhật khi mở lại."));
copyFileSync("../Assets/_Project/Resources/Visuals/AdventureForest.png", ".cloud-assets/forest.png");
export default defineConfig({publicDir: ".cloud-assets", plugins:[cloudflare()]});
