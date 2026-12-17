# Development Roadmap

Thời gian dưới đây là ước lượng định hướng cho cá nhân/nhóm nhỏ, không phải cam kết.

## Phase 0 — Discovery (1–2 tuần)
- Chốt persona, mục tiêu và MVP.
- Dùng AI rà nội dung A1 cho bản thử nội bộ, gồm đáp án, độ rõ của nhiệm vụ và tiêu chí đạt.
- Tạo wireframe và flow.
- Chốt asset style guide.
**Tiêu chí chốt Phase 0.** Chủ dự án duyệt PRD, GDD, wireframe và backlog. AI duyệt nội dung A1 của bản thử nội bộ. Công cụ AI soạn, tự duyệt và chấm trắc nghiệm có bằng chứng chạy đầu cuối. [Hồ sơ nghiệm thu Phase 0](09_PHASE_0_DISCOVERY.md)

**Đã chốt nội bộ ngày 14/12/2026.** Thiết kế và nội dung A1 mẫu đã duyệt. Quy trình soạn, tự duyệt và chấm đã chạy đầu cuối với Gemini API. Bằng chứng gồm bộ đạt và các câu mơ hồ bị giữ lại. [Kết quả kiểm tra Phase 0](09_PHASE_0_DISCOVERY.md)

## Phase 1 — Technical foundation (1–2 tuần)
- Tạo Unity project.
- Thiết lập Git, scenes, input, camera.
- Tạo NestJS project và PostgreSQL.
- Health check, auth skeleton, CI cơ bản.
**Gate:** bản Windows x64 chạy được luồng nền và API hoạt động. Từ 15/12/2026, Windows là nền tảng nghiệm thu đầu tiên. Android và iOS tích hợp sau khi bản desktop ổn định.

**Kết quả cục bộ ngày 14/12/2026.** Unity Personal đã kích hoạt trên máy và project dùng Editor `6000.5.8f1`. Cấu hình Android đặt API tối thiểu 26 và API đích 36, dùng IL2CPP với ARMv7 và ARM64. Bộ kiểm thử NestJS trên PostgreSQL 17.12 qua 2 ca tích hợp, gồm migration chạy đồng thời, health trước và sau migration, đăng ký, đăng nhập và bảo vệ hồ sơ.

Mẫu Cloudflare Tunnel qua kiểm tra `ingress validate`. Trên hostname mẫu, chỉ `/api/v1/health` khớp origin. Các đường dẫn và hostname còn lại đã thử đều khớp quy tắc 404. HTTPS qua hostname staging thật vẫn cần xác minh sau khi có tunnel và DNS.

**Đối chiếu API và công cụ ngày 15/12/2026.** Trên cụm PostgreSQL thử mới khởi tạo, bản build TypeScript và cả 2 ca API đạt. Bộ kiểm thử công cụ AI đạt 18/18 ca. Workflow GitHub Actions chứa các bước tương ứng. Lượt đối chiếu này chạy cục bộ. Báo cáo API và Cloudflare nằm ở `Logs/phase-1-backend-recheck.log` và `Logs/phase-1-cloudflare-recheck.log`.

**Unity Play Mode đạt 2/2 ca ngày 15/12/2026.** Bài kiểm thử đi từ thiết lập hồ sơ tới menu và Starter Village, giữ nút điều hướng để đi tới Mira, xác nhận nhân vật dừng khi nhả nút, thử sai trong bài nghe và Word Match, rồi kiểm tra lưu và tiếp tục. Một ca riêng kiểm tra hồ sơ lỗi quay về Bootstrap. Báo cáo NUnit lưu cục bộ tại `Logs/phase-1-playmode-latest.xml`.

**Windows x64 đã build lại và kiểm tra khởi động lúc 10:00 ngày 15/12/2026.** Bản `Builds/Windows/EnglishAdventureWorld.exe` có đủ bốn scene, với Bootstrap đứng đầu, và mở mặc định trong cửa sổ thay đổi được kích thước. Bản chạy ẩn khởi tạo thành công với Direct3D 12 mặc định và trong lượt kiểm tra Direct3D 11. Bản chơi không chứa assembly kiểm thử. Bằng chứng cục bộ nằm trong `Logs/phase-1-windows.log`, `Logs/phase-1-windows-player-default.log` và `Logs/phase-1-windows.status.json`.

