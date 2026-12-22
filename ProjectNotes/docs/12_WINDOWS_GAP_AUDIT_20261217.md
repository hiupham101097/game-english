# Rà soát bản Windows ngày 17/12/2026

Đối tượng là bản tổng trong `Builds/Windows/BanTong` và mã nguồn cùng đợt đóng gói. Đây là phần cập nhật cho [Master Audit](10_MASTER_AUDIT.md). Giai đoạn 6 đang mở. Mục tiêu ưu tiên là làm cho kết quả học phản ánh đúng điều người chơi đã tự làm.

## Cần xử lý trước khi dùng kết quả để xếp trình độ

| Phát hiện | Bằng chứng | Tiêu chí kiểm tra lại |
| --- | --- | --- |
| Người mới có thể chọn thẳng C2 rồi vào menu. Bài đánh giá bốn kỹ năng là lựa chọn. | PlacementOnboarding.cs dòng 46–64 và 171–184. | Lần đầu chọn cấp chỉ xác định điểm bắt đầu đánh giá. Nếu thiếu micro hoặc không chấm được, giữ trạng thái chưa đánh giá và cho phép bổ sung. |
| Chỉ một nhiệm vụ mỗi kỹ năng ở mỗi cấp. Cần đạt cả bốn để mở cấp tiếp. Khi đang thử cấp cao hơn A1, một mục chưa đánh giá cũng dẫn tới gợi ý cấp trước. Mỗi nhóm tuổi chỉ luân phiên hai mã đề mỗi cấp. | PlacementLevelChecks.cs dòng 33, 82. PlacementOnboarding.cs dòng 149–159. | Phân biệt thiếu dữ liệu với làm sai. Kiểm tra trường hợp đúng cả ba kỹ năng nhưng micro lỗi. Tách kết quả tạm thời khỏi kết luận trình độ. |
| Chấm từng ý có thể nhầm thời điểm. Bài kể “We played cards last Monday” được ghi đạt ý nêu ngày có thể gặp. Toàn bài là chưa đủ căn cứ. | Logs/placement-rubric-v8-guard.json, v8-writing-invite-past. RequiredIdeas.cs dòng 196–207 kiểm tra tên ngày và một số phủ định. Báo cáo v8 có 8/12 ý khớp và 3/6 bài khớp đủ ý. Đây là bộ nhỏ đã có, chưa đo lại bằng đề mới trong lần rà này. | Kiểm tra ngày quá khứ, lời mời tương lai, từ chối và đề xuất ngày khác. Đo cả theo ý lẫn toàn bài trên đề độc lập. |
| Người chơi có thể chỉ xem mẫu Nói rồi bấm đã luyện. Trong buổi bốn kỹ năng, chỉ cần nội dung khác rỗng để ghi nhận đã làm Nói hoặc Viết. | LibraryLearning.cs dòng 321–379 và LibraryCourse.cs dòng 182–206. | Tách đã xem mẫu, có bài làm, đã được chấm và đạt yêu cầu. Không dùng tự đối chiếu để xác nhận thành thạo. |

## Khoảng trống khi học và chơi

