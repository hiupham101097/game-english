# English Adventure World — Codex Project Pack

Bộ tài liệu khởi tạo dự án game học tiếng Anh. Tài liệu được viết để Codex có thể đọc, lập kế hoạch và triển khai từng module.

## Quyết định mặc định trong bộ tài liệu
- Game engine: **Unity 3D**
- Phong cách: **3D Cartoon Fantasy Adventure RPG**
- Backend: **NestJS**
- Database: **PostgreSQL**
- MVP: người học A1, mở rộng A2 trở lên sau khi MVP được kiểm chứng.
- Mục tiêu: học thông qua nhiệm vụ, khám phá, hội thoại và mini-game; không chỉ làm quiz có điểm thưởng.

Các lựa chọn về phong cách và công nghệ là giả định khởi đầu dựa trên định hướng đã trao đổi. Có thể thay đổi trước khi triển khai.

## Cấu trúc
- `docs/`: Product brief, PRD, learning design, gameplay, architecture, roadmap, data model, API, QA.
- `codex/`: hướng dẫn và prompt để Codex làm việc an toàn theo từng bước.
- `unity/`: project Unity và quy ước kỹ thuật.
- `backend/`: API NestJS, migration PostgreSQL và kiểm thử tích hợp.
- `compose.yaml`: PostgreSQL 17 cho phát triển cục bộ.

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
2. Dùng **Add → Add project from disk** và chọn thư mục `unity/`. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi nhấn Play. Các hình khối của làng xuất hiện khi chạy scene.
3. Chọn **Vào làng**. Dùng **WASD**, phím mũi tên hoặc các nút trên màn hình. Đi tới Mira ở quảng trường, bấm **Gặp Mira** hoặc **E**. Từ màn Learning, chọn **Về làng**. Dùng **Về menu** để quay về menu hoặc **Esc** để quay lại từ làng hay màn Learning.
4. Trong **File → Build Profiles**, chọn Android, kiểm tra bốn scene có trong danh sách với Bootstrap đứng đầu, rồi chọn **Build And Run**. Lặp lại luồng trên điện thoại và kiểm tra thao tác cảm ứng ở vùng an toàn của màn hình.

Luồng Unity chạy độc lập bằng hình khối mẫu và màn Learning giữ chỗ. Vertical slice ở Phase 2 sẽ dùng Mira làm điểm vào cho một bài A1, Word Match, phản hồi và lưu tiến độ.

### Chạy API và PostgreSQL

Chạy từ thư mục gốc trên PowerShell. Cần Node.js 24 và Docker Compose. Nếu đã có PostgreSQL 17 riêng, dùng cơ sở dữ liệu trống phù hợp và đổi `DATABASE_URL` trong `backend/.env`.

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

## Cách dùng với Codex
1. Giải nén thư mục.
2. Mở thư mục gốc `english_adventure_codex_pack` bằng Codex.
3. Đọc `codex/AGENTS.md` và `docs/00_PRODUCT_BRIEF.md`.
4. Yêu cầu Codex lập kế hoạch trước, chưa sinh toàn bộ dự án cùng lúc.
5. Thực hiện lần lượt theo `docs/07_ROADMAP.md`, bắt đầu từ Phase 0 và Phase 1.
6. Sau mỗi phase: chạy test, cập nhật tài liệu, review thay đổi rồi mới tiếp tục.

## Nguyên tắc quan trọng
- Không tạo nội dung học thuật tùy tiện; mọi bài học phải có mục tiêu, cấp độ, đáp án và giải thích.
- Không dùng AI làm nguồn chân lý duy nhất cho đáp án ngữ pháp/phát âm.
- Không lưu API key trong Unity client.
- Không xây toàn bộ game 3D, AI, multiplayer và mọi cấp CEFR trong MVP.
- Dữ liệu bài học phải tách khỏi UI và gameplay để có thể cập nhật qua CMS/backend.
