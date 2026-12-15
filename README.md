# English Adventure World

Đặc tả sản phẩm và roadmap nằm ở [bộ mô tả](ProjectNotes/README.md).

## Phase 1 — Nền tảng kỹ thuật

Unity và NestJS nằm chung một repo Git để có thể cập nhật cùng tài liệu và hợp đồng API. Client dùng Unity 6.5 phiên bản `6000.5.8f1`, URP và uGUI. Nghiệm thu trên Windows x64 trước, sau đó tích hợp Android và iOS khi bản desktop ổn định.

| Hạng mục | Tiêu chí nghiệm thu |
| --- | --- |
| Unity | Bản Windows mở bài đánh giá trước menu, vào làng bằng nút bắt đầu, di chuyển, gặp Mira và chuyển sang màn Learning. |
| PostgreSQL và API | Chạy migration được nhiều lần, health trả 200 sau migration và 503 khi schema chưa sẵn sàng. |
| Khung xác thực | Đăng ký, đăng nhập và đọc hồ sơ của chính tài khoản bằng JWT; request sai bị từ chối. |
| CI | Workflow GitHub Actions chạy build TypeScript và kiểm thử API với PostgreSQL. |

### Chạy bản Windows

Giải nén toàn bộ `Builds/EnglishAdventureWorld-Phase2-Windows-x64.zip` rồi mở `EnglishAdventureWorld.exe` trong thư mục vừa giải nén. Bản build trong workspace nằm ở `Builds/Windows/Phase2/`. [Tệp cần có trong bản Windows Unity](https://docs.unity.com/en-us/engine/6000.5/manual/platform-specific/windows/standalone-binaries)

### Chạy Unity

1. Trong Unity Hub, cài Editor `6000.5.8f1` và kích hoạt license.
2. Dùng **Add → Add project from disk** và chọn thư mục gốc của repo. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi nhấn Play. Menu có tranh Starter Village. Cảnh chơi 3D có nhà mái ngói, đường lát đá và Knowledge Crystal. Màn Learning có chân dung Mira.
3. Lần đầu, game mở màn đánh giá để bạn chọn nhóm tuổi, mục tiêu và trả lời 6 câu. Chọn **Tới menu chính** để lưu lộ trình. Chỉ khi chọn **Bắt đầu chơi** từ menu thì game mới mở làng. Lần sau, game mở menu chính và có nút **Đánh giá lại**.
4. Dùng **WASD**, phím mũi tên hoặc các nút trên màn hình. Đi tới Mira ở quảng trường, bấm **Gặp Mira** hoặc **E**. Từ màn Learning, chọn **Về làng**. Dùng **Về menu** để quay về menu hoặc **Esc** để quay lại.

Mira có bài A1 mẫu gồm nghe rồi chọn giờ, trả lời lời mời giới thiệu tên, đọc thông báo thư viện và xếp từ thành câu. Phần nghe, đọc và xếp từ hiện gợi ý khi trả lời sai và giải thích sau khi trả lời đúng. Lượt đầu lưu số lần làm từng phần và phần đã hoàn thành trên thiết bị. Phần nói ghi nhận xác nhận tự luyện. Tiến độ từ bản trước tiếp tục dùng được. Hai mẫu giọng Anh Mỹ được tạo cục bộ bằng Piper, giọng LJSpeech Medium. Dự án lưu hai tệp WAV. [Nguồn giọng và thông tin giấy phép dữ liệu](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

Trong lời chào của Mira, chọn **Từ vựng** để xem 10 từ và cụm từ A1 về sinh hoạt hằng ngày. Mỗi mục có nghĩa tiếng Việt, câu ví dụ tiếng Anh và bản dịch. Có thể xem lại sau khi hoàn thành hoặc quay về để luyện tiếp từ chỗ đang dở.

Sau bốn phần, người chơi ghép ba từ tiếng Anh với nghĩa tiếng Việt trong **Word Match**. Chọn sai sẽ nhận gợi ý để tự thử lại. Ghép đúng sẽ hiện nghĩa và ví dụ song ngữ. Game lưu số lần chọn và từ đã ghép trên thiết bị trong lượt đầu. Khi quay lại Mira, **Luyện tiếp** mở lại từ đang dở. Kết quả cuối buổi hiện số từ ghép đúng ngay lần đầu. Sau khi hoàn thành Word Match, Mira hiển thị lại kết quả lượt đầu cạnh nút **Luyện lại**. Buổi luyện lại có kết quả riêng ở cuối buổi.

Hoàn thành buổi luyện đầu tiên với Mira được **20 XP**, kể cả khi đã dùng gợi ý hoặc trả lời lại. Game tính phần thưởng từ tiến độ đã lưu trên thiết bị, nên hồ sơ đã hoàn thành từ bản trước cũng hiện 20 XP. Mở lại game hay luyện thêm vẫn giữ mức thưởng này.

Chỉ dẫn trong làng cập nhật theo tiến độ đã lưu. Khi đang học dở, chỉ dẫn nhắc gặp Mira để luyện tiếp. Khi đã làm xong bốn phần và Word Match, chỉ dẫn báo đã hoàn thành buổi học. Bản Phase 2 nằm ở `Builds/Windows/Phase2/EnglishAdventureWorld.exe`.

Bài đánh giá mẫu chấm điểm từ vựng, ngữ pháp và đọc hiểu để gợi ý mức bắt đầu trong A1. Nhóm tuổi có lựa chọn bỏ qua và mục tiêu dùng để gợi ý tình huống luyện tập. Hồ sơ lưu bằng PlayerPrefs trên thiết bị. AI rà nội dung cho bản thử nội bộ. Các ngưỡng hiện tại phục vụ gợi ý bài luyện trong game.

Nội dung bài Mira nằm trong `Assets/_Project/Resources/MiraDailyLife.json`. Bản Windows nạp bộ dữ liệu đóng gói qua `IMiraLessonRepository` và dùng được khi mất mạng. Nguồn ngoại tuyến đối chiếu ID từ vựng và các đáp án trước khi mở bài. Bản lưu Word Match v1 dùng thứ tự thẻ `library`, `book`, `school`. Nếu đổi số lượng hoặc thứ tự các thẻ của bài này, cần phiên bản dữ liệu và cách chuyển đổi tiến độ tương ứng. [Unity 6.5 Resources.Load](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/resources/load)

Tranh menu và chân dung Mira là minh họa tạo mới theo ảnh tham khảo, nằm trong `Assets/_Project/Resources/Visuals/`. Cả hai ảnh dùng màu sRGB và tắt mipmap cho uGUI. Chữ, nút và lời chào vẫn là phần tử Unity chỉnh sửa được.

### Kiểm thử Unity

Từ thư mục workspace, chạy:

```powershell
unity test . --editor-version 6000.5.8f1 --mode PlayMode
```

Trong Editor, mở **Test Runner → PlayMode** và chạy `FoundationFlowTests`. Bài kiểm thử kiểm tra luồng đánh giá trước khi vào làng, hồ sơ để vào lại, chuyển hướng khi hồ sơ lỗi, điều khiển bằng nút trên màn hình, tương tác với Mira và lưu tiến độ Word Match.

Để kiểm tra việc mở lại tiến độ trên Windows, dùng `unity editors` để tìm đường dẫn `Unity.exe` của Editor `6000.5.8f1` rồi thay đường dẫn mẫu trong lệnh sau. Lệnh build một player kiểm thử có hồ sơ riêng, chạy ẩn ba lần để kiểm tra lưu giữa buổi, tiếp tục đến khi hoàn thành và xem lại kết quả cùng XP sau khi mở game. Báo cáo nằm trong `Logs/phase-1-windows-acceptance-*`.

```powershell
./tools/test-windows-foundation.ps1 -EditorPath 'C:/Program Files/Unity/Hub/Editor/6000.5.8f1/Editor/Unity.exe'
```

Để tạo bản Windows x64 từ thư mục gốc, chạy lệnh sau. Bản build dùng bốn scene trong Build Settings, với Bootstrap đứng đầu.

```powershell
unity build . --target StandaloneWindows64 --output-path Builds/Windows/Phase2/EnglishAdventureWorld.exe --allow-dirty-build --log-file Logs/phase-2-windows.log
```

Khi tới đợt tích hợp Android, có thể tạo lại APK Development với Android Build Support, SDK, NDK và JDK.

```powershell
unity build . --target Android --execute-method EnglishAdventure.Editor.InternalAndroidBuild.Build --output-path Builds/Android/EnglishAdventureWorld-phase1.apk --log-file Logs/phase-1-android.log
```

### Phân tích playtest bằng AI

1. Trong Unity Editor, mở `Bootstrap.unity` và chọn **Tools → English Adventure → Record Next Playtest**. Nhấn Play, thử đi từ menu tới Mira rồi dừng Play Mode. Console hiện đường dẫn JSON trong `.playtest/`.
2. Từ thư mục gốc, thay `session.json` bằng tên file thật. Lệnh đầu tính thời gian giữa các mốc ngay trên máy. Lệnh sau gửi các mốc đã lọc tới OpenAI và trả đề xuất cải thiện bằng tiếng Việt kèm ID sự kiện và cách kiểm chứng.

```powershell
node tools/playtest/review.mjs .playtest/session.json
node --env-file-if-exists=.env tools/playtest/review.mjs .playtest/session.json --ai
```

Để bật AI, cấu hình `OPENAI_API_KEY` trong môi trường terminal hoặc trong `.env` cục bộ. `OPENAI_PLAYTEST_MODEL` cho phép đổi model. Trình ghi chỉ chạy trong Editor khi đã bật cho phiên kế tiếp. Bản ghi gồm tên mốc và thời gian, còn file JSON được loại khỏi Git. Nếu API lỗi, công cụ vẫn in số liệu cục bộ và trả exit code khác 0.

So sánh các phiên trước và sau khi sửa. Các mốc thiếu là đề bài để kiểm tra lại. Xác nhận thao tác cảm ứng, khả năng đọc và cảm nhận chơi bằng một phiên trên thiết bị. Chạy `node --test tools/playtest/review.test.mjs` để kiểm thử công cụ bằng dữ liệu mẫu và phản hồi API mô phỏng.

### AI soạn, rà và tự duyệt câu hỏi A1 ở Phase 0

Trong môi trường terminal hoặc tệp `.env` cục bộ, đặt `GEMINI_API_KEY` để dùng Gemini. Model mặc định là `gemini-3.5-flash-lite` và có thể đổi qua `GEMINI_LEARNING_MODEL`. Khi chỉ có `OPENAI_API_KEY`, công cụ dùng OpenAI và đọc model từ `OPENAI_LEARNING_MODEL` nếu có. Chạy các lệnh sau từ thư mục gốc.

```powershell
New-Item -ItemType Directory -Force .learning-review
node --env-file-if-exists=.env tools/learning-review/run.mjs draft reading 'Starter Village và thư viện' --count 3 --out .learning-review/draft.json
node --env-file-if-exists=.env tools/learning-review/run.mjs approve .learning-review/draft.json --out .learning-review/review.json
node tools/learning-review/run.mjs score tools/learning-review/sample-bank.json tools/learning-review/sample-answers.json
```

Lệnh `draft` tạo câu hỏi, lựa chọn, đáp án và giải thích cho bài trắc nghiệm từ vựng, ngữ pháp, đọc hoặc nghe. Câu nghe có transcript để chuẩn bị audio. Lệnh `audit` cho AI giải một lượt và ghi nhận các lỗi để tham khảo.

Lệnh `approve` dùng cùng một model để giải hai lượt. AI nhận câu hỏi, lựa chọn và transcript nếu có. Lượt hai đổi vị trí của mọi phương án. Với câu đọc và nghe, AI còn rà riêng đề và transcript để phát hiện cách hiểu khác có thể bị các lựa chọn che khuất. Bộ câu hỏi có `status: "reviewed"` khi hai lượt đều khớp đáp án gốc và mọi câu qua rà soát ngữ cảnh. Câu mơ hồ, thiếu đáp án, lệch đáp án hoặc có lỗi nội dung khiến cả bộ giữ `status: "draft"`, lưu ID câu lỗi và trả mã thoát 1. Lỗi gọi API cũng trả mã thoát 1 và dừng trước khi ghi kết quả. Dùng tên tệp mới cho mỗi lần chạy.

Lệnh `score` đối chiếu đáp án cục bộ theo ID câu và chỉ số bắt đầu từ 0. Dùng `null` nếu bỏ qua. Bộ câu hỏi nháp chỉ cho điểm thử. Phạm vi tự duyệt là trắc nghiệm dùng cho bản thử nội bộ. Phần nghe duyệt theo transcript cần kiểm tra WAV riêng. Phase 0 chỉ gửi nội dung biên soạn và câu trả lời mẫu qua công cụ phát triển.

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