| Hạng mục | Hiện trạng và bước kiểm tra tiếp |
| --- | --- |
| Viết và dịch | LibraryDrills.cs dùng đối chiếu chuỗi đã chuẩn hóa. Cả 18 bộ Ôn nhanh chỉ có một mẫu cho Viết lại câu và hai đáp án cho Tự dịch. Cách đúng khác mẫu có thể vào danh sách xem lại. Cần thử thêm diễn đạt tương đương và câu sai nghĩa nhưng giống từ. |
| Ôn theo lỗi | SkillReview.cs lưu ngày, chuỗi đúng, trạng thái hỗ trợ và vòng đổi đề theo tuổi, cấp, kỹ năng. Chưa lưu chi tiết lỗi để phân biệt sai giờ, suy luận hay ngữ pháp. Nghe và Đọc có lịch A1–C2, Điền từ có A1–A2. Nói và Viết chưa có lịch tự động theo lỗi. |
| Tiến độ và bản nháp | LibraryLearning.cs dòng 425–465. Bài thường dùng khóa theo cấp và bài. AdventureTrials.cs dòng 62 dùng khu và cấp. Hai người dùng chung tài khoản Windows có thể thấy bản nháp hoặc tiến độ của nhau. Nếu hỗ trợ nhiều người học, cần định danh riêng và kiểm tra chuyển hồ sơ. |
| Đấu luyện | AdventureScene.cs, BattleDuel.cs, AdventureTrials.cs. Chiến trường có hai lớp khiên và vòng ba bộ Nghe–Đọc. Rừng dùng dấu đường và câu hỏi, Hầm ngục dùng khóa nghe. Thoát rồi vào lại tạo trận mới với đủ máu và quyền đỡ, trong khi khiên đã phá ở trận chính vẫn được lưu. Cần quyết định điểm lưu khi rút lui. |
| Minh họa | FoundationUi.Course.cs dùng chín tranh theo nhóm tuổi và cặp cấp. Chưa gắn tranh theo từng câu. Ví dụ Ôn nhanh B1 người lớn hỏi về máy in hỏng nhưng tranh nhóm B là nhận hàng. Cần gắn tranh theo tình huống và kiểm tra không vô tình tiết lộ đáp án. |
| Phát âm và tiến bộ | LocalSpeechReview.cs dòng 98 so sánh lời nhận dạng với văn bản mẫu. Chưa có bằng chứng chấm âm vị, trọng âm và ngữ điệu, kiểm tra micro thực hoặc dữ liệu theo dõi ghi nhớ sau nhiều ngày. |

## Kiểm tra có bằng chứng

- `Logs/phase-1-windows-acceptance-20261217-144433-268` có 11 ca đạt trong mỗi lượt save, resume, completed. Cùng một bộ ca lặp lại. Ca nâng cao giọng nói được bỏ qua ở cả ba lượt.
- `Logs/audit-speech-20261217-145345/save.xml` có 12/12 ca đạt khi chạy lại trình kiểm thử ẩn cùng đợt với mô hình từ gói Windows. Bốn tình huống WAV gồm đọc khớp, sai giờ, trả lời đúng chủ đề và sai ngữ pháp. Không dùng bản ghi cá nhân.
- `node tools/learning-review/check-age-review.mjs` kiểm tra cấu trúc 36 câu, 108 chú thích và tín hiệu 18 đoạn nghe. `node --test tools/learning-review/review.test.mjs tools/playtest/review.test.mjs` đạt 18/18 ca công cụ.
- Chưa thử trực tiếp bằng người chơi, chưa kiểm tra trọn bộ nội dung về mức CEFR, chưa nghiệm thu Android hoặc iOS. Không suy ra hiệu quả học từ số ca kiểm thử kỹ thuật.


## Theo dõi sửa lỗi trên Windows ngày 17/12

1. Hồ sơ mới chọn cấp thử rồi vào bài đánh giá. Nếu chưa chứng minh được cấp cao, người chơi phải thử cấp thấp hơn hoặc quay lại bổ sung. A1 thiếu kết quả vẫn có thể bắt đầu với lộ trình tạm. Hồ sơ đã lưu được giữ nguyên. Ca điều hướng dùng kết quả Nói và Viết mô phỏng để kiểm tra từng nhánh.
2. Khi chấm lời mời, game kiểm tra ngày đã qua, ngày bận và ngày thay thế. Đoạn dẫn chứng được lấy từ bài của người học. Nếu AI trích sai, game chỉ khôi phục ngày hẹn khi có đề xuất rõ ràng. Câu có nhiều ngày vẫn có thể cần xem lại.
3. Trong Thư viện, xem mẫu và tự đối chiếu không cấp dấu đạt. Hai cờ Nói, Viết cũ chỉ còn là lịch sử vì không thể truy ra cách đã nhận cờ. Nghe, Đọc và bản nháp được giữ. Buổi bốn kỹ năng tách câu trả lời tự đối chiếu khỏi câu được chấm đúng.

### Kiểm tra tiêu chí lời mời

| Bộ | Kết quả sau kiểm tra trích dẫn | Phạm vi |
| --- | --- | --- |
| v8 | 10/12 ý, 4/6 bài | Chạy lại dữ liệu cũ, hai ý chưa rõ liên quan tới thời điểm ăn trưa và đồ vật trong phòng. |
| v9 và v10 | Mỗi bộ 12/12 ý, 6/6 bài | Dùng để sửa quy tắc rồi kiểm tra hồi quy. |
| v11 | 12/12 ý, 6/6 bài | Đề mới sau khi sửa. Qwen tự chấm khớp 8/12 ý và cho đạt nhầm 2 bài. Bộ kiểm tra C# chặn cả hai. |

