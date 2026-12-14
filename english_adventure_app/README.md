# English Adventure World

Đặc tả sản phẩm và roadmap nằm ở [bộ mô tả](../english_adventure_codex_pack/README.md).

## Phase 1 — Nền tảng kỹ thuật

Unity và NestJS nằm chung một repo Git để có thể cập nhật cùng tài liệu và hợp đồng API. Client dùng Unity 6.5 phiên bản `6000.5.8f1`, URP, uGUI, màn hình ngang và điều khiển đơn giản bằng bàn phím hoặc cảm ứng. Android là thiết bị nghiệm thu đầu tiên.

| Hạng mục | Tiêu chí nghiệm thu |
| --- | --- |
| Unity | Máy Android mở được menu, vào làng, di chuyển, gặp Mira và chuyển sang màn Learning. |
| PostgreSQL và API | Chạy migration được nhiều lần, health trả 200 sau migration và 503 khi schema chưa sẵn sàng. |
| Khung xác thực | Đăng ký, đăng nhập và đọc hồ sơ của chính tài khoản bằng JWT; request sai bị từ chối. |
| CI | Workflow GitHub Actions chạy build TypeScript và kiểm thử API với PostgreSQL. |

### Chạy Unity

1. Trong Unity Hub, cài Editor `6000.5.8f1` và kích hoạt license. Để build Android, thêm **Android Build Support** cùng Android SDK/NDK và OpenJDK, hoặc cấu hình SDK có sẵn trong **Preferences → External Tools**.
2. Dùng **Add → Add project from disk** và chọn thư mục `unity/`. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi nhấn Play. Hình khối của làng và Knowledge Crystal xuất hiện khi chạy scene.
3. Chọn **Vào làng**. Dùng **WASD**, phím mũi tên hoặc các nút trên màn hình. Đi tới Mira ở quảng trường, bấm **Gặp Mira** hoặc **E**. Từ màn Learning, chọn **Về làng**. Dùng **Về menu** để quay về menu hoặc **Esc** để quay lại từ làng hay màn Learning.
4. Trong **File → Build Profiles**, chọn Android, kiểm tra bốn scene có trong danh sách với Bootstrap đứng đầu, rồi chọn **Build And Run**. Lặp lại luồng trên điện thoại và kiểm tra thao tác cảm ứng ở vùng an toàn của màn hình.

Luồng Unity chạy độc lập bằng hình khối mẫu và màn Learning giữ chỗ. Vertical slice ở Phase 2 sẽ dùng Mira làm điểm vào cho một bài A1, Word Match, phản hồi và lưu tiến độ.

### Kiểm thử Unity

Từ thư mục workspace, chạy:

```powershell
unity test ./english_adventure_app/unity --editor-version 6000.5.8f1 --mode PlayMode
```

Trong Editor, mở **Test Runner → PlayMode** và chạy `FoundationFlowTests`. Bài kiểm thử đi từ Bootstrap đến Mira, kiểm tra nút tương tác theo khoảng cách, màn Learning, đường quay lại và hình học của Knowledge Crystal. Kiểm tra thao tác cảm ứng, hiển thị và hiệu năng trên thiết bị Android.

### Phân tích playtest bằng AI

1. Trong Unity Editor, mở `Bootstrap.unity` và chọn **Tools → English Adventure → Record Next Playtest**. Nhấn Play, thử đi từ menu tới Mira rồi dừng Play Mode. Console hiện đường dẫn JSON trong `english_adventure_app/.playtest/`.
2. Từ thư mục `english_adventure_app/`, thay `session.json` bằng tên file thật. Lệnh đầu tính thời gian giữa các mốc ngay trên máy. Lệnh sau gửi các mốc đã lọc tới OpenAI và trả đề xuất cải thiện bằng tiếng Việt kèm ID sự kiện và cách kiểm chứng.

```powershell
node tools/playtest/review.mjs .playtest/session.json
node --env-file-if-exists=.env tools/playtest/review.mjs .playtest/session.json --ai
```

Để bật AI, cấu hình `OPENAI_API_KEY` trong môi trường terminal hoặc trong `english_adventure_app/.env` cục bộ. `OPENAI_PLAYTEST_MODEL` cho phép đổi model. Trình ghi chỉ chạy trong Editor khi đã bật cho phiên kế tiếp. Bản ghi gồm tên mốc và thời gian, còn file JSON được loại khỏi Git. Nếu API lỗi, công cụ vẫn in số liệu cục bộ và trả exit code khác 0.

So sánh các phiên trước và sau khi sửa. Các mốc thiếu là đề bài để kiểm tra lại. Xác nhận thao tác cảm ứng, khả năng đọc và cảm nhận chơi bằng một phiên trên thiết bị. Chạy `node --test tools/playtest/review.test.mjs` để kiểm thử công cụ bằng dữ liệu mẫu và phản hồi API mô phỏng.

### Chạy API và PostgreSQL

Chạy từ thư mục `english_adventure_app/` trên PowerShell. Cần Node.js 24 và Docker Compose. Nếu đã có PostgreSQL 17 riêng, dùng cơ sở dữ liệu trống phù hợp và đổi `DATABASE_URL` trong `backend/.env`.

```powershell
docker compose up -d --wait postgres
Set-Location backend
Copy-Item .env.example .env
npm.cmd ci
npm.cmd run build
```

Tạo khóa cục bộ bằng `node -e "console.log(require('node:crypto').randomBytes(32).toString('hex'))"` rồi điền kết quả vào `JWT_SECRET` trong `backend/.env`. Sau đó chạy:

```powershell
npm.cmd run migrate
npm.cmd start
```

Mở `http://127.0.0.1:3000/api/v1/docs` để thử đăng ký, đăng nhập và gọi `GET /api/v1/users/me` bằng Bearer token. `GET /api/v1/health` kiểm tra kết nối và bảng người dùng. Auth Phase 1 phát access token 15 phút; refresh, logout và giới hạn tần suất sẽ cần bổ sung trước khi mở API cho người dùng thật.

Chạy `npm.cmd test` trong `backend/` để kiểm tra API với PostgreSQL. Tài khoản kết nối cần quyền tạo schema kiểm thử. Bộ test tự tạo và dọn schema riêng.