**APK Development đã kiểm tra ngày 14/12/2026.** Sau khi khôi phục Android Build Support, lượt chạy nền giới hạn hai tác vụ Bee đã build thành công `Builds/Android/EnglishAdventureWorld-phase1.apk`. `aapt` xác nhận mã ứng dụng `com.englishadventure.world`, phiên bản `0.1.0`, API tối thiểu 26, API đích 36 và hai kiến trúc `arm64-v8a`, `armeabi-v7a`. `apksigner` xác nhận chữ ký APK v2. Bằng chứng cục bộ nằm trong `Logs/phase-1-android-resumed.log`, `Logs/phase-1-android-apk-badging.txt`, `Logs/phase-1-android-apk-signature.txt` và `Logs/phase-1-android-apk-sha256.txt`.

**Khôi phục tiến độ qua hai tiến trình Windows đã đạt ngày 15/12/2026.** Player kiểm thử lưu hồ sơ và kết quả Word Match trong lượt đầu. Sau khi tiến trình đó thoát, lượt tiếp theo mở thẳng menu chính và tiếp tục từ từ thứ hai. Mỗi lượt đạt 2/2 ca. Hai clip mẫu đều được kiểm tra ở tầng `AudioSource` trong player Windows. Script `tools/test-windows-foundation.ps1` lưu báo cáo `save.xml` và `resume.xml` dưới `Logs/phase-1-windows-acceptance-*`.

**Kiểm tra màn học Windows ngày 15/12/2026.** Player kiểm thử tạo ảnh bài nghe ở 1152 × 648 và 960 × 540 bằng camera Unity. Câu hỏi và các nút đều nằm trong ảnh ở hai kích thước. Tại kích thước nhỏ, phép kiểm tra vùng bấm đi tiếp qua bài nghe và các phần sau. Unity ghi nhận tín hiệu của cả hai clip tại đầu ra `AudioListener`. Hai lượt lưu và mở lại đều đạt 2/2 ca. Ảnh, log và báo cáo nằm trong `Logs/phase-1-windows-acceptance-20261215-094058-274/`.

Phase 1 còn lượt chơi trực tiếp trên bản Windows để xác nhận bàn phím, chuột, kéo khung cửa sổ và âm thanh nghe từ loa. Công cụ điều khiển cửa sổ chưa kết nối được trong lượt kiểm thử này. Khi chạy trực tiếp, dùng `Builds/Windows/EnglishAdventureWorld.exe`.

1. Mở bản Windows. Với hồ sơ mới, xác nhận app hỏi nhóm tuổi và mục tiêu, hiện bài xếp trình độ và lộ trình đề xuất, sau đó mới cho tới menu chính.
2. Bấm **Bắt đầu chơi** bằng chuột. Thử WASD và phím mũi tên, rồi nhả phím để xác nhận nhân vật dừng. Nút **Gặp Mira** chỉ hiện khi đến gần. Thử bấm E từ xa, rồi bấm E hoặc click **Gặp Mira** khi đã tới gần.
3. Trong bài với Mira, kiểm tra loa phát được hai câu mẫu **The library opens at nine** và **Please tell me your name**. Thử trả lời sai rồi làm lại. Thu nhỏ cửa sổ từ kích thước mặc định 1152 × 648 xuống khoảng 960 × 540. Các câu hỏi, lựa chọn, phản hồi và nút quay lại vẫn phải đọc và bấm được. Tiếp tục qua phần nói, đọc, ghép câu và ghi lại một đáp án Word Match.
4. Đóng hẳn và mở lại app. Xác nhận hồ sơ còn nguyên, menu chính xuất hiện và Word Match tiếp tục từ câu kế tiếp.

Khi tích hợp Android và iOS, lặp lại luồng trên điện thoại và kiểm tra điều khiển cảm ứng, vùng an toàn, âm thanh và lưu tiến độ.