Dữ liệu ở `tools/learning-review/placement-rubric-holdout-v*.json`. Kết quả cục bộ ở `Logs/meeting-v*-verified.json`. V9 đến v11 chỉ kiểm tra một nhiệm vụ Viết A1 người lớn. Điểm trên không đại diện cho các cấp khác. Một bộ riêng 12 tình huống ngày hẹn khớp 11 trường hợp. Với “I can play on Monday, not Tuesday.” khi AI trích Tuesday, game để chưa đủ căn cứ vì câu còn có ngày khác.

Còn mở việc tăng số mã đề, kiểm tra cách diễn đạt tương đương, theo dõi lỗi riêng, tách hồ sơ, chọn tranh theo đề, lưu trạng thái trận và đánh giá phát âm chi tiết.

### Bản tổng sau sửa

- `Logs/phase-1-windows-acceptance-20261217-152318-017` đạt save 12/12 với âm thanh ngoại tuyến, resume 11/11 và completed 11/11. Các lượt dùng lại cùng bộ kiểm thử.
- `Logs/windows-total-20261217-152755-559` có nhật ký tạo bản và khởi động ẩn. Editor báo LicensingClient không xác thực được và bỏ qua cảnh báo. Kiểm tra 222 tệp đạt. SHA256 của ZIP là `876CD8CD533695389906622E74C0AA5F60212F697339A48A67F76CADB03CA07F`.

## Mở rộng đề đầu vào

- Tăng từ 36 lên 54 đề, mỗi nhóm tuổi có ba đề mỗi cấp A1–C2. Vòng đổi đề lưu riêng theo tuổi và cấp. Khi nâng cấp, lần đầu ở mỗi cấp dùng lượt kế tiếp từ dữ liệu cũ. Sau ba đề, vòng lặp lại. Các bài trong cùng lượt đánh giá giữ nguyên khi quay lại giữa các kỹ năng.
- `node tools/learning-review/check-placement-forms.mjs` kiểm tra 108 bộ tiêu chí, nội dung và tín hiệu 18 tệp âm thanh mới. Giọng tổng hợp David và Zira. Kết quả nghe lại bằng Whisper trong `Logs/third-forms-listening/diffs.json`. Hai chỗ cần lưu ý khi nghe thủ công là queues/cues và residents/residence, không phải thông tin quyết định đáp án.
- `Logs/phase-1-windows-acceptance-20261217-153851-956` đạt 12/12, 11/11, 11/11. Trong Unity, kiểm tra khả năng tải cả 54 đề, lựa chọn, chỉ số đáp án, bản nghe và liên kết tiêu chí. Đã chạy luồng A2 đổi từ đề thứ nhất sang thứ hai rồi thứ ba sau khi xen kẽ A1. Nói và Viết trong kiểm thử điều hướng dùng kết quả mô phỏng. Chưa đo độ chính xác AI cho toàn bộ đề mới hoặc hiệu chuẩn CEFR với người học.

## Viết, dịch và lịch ôn

- Ở 18 tổ hợp tuổi và cấp, mỗi tổ hợp có một bài Dịch Anh–Việt, Viết lại câu và Dịch Việt–Anh. `node tools/learning-review/check-open-answers.mjs` kiểm tra 214 đáp án và 54 cặp lỗi trong 54 bài. Quy tắc so sánh chấp nhận thêm một số dạng rút gọn. Hệ thống đối chiếu với đáp án biên soạn sẵn, chưa đánh giá được mọi cách diễn đạt.
- Lịch `EnglishAdventure.OpenReview.v1.{age}.{level}.{mode}` lưu hạn và chuỗi đúng cho mỗi dạng. Sai khớp lỗi mẫu sẽ tạo lịch, câu chưa xác định không tạo lịch lỗi. Bài ôn có gợi ý được hẹn lại sau một ngày. Khi làm đúng độc lập, lịch chuyển sang ba rồi bảy ngày. Trong các bài mở, trang lịch hiển thị mục có hạn gần nhất. Chưa tách nhiều hồ sơ người học cùng nhóm tuổi.
- `Logs/phase-1-windows-acceptance-20261217-160920-161` đạt 12/12 khi lưu và 11/11 ở từng lượt mở lại và hoàn thành. Ca Thư viện kiểm tra 54 bài, điều hướng A1, lịch ôn bằng cách đặt ngày đến hạn, gồm cả trường hợp bật rồi tắt gợi ý. Chưa đo khả năng ghi nhớ qua nhiều ngày thật.

