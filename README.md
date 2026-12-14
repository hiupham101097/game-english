# English Adventure World

Đặc tả sản phẩm và roadmap nằm ở [bộ mô tả](ProjectNotes/README.md).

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
2. Dùng **Add → Add project from disk** và chọn thư mục gốc của repo. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi nhấn Play. Menu có tranh Starter Village. Cảnh chơi 3D có nhà mái ngói, đường lát đá và Knowledge Crystal. Màn Learning có chân dung Mira.
3. Lần đầu, game mở màn đánh giá để bạn chọn nhóm tuổi, mục tiêu và trả lời 6 câu. Chọn **Tới menu chính** để lưu lộ trình. Chỉ khi chọn **Bắt đầu chơi** từ menu thì game mới mở làng. Lần sau, game mở menu chính và có nút **Đánh giá lại**.
4. Dùng **WASD**, phím mũi tên hoặc các nút trên màn hình. Đi tới Mira ở quảng trường, bấm **Gặp Mira** hoặc **E**. Từ màn Learning, chọn **Về làng**. Dùng **Về menu** để quay về menu hoặc **Esc** để quay lại.
5. Trong **File → Build Profiles**, chọn Android, kiểm tra bốn scene có trong danh sách với Bootstrap đứng đầu, rồi chọn **Build And Run**. Lặp lại luồng trên điện thoại và kiểm tra thao tác cảm ứng ở vùng an toàn của màn hình.