## Phase 2 — Vertical slice (2–4 tuần)
- Starter Village nhỏ.
- Player movement và NPC interaction.
- Một lesson hoàn chỉnh.
- Một mini-game Word Match.
- Lưu attempt và progress.
**Gate:** người dùng đi từ NPC tới lesson, chơi, nhận feedback, lưu tiến độ.

**Bắt đầu trên Windows x64 ngày 15/12/2026.** Bản thử Phase 2 dùng Starter Village và một buổi A1 với Mira. Luồng đi từ gặp Mira đến luyện nghe, nói, đọc, xếp câu và ghép ba từ trong Word Match. Phần nói ghi nhận người chơi tự xác nhận đã luyện.

Bài Mira lưu ngay số lần trả lời ở phần nghe, đọc và xếp câu, cùng tiến độ hoàn thành. Bản lưu cũ giữ được các phần đã xong. Lượt luyện lại có kết quả riêng ở cuối buổi và giữ nguyên kết quả lượt đầu đã lưu. Khi trả lời sai, người chơi nhận gợi ý để thử lại. Lời giải xuất hiện sau khi trả lời đúng.

Chỉ dẫn ở Starter Village đọc cùng bản lưu với Mira. Chỉ dẫn chuyển từ **Đi tới chỗ Mira** sang **Gặp Mira để luyện tiếp**; sau khi hoàn thành bốn phần và Word Match, chỉ dẫn hiện **Đã hoàn thành bài với Mira**. Ảnh kiểm thử xác nhận chữ nằm trong bảng ở 960 × 540 và 1152 × 648.

Bản Windows x64 `Builds/Windows/Phase2/EnglishAdventureWorld.exe` đã build và qua kiểm tra khởi động ẩn trên Direct3D 11 và 12. Hai lượt nghiệm thu bằng `tools/test-windows-foundation.ps1` đạt 3/3 ca mỗi lượt, gồm kiểm tra chỉ dẫn khi quay về làng và sau khi mở lại, giữ số lần trả lời, đọc tiến độ cũ và luyện lại mà vẫn giữ kết quả đầu. Báo cáo và ảnh nằm trong `Logs/phase-1-windows-acceptance-20261215-102013-819/`. Lượt chơi trực tiếp trên Windows vẫn còn chờ đối chiếu theo checklist Phase 1.

**Kiểm tra đầu vào Windows ngày 15/12/2026.** Hai lượt chạy ẩn đạt 3/3 ca mỗi lượt. Chuột giả lập đi qua `StandaloneInputModule` từ bài xếp trình độ tới Mira và Word Match. Hành động bàn phím giả lập kiểm tra di chuyển ngang, đi tới Mira, dừng khi nhả phím và chỉ mở bài khi đứng đủ gần. Cấu hình Unity giữ WASD, phím mũi tên và E. Báo cáo nằm trong `Logs/phase-1-windows-acceptance-20261215-104616-743/`. Bàn phím và chuột vật lý, thao tác kéo cửa sổ và âm thanh qua loa vẫn chờ lượt chơi trực tiếp.

**Kiểm tra mở lại sau khi hoàn thành ngày 15/12/2026.** Ba tiến trình Windows riêng lần lượt lưu bài đang dở, tiếp tục đến khi hoàn thành và mở lại sau khi đã hoàn thành. Mỗi tiến trình đạt 3/3 ca. Lần mở cuối xác nhận chỉ dẫn trong làng, Mira hiển thị kết quả đã lưu là 2/3 từ ghép đúng ngay lần đầu, và **Luyện lại** mở từ phần nghe mà vẫn giữ kết quả đó. Báo cáo và ảnh nằm trong `Logs/phase-1-windows-acceptance-20261215-105033-743/`. Bản Windows x64 cập nhật đã build và qua kiểm tra khởi động ẩn trên Direct3D 11.

**Thưởng buổi luyện với Mira.** Lần đầu hoàn thành cả bốn kỹ năng và Word Match, người chơi được 20 XP. Game tính XP từ tiến độ lưu trên thiết bị, gồm cả hồ sơ đã hoàn thành từ bản trước. Chơi lại vẫn giữ 20 XP. Mức thưởng này dùng cho buổi luyện mẫu. Phần thưởng do máy chủ quản lý nằm ở Phase 4.