## Minh họa Ôn nhanh

- Ba bộ tranh mới gồm 27 cảnh. Trường illustration theo từng câu chọn một cảnh mới hoặc một cảnh dùng chung phù hợp với tuổi. Tranh mở đầu buổi bốn kỹ năng vẫn dùng bộ cũ.
- `node tools/learning-review/check-practice-art.mjs` kiểm tra 90 liên kết ở Ôn nhanh và 18 liên kết khi ôn lại Dịch Việt–Anh. Kiểm tra này xác nhận nhóm tuổi, mã tranh và kích thước tài nguyên. Chưa xem thủ công cả 108 màn hình.
- `Logs/phase-1-windows-acceptance-20261217-163535-665` đạt 12/12 khi lưu, 11/11 khi mở lại và 11/11 khi hoàn thành. Đã kiểm tra ảnh chụp 960×540 của B1 máy in, A1 cây cầu và A1 hoa cạnh cổng. Tranh cách chữ 22 pixel. Ngưỡng kiểm thử là 20 đơn vị trên khung chuẩn.

## Chiến trường ngày 21/12/2026

- Trận chính lưu máu và trạng thái đỡ theo cấp. Đấu luyện lưu thêm lượt Nghe hoặc Đọc và bộ đề theo nhóm tuổi, cấp. Mỗi lượt trả lời và thao tác giơ khiên đều ghi dữ liệu. Khi thắng, game xóa bản lưu trận. Khi hết máu, người chơi phải chọn đấu lại.
- `Logs/phase-1-windows-acceptance-20261221-085117-417` có 11/11 ca đạt mỗi lượt save, resume và completed. Kiểm tra rút lui khi đang đỡ, đã dùng đỡ, mất máu, hết máu, đã phá một lớp khiên và chuyển từ Nghe sang Đọc. Kiểm tra loại bản lưu có 99 máu. Ảnh duel-resume.png cho thấy lượt Đọc với hai máu và một lớp khiên còn lại.
- Kiểm tra trận bằng cách đóng và mở lại cuộc đấu trong game. Chưa kiểm tra đóng hẳn ứng dụng giữa trận. Ca giọng nói ngoại tuyến không chạy trong đợt này. Chưa tách theo hồ sơ từng người chơi.

## Nhiệm vụ quái canh giữ ngày 21/12/2026

- Ba khu có nhiệm vụ sau khi vượt ải. Mỗi nhiệm vụ có hai lượt đáp và một huy hiệu. Tiến độ 0, 1 hoặc 2 lưu theo cấp và khu. Đạt 2 đồng nghĩa sở hữu huy hiệu. Mở lại chỉ xem bộ sưu tập và lời giải.
- Mỗi huy hiệu cấp một lượt hồi một máu mỗi trận. Lượt đã dùng lưu cùng trận. Bản lưu trận cũ thiếu trường heals được hiểu là chưa dùng lượt nào.
- `node tools/learning-review/check-guardian-quests.mjs` kiểm tra cấu trúc 18 nhiệm vụ và 36 lượt thoại. `Logs/phase-1-windows-acceptance-20261221-091629-727` có 11/11 ca đạt ở từng lượt save, resume, completed. Đã thử A1 từ Rừng qua Hầm ngục tới Chiến trường, chọn sai, tiếp tục từ lượt hai, xem lại hội thoại, nhận đủ ba huy hiệu và dùng hồi máu rồi rút lui. Ảnh guardian-forest.png, guardian-reward.png và duel-resume.png ở 960×540. Chưa đi qua từng hội thoại A2–C2 bằng giao diện. Huy hiệu chưa tách theo từng người chơi.

## Hồ sơ người chơi trên Windows ngày 21/12/2026