Mira có bài A1 mẫu gồm nghe rồi chọn giờ, trả lời lời mời giới thiệu tên, đọc thông báo thư viện và xếp từ thành câu. Các câu nghe, đọc và xếp từ có phản hồi. Phần nói là tự luyện. Tiến độ bài được lưu trên thiết bị và có thể luyện lại sau khi hoàn thành. Hai mẫu giọng Anh Mỹ được tạo cục bộ bằng Piper, giọng LJSpeech Medium; dự án chỉ chứa WAV. [Nguồn giọng và thông tin giấy phép dữ liệu](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

Sau bốn phần, người chơi ghép ba từ tiếng Anh với nghĩa tiếng Việt trong **Word Match**. Chọn sai sẽ nhận gợi ý để tự thử lại. Ghép đúng sẽ hiện nghĩa và ví dụ song ngữ. Game lưu số lần chọn và từ đã ghép trên thiết bị trong lượt đầu. Khi quay lại Mira, **Luyện tiếp** mở lại từ đang dở. Kết quả cuối buổi hiện số câu đúng ngay lần đầu.

Bài đánh giá mẫu chấm điểm từ vựng, ngữ pháp và đọc hiểu để gợi ý mức bắt đầu trong A1. Nhóm tuổi có lựa chọn bỏ qua và mục tiêu dùng để gợi ý tình huống luyện tập. Hồ sơ lưu bằng PlayerPrefs trên thiết bị. Nội dung câu hỏi và ngưỡng xếp mức cần được người có chuyên môn tiếng Anh rà soát trước khi dùng để xếp lớp thực tế.

Tranh menu và chân dung Mira là minh họa tạo mới theo ảnh tham khảo, nằm trong `Assets/_Project/Resources/Visuals/`. Cả hai ảnh dùng màu sRGB và tắt mipmap cho uGUI. Chữ, nút và lời chào vẫn là phần tử Unity chỉnh sửa được.

### Kiểm thử Unity

Từ thư mục workspace, chạy:

```powershell
unity test . --editor-version 6000.5.8f1 --mode PlayMode
```

Trong Editor, mở **Test Runner → PlayMode** và chạy `FoundationFlowTests`. Bài kiểm thử kiểm tra luồng đánh giá trước khi vào làng, hồ sơ để vào lại, chuyển hướng khi hồ sơ lỗi, tương tác với Mira, đường quay lại và hình học của Knowledge Crystal. Kiểm tra thao tác cảm ứng, hiển thị và hiệu năng trên thiết bị Android.

### Phân tích playtest bằng AI

1. Trong Unity Editor, mở `Bootstrap.unity` và chọn **Tools → English Adventure → Record Next Playtest**. Nhấn Play, thử đi từ menu tới Mira rồi dừng Play Mode. Console hiện đường dẫn JSON trong `.playtest/`.
2. Từ thư mục gốc, thay `session.json` bằng tên file thật. Lệnh đầu tính thời gian giữa các mốc ngay trên máy. Lệnh sau gửi các mốc đã lọc tới OpenAI và trả đề xuất cải thiện bằng tiếng Việt kèm ID sự kiện và cách kiểm chứng.

```powershell
node tools/playtest/review.mjs .playtest/session.json
node --env-file-if-exists=.env tools/playtest/review.mjs .playtest/session.json --ai
```

Để bật AI, cấu hình `OPENAI_API_KEY` trong môi trường terminal hoặc trong `.env` cục bộ. `OPENAI_PLAYTEST_MODEL` cho phép đổi model. Trình ghi chỉ chạy trong Editor khi đã bật cho phiên kế tiếp. Bản ghi gồm tên mốc và thời gian, còn file JSON được loại khỏi Git. Nếu API lỗi, công cụ vẫn in số liệu cục bộ và trả exit code khác 0.

So sánh các phiên trước và sau khi sửa. Các mốc thiếu là đề bài để kiểm tra lại. Xác nhận thao tác cảm ứng, khả năng đọc và cảm nhận chơi bằng một phiên trên thiết bị. Chạy `node --test tools/playtest/review.test.mjs` để kiểm thử công cụ bằng dữ liệu mẫu và phản hồi API mô phỏng.

### AI soạn và rà câu hỏi A1 ở Phase 0

Từ thư mục gốc, dùng `OPENAI_API_KEY` trong môi trường hoặc tệp `.env` cục bộ cho hai lệnh gọi AI. `OPENAI_LEARNING_MODEL` cho phép chọn model khác hỗ trợ Structured Outputs.

```powershell
New-Item -ItemType Directory -Force .learning-review
node --env-file-if-exists=.env tools/learning-review/run.mjs draft reading 'Starter Village và thư viện' --count 3 --out .learning-review/draft.json
node --env-file-if-exists=.env tools/learning-review/run.mjs audit .learning-review/draft.json --out .learning-review/audit.json
node tools/learning-review/run.mjs score tools/learning-review/sample-bank.json tools/learning-review/sample-answers.json
```

Lệnh `draft` tạo câu hỏi, lựa chọn, đáp án và giải thích. Các kỹ năng hỗ trợ là từ vựng, ngữ pháp, đọc và nghe dạng trắc nghiệm. Câu nghe có transcript để chuẩn bị audio. Lệnh `audit` gửi nội dung câu hỏi cho AI tự giải độc lập và đối chiếu với đáp án đã khai báo. Báo cáo đánh dấu đáp án lệch, câu mơ hồ, thiếu đáp án và lỗi nội dung để người duyệt kiểm tra. Nếu AI đồng ý đáp án, kết quả vẫn là ý kiến tham khảo.

Lệnh `score` chạy cục bộ. Tệp lựa chọn dùng ID câu hỏi và số thứ tự đáp án từ 0; dùng `null` nếu bỏ qua. Bộ câu hỏi nháp chỉ cho điểm thử. Sau khi người có chuyên môn duyệt, ghi `status: "reviewed"` và tên người duyệt trong trường `reviewer`. Công cụ không tự sửa bộ câu hỏi và không đẩy dữ liệu vào Unity. Chỉ dùng nội dung biên soạn và câu trả lời mẫu trong Phase 0.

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

### Cloudflare Tunnel cho staging

Tunnel dùng để kiểm tra NestJS từ xa qua HTTPS. Mẫu cấu hình chỉ định tuyến `/api/v1/health` tới `127.0.0.1:3000`; các URL khác trả 404. Giữ backend và `cloudflared` trên cùng máy, giữ cổng API và PostgreSQL ở loopback. [Tài liệu cấu hình ingress](https://developers.cloudflare.com/tunnel/features/locally-managed-tunnels/configuration-file/)

1. Khi cần bật staging, cài `cloudflared`, đăng nhập vào Cloudflare, rồi tạo Named Tunnel cục bộ bằng `cloudflared tunnel create english-adventure-staging`. Dùng một hostname thuộc domain do tài khoản Cloudflare của bạn quản lý. [Hướng dẫn tạo tunnel](https://developers.cloudflare.com/tunnel/features/locally-managed-tunnels/create-local-tunnel/)
2. Từ thư mục gốc, copy `backend/cloudflare/tunnel.example.yml` thành `backend/cloudflare/tunnel.local.yml`. Thay UUID, đường dẫn file chứng thực trong thư mục `.cloudflared` và hostname. Giữ file chứng thực ngoài repo.
3. Kiểm tra origin và quy tắc định tuyến trước khi thêm DNS. Thay `api-staging.example.com` bằng hostname đã chọn.

```powershell
curl.exe -fsS http://127.0.0.1:3000/api/v1/health
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress validate
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress rule https://api-staging.example.com/api/v1/health
cloudflared tunnel --config backend/cloudflare/tunnel.local.yml ingress rule https://api-staging.example.com/api/v1/users/me
```

4. Khi muốn công bố endpoint health, dùng `cloudflared tunnel route dns english-adventure-staging api-staging.example.com` rồi chạy `cloudflared tunnel --config backend/cloudflare/tunnel.local.yml run english-adventure-staging`. Xác nhận health trả 200 qua HTTPS và `/api/v1/users/me` trả 404. Dừng connector và bỏ bản ghi DNS staging khi ngừng sử dụng.