Kiểm thử Windows chạy ẩn ngày 15/12/2026 đạt 9/9 ca qua ba tiến trình. Bộ kiểm thử xác nhận màn tổng kết hiện +20 XP khi hoàn thành lần đầu, khi mở lại Mira hiện 20 XP, và lượt luyện lại có kết quả riêng mà điểm thưởng vẫn là 20 XP. Báo cáo và ảnh ở 1152 × 648, 960 × 540 nằm trong `Logs/phase-1-windows-acceptance-20261215-135737-493/`.

**Bộ từ vựng A1 và nạp bài ngoại tuyến.** Mục **Từ vựng** ở chỗ Mira có 10 mục về sinh hoạt hằng ngày, mỗi mục có nghĩa và ví dụ song ngữ. Nguồn `IMiraLessonRepository` đọc nội dung bốn phần luyện và Word Match từ `MiraDailyLife.json` đi kèm bản Windows. Các thẻ Word Match giữ nguyên thứ tự tương thích với bản lưu v1. Gemini đã rà 10 mục từ và duyệt cả 5 câu trắc nghiệm trong hai lượt giải độc lập với đáp án gốc. Báo cáo rà nội dung lưu cục bộ trong `.learning-review/mira-daily-life-2026-12-15T07-12-02-017Z/review.json`.

Kiểm thử Windows chạy ẩn ngày 15/12/2026 đạt 9/9 ca qua ba tiến trình. Bài kiểm thử duyệt đủ năm trang, quay lại lời chào của Mira, đọc bản lưu Word Match v1, tiếp tục sau khi đóng game và kiểm tra kết quả cùng 20 XP sau khi luyện lại. Ảnh và báo cáo ở 1152 × 648 và 960 × 540 nằm trong `Logs/phase-1-windows-acceptance-20261215-141505-296/`.

Lượt chơi bằng bàn phím, chuột, đổi kích thước cửa sổ và nghe qua loa thực hiện theo checklist Windows ở trên.

**Starter Village 2D.** Bản đồ vẽ theo góc nhìn từ trên xuống gồm lối vào, quảng trường, thư viện và Knowledge Crystal. Vùng di chuyển bám mép đường lát đá. Mira trong làng và trong lời chào dùng cùng ảnh `Mira2D.png`. Ba ảnh được tạo bằng ImageGen theo hướng minh họa sách truyện, với bản đồ làm nền, Mira toàn thân dựa trên chân dung cũ và người chơi có hai góc nhìn. Bài học cùng dữ liệu lưu tiếp tục dùng qua bản cập nhật này.

Kiểm thử Windows chạy ẩn đạt 9/9 ca. Bài kiểm thử xác nhận nhân vật dừng ở mép lát đá, nút gặp Mira xuất hiện khi tới gần và hội thoại dùng cùng ảnh Mira với làng. Ảnh 1152 × 648, ảnh 960 × 540 và báo cáo nằm trong `Logs/phase-1-windows-acceptance-20261215-144017-068/`.

## Phase 3 — Learning MVP (3–5 tuần)
- 3 unit A1.
- Vocabulary, grammar, listening playback.
- Sentence Builder.
- Review mistakes.
**Gate:** nội dung và scoring được kiểm thử.

**Bản thử thư viện Windows.** Một bài mẫu theo từng cấp A1, A2, B1, B2, C1 và C2. Mỗi bài có nghe với audio, nói theo tình huống, đọc hiểu và viết bằng ô nhập. Nghe và đọc có đáp án cùng phản hồi. Nói và viết dùng mẫu để tự đối chiếu, đánh dấu đã luyện và lưu trạng thái cục bộ. Bản đồ đặt Mira ở quảng trường, thư viện phía trái và sổ từ vựng phía phải. Gemini đối chiếu 12 câu nghe và đọc với đáp án gốc qua hai lượt thay thứ tự lựa chọn. Báo cáo ở `.learning-review/library-cefr-2026-12-15T07-52-07-697Z/review.json`. Phạm vi nhiều bài mỗi cấp và đánh giá đầu vào trên sáu cấp vẫn là việc tiếp theo.