- Người chơi 1 dùng khóa cũ. Người chơi 2 và 3 dùng vùng lưu riêng. Mọi thao tác PlayerPrefs trong mã game đi qua LearnerPrefs. Nội dung do Studio bổ sung vẫn được dùng chung. Chuyển hồ sơ không yêu cầu mật khẩu và không đồng bộ qua mạng.
- `Logs/phase-1-windows-acceptance-20261221-093002-022` đạt 11/11 bài đã chạy ở mỗi lượt save, resume, completed. Cả ba lượt bỏ qua VoiceEnginesCheckRecordedEnglishOnWindows. Trong lượt save, kiểm tra chọn hồ sơ thứ hai chưa đánh giá, mở đề trẻ em A1, kiểm tra bộ đếm đề, tải lại Bootstrap rồi đổi lại hồ sơ đầu. Lượt resume dùng hồ sơ đầu. Ảnh local-profiles.png, assessment-age.png và main-menu.png ở 960×540.
- Kiểm tra riêng với PlayerPrefs mô phỏng trong bộ nhớ cho 3 hồ sơ và 18 nhiệm vụ xác nhận các trạng thái chưa làm, đã trả lời một lượt và đã nhận huy hiệu tách biệt. Chưa chơi hết 18 nhiệm vụ ở cả ba hồ sơ trên giao diện.

## Nghiệm thu nhiệm vụ và luyện nói ngày 21/12/2026

- [Báo cáo 54 trường hợp](../../Logs/phase-1-windows-acceptance-20261221-095936-878/Nghiem-thu-54.md). Ba lần mở trình kiểm thử Windows chạy ẩn đạt 13/13, 12/12, 12/12 ca theo lịch. Mỗi hồ sơ thử 18 nhiệm vụ từ A1 đến C2, gồm ba khu. Nhóm tuổi lần lượt là trẻ em, thiếu niên và người lớn. Bài thử đặt sẵn trạng thái đã vượt ải, rồi thao tác qua giao diện. Không đi hết bản đồ 54 lần.
- Mỗi lượt thoại đều thử sai và đúng. Đảm bảo lượt sai không tăng tiến độ, lượt đúng được lưu, cả ba hồ sơ giữ trạng thái riêng và xem lại không tăng số huy hiệu. Kiểm tra lại bằng `tools/check-guardian-runs.ps1`. Ba bản sao báo cáo bị xóa dòng, trùng dòng hoặc sai tiến độ đều bị từ chối.
- Cả 54 trường hợp đã mở đề nói, một trong hai câu đọc mẫu và phần tự trả lời. Khi có lỗi, màn hình ưu tiên câu từng sai chưa đọc khớp. Không tự cộng huy hiệu hoặc nâng cấp CEFR khi vào màn hình này.
- Lần đầu AI nhận dạng đúng câu đề nghị mang khiên nhưng báo thiếu chủ ngữ. Đã thêm ví dụ cho từng đề, đối chiếu toàn câu sau khi chuẩn hóa dạng rút gọn và xử lý đảo nghĩa do thêm “not”. Cách diễn đạt khác dùng mô hình cục bộ. Bộ thử sáu WAV tổng hợp đã đạt, gồm câu mang khiên và câu bóng rổ lạc đề. Với câu lạc đề, mô hình trả về chưa đủ căn cứ, không ghi đạt. Game hiển thị yêu cầu về khiên và lều xanh. Đây là gợi ý soạn sẵn theo đề, chưa chứng minh mô hình luôn xác định đúng nguyên nhân.
- Phạm vi Phase 6 còn mở theo [roadmap](07_ROADMAP.md). Chưa xác nhận âm vị, trọng âm và ngữ điệu bằng giọng thực. Chưa đánh giá độ tin cậy của AI cho mọi cách trả lời mở ở sáu cấp. Studio đã thử tạo nháp, chỉnh sửa và xuất bản nội dung bổ sung qua `node content-studio/verify.mjs`. Các nhiệm vụ quái vẫn được biên soạn trong GuardianQuests.json. Theo dõi lỗi theo hồ sơ đã hỗ trợ cá nhân hóa, chưa có số liệu ghi nhớ dài hạn D1/D7/D30.

## Kiểm tra tự luyện và quản trị nhiệm vụ ngày 21/12/2026