Windows chạy ẩn đạt 12/12 ca qua ba tiến trình. Bài kiểm thử mở các điểm học từ bản đồ, chạy đủ bốn phần của sáu cấp, kiểm tra tín hiệu của sáu đoạn nghe, mở lại bản nháp và đối chiếu tiến độ tách riêng. Ảnh ở 960 × 540 và báo cáo: `Logs/phase-1-windows-acceptance-20261215-145628-295/`.

**Vườn học và bài theo hồ sơ.** Khu phía nam nối với quảng trường, có lối quay về và hai điểm mở thẳng bài nói, viết. Nhân vật dùng bốn khung bước cho mỗi góc trước và sau, đổi theo quãng đường đi và chuyển về tư thế đứng khi dừng. Hình vườn và bảng khung bước được tạo bằng ImageGen từ bản đồ và nhân vật 2D hiện có. Màn đầu vào cho chọn cấp đang học hoặc thử lần lượt từ A1 đến C2. Mục **Bài của bạn** dùng cấp đã lưu và áp dụng tuổi, nhu cầu vào đề nói và viết. Gemini đối chiếu mười câu bổ sung qua hai lượt đảo phương án, lưu báo cáo tại `.learning-review/placement-extension-2026-12-15T08-21-40-402Z/review.json`.

Windows chạy ẩn đạt 18/18 ca qua ba tiến trình. Bộ kiểm thử xác nhận chuyển khu hai chiều, các khung bước và tư thế đứng, hai điểm luyện ở vườn, đổi bài theo hồ sơ và nối tiếp bản lưu cũ. Báo cáo và ảnh nằm trong `Logs/phase-1-windows-acceptance-20261215-152700-867/`. Bản giải nén từ ZIP đã khởi động.

## Phase 4 — Game progression (2–3 tuần)
- Quest, XP, level, coins, cosmetics cơ bản.
- Reward server-authoritative.
**Gate:** không thể farm reward bằng replay request.

**Tuyến phiêu lưu thử nghiệm trên Windows.** Từ Vườn học đi qua Rừng, Hầm ngục và Chiến trường. Ở Rừng, người chơi đọc biển A1–C2, tự đi tới vòm đá hoặc cầu gỗ, rồi gặp Quái Rêu. Hầm ngục có ba hành lang, hai khóa dựa trên bài nghe cùng cấp và cổng bắc nối sang Chiến trường. Chiến trường dùng hai câu đọc để phá khiên. Game lưu tiến độ riêng theo khu và cấp.

Bản thử ngày 15/12 đạt 21/21 ca Windows qua ba tiến trình. Bản Rừng ngã rẽ ngày 16/12 đạt 24/24 ca, gồm chọn sai lối, quay lại sau khi đã lưu dấu đường và đi tiếp đến Chiến trường. Báo cáo và ảnh trong game nằm trong `Logs/phase-1-windows-acceptance-20261216-101202-680/`.

Bản Hầm ngục nghe ngày 16/12 đạt 27/27 ca Windows qua ba tiến trình. Bộ kiểm thử phát hai đoạn nghe ở cả sáu cấp, đối chiếu cửa mở sau khi tải lại và kiểm tra cả thứ tự biểu tượng sai lẫn đúng. Báo cáo trong `Logs/phase-1-windows-acceptance-20261216-103414-866/`. Kết quả Gemini nghe độc lập từng clip nằm trong `Logs/dungeon-voice-isolated-review.json`.

## Phase 5 — Beta (2–4 tuần)
- Test trên thiết bị thật.
- UX, accessibility, performance, crash fixes.
- Thử nghiệm với nhóm người học nhỏ.
**Gate:** đạt tiêu chí MVP và có phản hồi học tập.

## Phase 6 — Expansion
- A2/B1.
- Speech assessment chuyên dụng.
- AI tutor/NPC.
- CMS hoàn chỉnh.
- Analytics và personalization.

## Ưu tiên
P0: learning loop, nội dung chính xác, lưu tiến độ.
P1: gameplay polish, quest, reward.
P2: AI, multiplayer, open world, cosmetics nâng cao.