- [Báo cáo kiểm thử](../../Logs/phase-1-windows-acceptance-20261221-105110-991/Kiem-thu-Phase-6.md) của ba lần mở Windows QA. Lượt lưu đạt 13/13, hai lượt còn lại đạt 12/12 theo lịch. Đã đối chiếu 13 ca nhận dạng từ âm thanh tổng hợp và ba bài viết có kỳ vọng lập trước. Bài lời mời còn thử ngày đã qua, thiếu giờ, lời mời dạng “How about” và câu chứa cả ngày cũ lẫn ngày hẹn mới.
- Nhật ký ba lượt xác nhận lần lượt người chơi 1, 2, 3 hoàn thành tuyến A1 từ vườn qua cả ba khu rồi về vườn. Bài thử từng nhiệm vụ kiểm tra 54 trường hợp ở trạng thái đã vượt ải. Chưa chạy trọn đường đi và mọi trận ở A2–C2 trên từng hồ sơ.
- Bảng Tiến bộ trong Thư viện lưu theo người chơi, tuổi, cấp và kỹ năng, gồm số lần tự làm, số lần đạt và số lượt hỗ trợ. Mốc 1, 7, 30 ngày đã được kiểm thử bằng ngày giả định. Chưa có dữ liệu ghi nhớ dài hạn của người học thật.
- Content Studio có bản nháp và xuất bản riêng cho 18 nhiệm vụ. Kiểm tra web ở `Logs/content-studio-verification/run-H8yc07`. Bản QA đã đọc tên quái, huy hiệu, câu hỏi từ tệp xuất bản, sau đó dùng nội dung gốc khi thử tệp không đủ nhiệm vụ. Sửa tên huy hiệu không thay đổi cơ chế hồi máu.
- Hai ZIP lịch sử của các đợt 20261221-093602-581 và 20261221-100623-427 được chuyển sang thư mục cùng tên trong `D:/EnglishAdventureBuildArchive` sau khi đối chiếu SHA-256. Bản đang chơi không bị di chuyển trong bước lưu trữ.

## Rà soát Phase 6 ngày 21/12/2026 sau khi triển khai tài khoản

- Trạng thái còn mở. Roadmap hiện kết thúc ở Phase 6. Chưa có tiêu chí hoặc phạm vi chính thức cho Phase 7.
- Windows đạt 12/12 ở mỗi lượt lưu, mở lại và hoàn thành. Báo cáo trong `Logs/phase-1-windows-acceptance-20261221-143940-323`. Cả ba lượt dùng nút đăng ký và đăng nhập của game với Worker cục bộ và D1 tách biệt, thử mật khẩu ngắn, xóa bộ nhớ đệm rồi đọc lại mốc đã lưu. Đã đối chiếu 54 trường hợp nhiệm vụ. Không suy ra việc khôi phục trên một máy vật lý khác từ bài thử này.
- Bộ âm thanh và viết trong `Logs/phase-1-windows-acceptance-20261221-142650-297/save.log` đạt 13 mẫu âm thanh tổng hợp và 3 bài viết. Báo cáo tổng của lượt đó không đạt do kiểm thử tìm nhầm tiêu đề thay vì nút đăng nhập. Đã sửa truy vấn nút, chạy lại ba lượt nêu trên, không chạy lại mô hình giọng nói trong ba lượt đó. Bản Windows ở `Logs/windows-total-20261221-143514-790` dùng cùng mã game. Đã kiểm tra 222 tệp. Unity có cảnh báo LicensingClient nhưng build và khởi động thành công.
- Web đạt 5/5 nhóm kiểm thử. Ảnh ở `Logs/progress-375.png` và `Logs/progress-1280.png`. Lịch sử cũ giữ nguyên, các mốc chưa có dữ liệu không tính thành sai. Các mốc ngày 1/7/30 xác nhận bằng ngày giả lập, chưa có quan sát 30 ngày trên người học thật.
- 13 kiểm thử công cụ soạn bài đạt. Năm lệnh check trong tools/learning-review đã kiểm tra học liệu theo tuổi, nhiệm vụ, câu trả lời mở, đề đầu vào và hình minh họa. Phạm vi này chưa xác nhận chất lượng chấm mọi câu tự do. Cần đánh giá thêm bằng bài độc lập cho sáu cấp và bản ghi giọng người thật có đối chiếu âm vị, trọng âm và ngữ điệu. Studio quản lý câu đọc, lộ trình và nhiệm vụ, chưa biên tập được toàn bộ ngân hàng nghe, nói, viết và rubric.
- Ba ZIP lịch sử 20261221-141557-198, 20261217-164107-222 và 20261217-161325-886 được chuyển sang D:/EnglishAdventureBuildArchive theo thư mục cùng tên sau khi kiểm tra SHA-256.

## Ngày 21/12/2026 · Bài luyện bổ sung và phản hồi khi làm sai

- Studio trên Cloudflare đã hỗ trợ bài nghe có tệp tiếng, nói và viết có đáp án mẫu và 2–5 ý bắt buộc. Game nhận bài đã xuất bản phù hợp hồ sơ ở Thư viện → Luyện thêm. Ngân hàng đánh giá đầu vào vẫn độc lập. Kiểm thử web đạt 6/6, kể cả trình duyệt. Dữ liệu thử nghiệm dùng Worker cục bộ.
- Phản hồi trắc nghiệm phân biệt lựa chọn sai và đáp án bằng chữ và màu. Với lỗi viết nhận diện được, người học thấy phần sai màu đỏ, cách sửa màu xanh và lời giải. Ý chưa đủ bằng chứng không bị đánh dấu sai.
- Xem [đối chiếu rubric](13_PHASE6_RUBRIC_CHECK.md) cho 48 bài. Còn 26/138 ý chưa đủ căn cứ. Bản chép lời chưa xác nhận được phát âm, trọng âm hay ngữ điệu thật. Chưa có số liệu theo dõi đủ 30 ngày.
- Hai ZIP lịch sử 20261221-144841-395 và 20261217-154639-319 được lưu ở D:/EnglishAdventureBuildArchive sau khi đối chiếu SHA-256.
- Windows đạt 12/12 ở từng lượt lưu, mở lại và hoàn thành trong Logs/phase-1-windows-acceptance-20261221-154004-938. Đã kiểm tra 54 trường hợp nhiệm vụ và 222 tệp bản phát hành từ Logs/windows-total-20261221-153702-066. Unity báo cảnh báo xác thực LicensingClient, bản chơi đã vào màn tài khoản.

## Ngày 21/12/2026 · Kiểm tra lại 26 ý

- Xem [báo cáo 108 bài](13_PHASE6_RUBRIC_CHECK.md). Đã phân loại lại 22 ý thiếu và 4 ý đạt. Bộ v20 dùng đề thay đổi sau khi khóa mã và khớp 36/36 ý. Phần kiểm tra bổ sung các bộ cũ còn 25 ý chưa khớp.
- Windows chạy ẩn từ Logs/phase-1-windows-acceptance-20261221-161743-067 đạt 36/36 và 54 trường hợp nhiệm vụ. Kiểm tra 96 bài với 266 tiêu chí trong Unity, v20 chạy riêng bằng bộ kiểm tra C#. Bản phát hành Logs/windows-total-20261221-161133-031 đã vào màn đăng nhập khi thử lại với thời gian chờ dài hơn. Có cảnh báo LicensingClient. Đối chiếu 222 tệp. SHA-256 của ZIP là E63FEF17F54A2943CB135897AC638BCF51CC41283B131623764B1289055F3CF3.
- Lưu ba ZIP lịch sử 20261217-094028-130, 20261217-144826-414 và 20261217-152755-559 sang D:/EnglishAdventureBuildArchive sau khi kiểm tra SHA-256.

## Ngày 21/12/2026 · Xử lý 25 ý còn lệch

- [Đối chiếu từng câu và hai bộ đề mới](14_PHASE6_EVIDENCE.md). Đã xử lý 25 ý trong 18 bài, chạy lại v2 và kiểm tra thêm v21–v22. Tổng cộng khớp 537/537 nhãn trong 198 bài sau kiểm tra bằng chứng. Các đề dùng chung tiêu chí và có cả bài đã dùng để sửa mã.
- Logs/phase-1-windows-acceptance-20261221-163813-516 đạt 36/36 kiểm thử và 54 trường hợp nhiệm vụ. Bản kiểm thử dùng 186 bài tới v21, biên dịch trước lần sửa trích dẫn hành động A2 của v22. Sau sửa đã kiểm tra lại toàn bộ bằng C# và chạy 4 ca A2 trực tiếp trên DLL phát hành. Bản Windows chạy ẩn tới màn tài khoản. Unity báo cảnh báo xác thực LicensingClient.
- Logs/windows-total-20261221-164331-216 đã kiểm tra 222 tệp. SHA-256 của ZIP là 3A0AE68A859EF7BB24BC1FD0D0436226A123B7DDEBA0D697FBB90B430CA463E8. Hai ZIP lịch sử 20261221-154452-559 và 20261221-162543-938 đã lưu tại D:/EnglishAdventureBuildArchive và đối chiếu SHA-256.
