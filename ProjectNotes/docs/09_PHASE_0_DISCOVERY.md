# Phase 0 — Hồ sơ nghiệm thu Discovery

**Trạng thái: Đã duyệt thiết kế, chờ rà chuyên môn tiếng Anh.** Chủ dự án đồng ý trong cuộc trao đổi ngày 14/12/2026 về luồng vào game, phạm vi bài A1 đầu tiên và định hướng hình ảnh. Phần mềm hiện có dùng làm bản thử để kiểm tra giả thuyết.

[Bản bấm thử](../phase-0-preview.html) đi qua thiết lập, đánh giá, menu chính và điểm bắt đầu chơi. Bản này dùng dữ liệu tạm trong trang và không ghi hồ sơ Unity.

## 1. Người chơi và phạm vi

| Nhóm | Việc họ muốn làm | Quyết định thiết kế |
| --- | --- | --- |
| Học sinh 13–17 tuổi mới học | Hiểu lời chào, nội quy đơn giản và từ thường gặp ở trường | Hướng dẫn tiếng Việt, ví dụ học đường, phản hồi rõ, nút nghe lại và câu hỏi không giới hạn thời gian. |
| Người lớn mới học | Giao tiếp cơ bản trong sinh hoạt, du lịch hoặc công việc | Cho chọn mục tiêu và đổi ngữ cảnh ví dụ theo mục tiêu. Giữ câu chữ ngắn, phong cách minh họa tươi sáng. |
| Trẻ dưới 13 tuổi | Khám phá và thực hành với sự hỗ trợ của người lớn | Thiết kế dễ đọc và thao tác đơn giản. Đề xuất kiểm thử có người lớn đi cùng; nhóm kiểm thử độc lập đầu tiên là người 13 tuổi trở lên và người lớn. |

Nhóm tuổi giúp chọn ngữ cảnh, không quyết định điểm. Người chơi có thể bỏ qua câu hỏi tuổi. Mục tiêu là một trong bốn lựa chọn: giao tiếp hằng ngày, học ở trường, du lịch hoặc công việc. MVP dùng Android ngang, tiếng Việt cho hướng dẫn và tiếng Anh cho nội dung học. Phạm vi phát hành công khai cho trẻ em sẽ được xem xét riêng trước khi tuyển người dùng ở nhóm tuổi này.

| Mốc | Phạm vi |
| --- | --- |
| Phase 0 | Chốt sản phẩm, luồng, định hướng hình ảnh, cấu trúc học và danh sách công việc. |
| Phase 1 | Nền tảng Unity, API và PostgreSQL; xác minh bản chạy trên thiết bị và API hoạt động. |
| Phase 2 | Một luồng hoàn chỉnh với Mira tại Starter Village: một bài A1, thực hành bốn kỹ năng, Word Match, phản hồi và lưu tiến độ. |
| MVP | Ba unit A1, Starter Village, Word Match, Sentence Builder, theo dõi tiến độ và ôn lỗi. Xem [PRD](01_PRD.md) để biết các yêu cầu còn lại. |

Khu vực lớn, chấm phát âm chuyên sâu, NPC AI thời gian thực và cấp độ cao hơn A1 thuộc các mốc sau MVP theo [roadmap](07_ROADMAP.md).

## 2. Luồng và điều kiện chuyển bước

| Bước | Đầu vào và thao tác | Điều kiện đạt |
| --- | --- | --- |
| 1. Mở lần đầu | Vào thiết lập lộ trình nếu thiếu hồ sơ hoặc hồ sơ lỗi. Chọn nhóm tuổi hoặc bỏ qua. | Menu chính chưa xuất hiện. Điểm trình độ không phụ thuộc vào tuổi. |
| 2. Chọn mục tiêu | Chọn một mục tiêu học. Có thể quay lại chỉnh nhóm tuổi. | Mục tiêu chỉ đổi ngữ cảnh luyện tập. |
| 3. Đánh giá | Mỗi màn một câu. Chọn đáp án hoặc **Chưa biết**. Có thể quay lại sửa. | Chỉ tạo kết quả sau khi đã ghi đủ lựa chọn. **Chưa biết** là một lựa chọn hợp lệ. |
| 4. Xem lộ trình | Hiển thị điểm bắt đầu, giới hạn của bài và nội dung luyện đề xuất. Bấm **Tới menu chính**. | Lưu hồ sơ khi người chơi xác nhận. Nếu thoát trước khi xác nhận lần đầu, lần mở sau trở lại thiết lập. Khi đánh giá lại, hồ sơ cũ còn hiệu lực cho đến lúc xác nhận kết quả mới. |
| 5. Menu chính | Lần mở sau có hồ sơ hợp lệ đi thẳng vào menu. | Chỉ **Bắt đầu chơi** mới đưa người chơi vào Starter Village. |
| 6. Khám phá | Đi theo lối lát đá tới quảng trường. Nút **Gặp Mira** hiện khi đủ gần. | Người chơi định hướng được bằng đường đi, Mira và Knowledge Crystal. |
| 7. Luyện tập | Nghe → chọn thông tin; nói → nhắc lại và thực hành một câu; đọc → trả lời; viết → xếp từ hoặc viết câu ngắn theo phạm vi bài. Cuối buổi có Word Match. | Phản hồi giúp sửa lỗi. Nhắc lại câu mẫu là thực hành nói, không dùng làm điểm chấm phát âm. |
| 8. Lưu và trở lại | Kết thúc bài hoặc thoát giữa chừng, mở lại game và tới Mira. | Lượt đầu tiếp tục từ hoạt động chưa xong. Màn kết quả phân biệt đúng ngay lần đầu và đúng sau khi thử lại. |

Các bước 1–5 là điều kiện vào game. Các bước 6–8 là vòng lặp chơi–học của bài đầu tiên.

## 3. Wireframe và không gian

Các màn dùng khung ngang. Nội dung tương tác nằm trong vùng an toàn của màn hình.

```text
MENU CHÍNH                               STARTER VILLAGE
┌──────────────────────────────┐         ┌──────────────────────────────┐
│ English Adventure World     │         │ Về menu      Đi tới chỗ Mira │
│                 Tranh làng   │         │         Knowledge Crystal    │
│ [Bắt đầu chơi]  và Mira      │         │              Mira            │
│ [Đánh giá lại]               │         │     Đường đá và người chơi   │
│                              │         │ [Điều hướng]     [Gặp Mira]* │
└──────────────────────────────┘         └──────────────────────────────┘
                                         * Hiện khi ở đủ gần

ĐÁNH GIÁ                                 KẾT QUẢ
┌──────────────────────────────┐         ┌──────────────────────────────┐
│ Câu hiện tại / Tổng số       │         │ Lộ trình đề xuất             │
│ Câu hỏi hoặc đoạn ngắn       │         │ Điểm bắt đầu và giới hạn     │
│ [Đáp án 1]     [Đáp án 2]     │         │ Nội dung luyện đề xuất       │
│ [Đáp án 3]     [Chưa biết]    │         │                              │
│ [Quay lại]                   │         │ [Quay lại]  [Tới menu chính] │
└──────────────────────────────┘         └──────────────────────────────┘
```

| Màn | Phác bố cục từ trên xuống |
| --- | --- |
| Thiết lập hồ sơ và mục tiêu | Tên bước → một câu hỏi → tối đa bốn nút lựa chọn → nút quay lại từ bước thứ hai. |
| Đánh giá | Câu hiện tại/tổng số → câu hỏi → các đáp án → **Chưa biết** gần nhóm đáp án → quay lại ở mép dưới. |
| Kết quả | Điểm bắt đầu gợi ý → nội dung luyện theo mục tiêu → giới hạn của kết quả → quay lại hoặc **Tới menu chính**. |
| Menu chính | Tranh làng bên phải → tên game và **Bắt đầu chơi** bên trái → **Đánh giá lại** ở cấp phụ. |
| Starter Village | Điểm xuất phát → lối đá ngắn → quảng trường → Mira → Knowledge Crystal phía sau làm mốc. HUD sát mép, giữa màn dành cho cảnh và nhân vật. |
| Học với Mira và Word Match | Hướng dẫn ngắn → câu hoặc từ chính → đáp án hoặc điều khiển nghe → phản hồi và một hành động tiếp theo. Nhãn và các nút thoát luôn đọc được. |

### Định hướng hình ảnh

- Ngôi làng fantasy 3D tươi sáng, tinh nghịch, dễ đọc cho cả trẻ em và người lớn. Cảnh có ánh nắng ấm, mái ngói xanh ngọc và đất nung, nền kem, nhấn tím ở Mira và xanh ngọc ở Knowledge Crystal.
- Lối đá và màu mái làm mốc dẫn đường; giữ khoảng trống quanh Mira để di chuyển và đọc lời thoại. Khi học, nền giấy sáng và chữ sẫm ưu tiên từ vựng và đáp án.
- Tranh menu và chân dung Mira hiện có là tham chiếu nội bộ cho màu và tạo hình. Cảnh 3D hiện tại dùng để xem bố cục. Dùng một bộ nhà và quầy mẫu, Mira, Knowledge Crystal và khung giao diện làm bộ kiểm chứng trước khi nhân rộng.
- Tiêu chí handoff của mỗi asset 3D gồm kích thước, pivot, số tam giác, vật liệu và ảnh dưới camera gameplay. Tiêu chí UI gồm chữ tiếng Việt có dấu, trạng thái nhấn, tương phản trên nền chuyển động và vùng an toàn. Xem [workflow đồ họa](../skills/english-adventure-visuals/SKILL.md).

## 4. Chuẩn mục tiêu học và rà nhanh hiện trạng

Điểm bắt đầu của người chơi được diễn đạt trong phạm vi nội dung A1 của game. CEFR tách các hoạt động tiếp nhận và tạo lập ngôn ngữ, đồng thời phân biệt nói độc thoại và tương tác. Bài đầu vào hiện có chỉ lấy tín hiệu từ từ vựng, ngữ pháp và đọc câu ngắn; chưa có bằng chứng nghe, nói hoặc viết độc lập để suy ra năng lực tổng thể. [Mô tả CEFR của Hội đồng Châu Âu](https://www.coe.int/en/web/common-european-framework-reference-languages/cefr-descriptors-search) · [Bảng tự đánh giá Europass](https://europass.europa.eu/en/common-european-framework-reference-language-skills)

| Unit A1 | Nghe | Nói | Đọc | Viết |
| --- | --- | --- | --- | --- |
| 1. Gặp cư dân trong làng | Bắt được tên qua lời chào chậm, rõ | Chào và giới thiệu bằng mẫu câu đơn giản | Hiểu bảng tên hoặc lời giới thiệu ngắn | Viết một lời chào hoặc câu giới thiệu tên mẫu |
| 2. Sinh hoạt hằng ngày | Nhận ra giờ và hoạt động quen thuộc | Hỏi hoặc nói ngắn về một thói quen | Tìm giờ và nội dung trong lịch đơn giản | Viết một câu về giờ và hoạt động |
| 3. Tìm đường quanh làng | Nhận ra tên địa điểm và hướng cơ bản | Hỏi đường và đáp lại bằng cụm từ ngắn | Tìm địa điểm hoặc giờ trên bảng chỉ dẫn | Viết lời nhắn ngắn về nơi hoặc giờ gặp |

| Nội dung hiện có | Kết quả rà trên tài liệu và mã | Điều kiện duyệt |
| --- | --- | --- |
| Sáu câu đầu vào | Mỗi câu có một đáp án dự kiến. Hai câu đọc lấy thông tin hiển thị trực tiếp. Câu về Tom đã ghi rõ “Tom gets to the station at eight” trong bản bấm thử và bộ câu hỏi Unity. | Người duyệt xác nhận độ khó, đáp án, phương án nhiễu và cách mô tả kết quả. |
| Ba mức nội bộ A1 | Ngưỡng hiện tại là 0–2, 3–4 và 5–6 câu. Chỉ dùng để chọn thứ tự luyện trong vùng A1. | Xem lại ngưỡng sau thử nghiệm trước khi dùng để xếp người học thực tế. |
| Bài của Mira | Nghe giờ và đọc ngày là hai bài nhận diện thông tin; phần nói là tự luyện, phần viết xếp từ luyện trật tự câu. | Phân biệt bài tập có hỗ trợ với nhiệm vụ nói/viết tự tạo đầu ra. Kiểm tra giọng đọc và transcript. |
| Word Match | Ba từ khớp với nghĩa trong ngữ cảnh làng. Gợi ý dùng trước khi hiện ví dụ đáp án. | Người duyệt xác nhận nghĩa, ví dụ song ngữ và mức phù hợp cho người mới. |

### Bàn giao rà soát chuyên môn

[Mở phiếu rà soát A1](../phase-0-a1-review.html) để xem câu hỏi, nghe hai clip, ghi kết luận theo nhóm và tải biên bản. Kết quả do người rà soát điền. Phiếu không gửi dữ liệu qua mạng.

[Công cụ AI soạn và rà câu hỏi](../../tools/learning-review/run.mjs) tạo bộ trắc nghiệm nháp theo chủ đề A1. Bước rà AI làm lại từng câu mà không xem đáp án đã khai báo, rồi báo đáp án khớp, lệch, mơ hồ hoặc thiếu đáp án. Khi chấm, công cụ đối chiếu lựa chọn với đáp án trong bộ câu hỏi và ghi rõ kết quả thử nếu bộ câu hỏi còn nháp. Báo cáo AI là đầu vào cho người duyệt chuyên môn.

| Bước kiểm tra công cụ AI | Bằng chứng hiện tại |
| --- | --- |
| Soạn nháp A1 có đáp án và giải thích | Kiểm thử phản hồi mô phỏng, số lượng câu và quy tắc giữ trạng thái nháp đã đạt. |
| Rà độc lập rồi đối chiếu đáp án | Kiểm thử phản hồi mô phỏng đã đạt cho đáp án khớp, lệch và câu mơ hồ. Đáp án gốc không có trong dữ liệu gửi AI ở bước rà. |
| Chấm lựa chọn bằng key | Chạy cục bộ bằng [bộ mẫu](../../tools/learning-review/sample-bank.json), thu được 1 đúng, 1 sai, 1 chưa trả lời. |
| Chạy quy trình với AI thật | Chờ cấu hình `OPENAI_API_KEY` trên máy phát triển. |

#### Đáp án đối chiếu và giới hạn đo

| Câu | Đáp án đối chiếu | Bằng chứng và giới hạn |
| --- | --- | --- |
| 1. Nghĩa của “apple” | Quả táo | Hai lựa chọn còn lại là tên các loại quả khác. Câu này đo nhận diện nghĩa của một từ đơn. |
| 2. “I ___ a student.” | am | Chủ ngữ `I` đi với `am`. Câu này đo chọn dạng động từ đã cho. |
| 3. “Mia has a blue bag.” | Xanh dương | Tính từ `blue` đứng trước `bag`. Câu này đo tìm một thông tin trực tiếp. |
| 4. Nghĩa của “breakfast” | Bữa sáng | Ba phương án là các bữa trong ngày. Câu này đo nhận diện nghĩa một từ. |
| 5. “She ___ to school every day.” | goes | `She` đi với `goes` trong câu khẳng định hiện tại đơn. Câu này đo chọn dạng động từ đã cho. |
| 6. Giờ Tom đến ga | 8 giờ | `at eight` là giờ đến, `at nine` là giờ tàu rời ga. Dùng `gets to the station` để xác định rõ địa điểm. |

Mỗi nhóm từ vựng, ngữ pháp và đọc có hai câu. Câu trả lời đúng được một điểm, lựa chọn **Chưa biết** được không điểm. Khi hòa, bản thử ưu tiên từ vựng rồi ngữ pháp. Một hoặc hai câu đúng chỉ là tín hiệu chọn dạng luyện đầu tiên. Điểm đầu vào không đo nghe, nói hoặc viết tự do. Khi dùng bản chép lời cho câu nghe, ghi nhận là luyện có hỗ trợ. Nút **Đã luyện nói** xác nhận đã tự luyện, không dùng để đo khả năng phát âm. Bài xếp từ đo trật tự từ, chưa đo khả năng tự viết câu.

#### Mẫu nhiệm vụ và cách nhận biết người học đạt được mục tiêu

Đây là mẫu đề để duyệt, mỗi mục thể hiện một đầu ra quan sát được. Ở phần nói, người nghe kiểm tra thông tin cần truyền đạt. Ở phần viết, mẫu đáp án minh họa ý cần có. Thử thêm một biến thể tương đương trước khi kết luận người học vận dụng được kỹ năng.

| Unit | Kỹ năng | Nhiệm vụ mẫu | Dấu hiệu đạt |
| --- | --- | --- | --- |
| Gặp cư dân trong làng | Nghe | Nghe “Hello, I’m Mira” và chọn tên. | Chọn Mira khi chưa xem transcript. |
| Gặp cư dân trong làng | Nói | Trả lời “What’s your name?” bằng tên nhân vật giả định. | Dùng một cụm nói được tên, chẳng hạn “I’m Sam” hoặc “My name is Sam”. |
| Gặp cư dân trong làng | Đọc | Đọc “Hello! I’m Ben” trên thẻ và chọn người đang chào. | Chọn Ben. |
| Gặp cư dân trong làng | Viết | Viết một lời chào ngắn, ký tên nhân vật giả định. | Có lời chào và tên, ví dụ “Hello! I’m Sam.” |
| Sinh hoạt hằng ngày | Nghe | Nghe “I have breakfast at seven” và chọn giờ. | Chọn 7 giờ trước khi đọc transcript. |
| Sinh hoạt hằng ngày | Nói | Trả lời “What time do you get up?” theo thẻ giờ 7:00. | Nói được hoạt động và giờ, ví dụ “I get up at seven.” |
| Sinh hoạt hằng ngày | Đọc | Đọc dòng “Lunch is at twelve.” | Nhận ra giờ ăn trưa là 12 giờ. |
| Sinh hoạt hằng ngày | Viết | Viết một câu về giờ đi học theo tranh và mốc 8:00. | Có hoạt động đi học và giờ 8, ví dụ “I go to school at eight.” |
| Tìm đường quanh làng | Nghe | Nghe “Turn left at the library” và chọn hướng tại thư viện. | Chọn trái trước khi đọc transcript. |
| Tìm đường quanh làng | Nói | Nhìn tranh thư viện cạnh trường rồi trả lời “Where’s the library?” | Nói được quan hệ vị trí, ví dụ “Next to the school.” |
| Tìm đường quanh làng | Đọc | Đọc bảng chỉ hướng “Library on the left”. | Chọn đúng lối bên trái. |
| Tìm đường quanh làng | Viết | Viết một lời hẹn có địa điểm và giờ đã cho. | Nêu đúng cả hai, ví dụ “Meet me at the library at nine.” |

Người có chuyên môn tiếng Anh rà bảng trên và đối chiếu [bộ câu hỏi](../../Assets/_Project/Scripts/Game/PlacementAssessment.cs), [bài Mira](../../Assets/_Project/Scripts/Game/MiraLesson.cs) và [Word Match](../../Assets/_Project/Scripts/Game/WordMatchProgress.cs). Kiểm tra mức từ vựng, độ khó, đáp án thay thế và cách phân biệt câu làm có gợi ý với câu làm độc lập. Nghe clip mẫu và so với transcript. Kết quả duyệt cần có tên người duyệt, ngày và các mục cần sửa. [Mô tả CEFR của Hội đồng Châu Âu](https://www.coe.int/en/web/common-european-framework-reference-languages/cefr-descriptors-search)

| Clip cần nghe | Lời dự kiến | Kết quả kiểm tra tự động ngày 14/12/2026 |
| --- | --- | --- |
| [Giờ mở thư viện](../../Assets/_Project/Resources/LearningAudio/LibraryAtNine.wav) | The library opens at nine. | Clip tạo lại bằng Piper, nhận dạng tiếng Anh Mỹ trên máy khớp transcript. |
| [Mira mời giới thiệu tên](../../Assets/_Project/Resources/LearningAudio/IntroduceYourself.wav) | Please tell me your name. | Clip thay đoạn giới thiệu cũ. Nhận dạng tiếng Anh Mỹ trên máy khớp transcript. Mẫu để người học trả lời là “I’m [tên bạn]. Nice to meet you!” |

Hai clip dùng LJSpeech Medium của Piper. Model card ghi dữ liệu LJ Speech thuộc phạm vi công cộng. Repo chứa WAV, tách khỏi mô hình và bộ tổng hợp. Kết quả tự động kiểm tra nội dung lời thoại; người duyệt nghe lại để xác nhận độ rõ, tốc độ và tính phù hợp cho người học. [Nguồn giọng và model card](https://huggingface.co/rhasspy/piper-voices/blob/v1.0.0/en/en_US/ljspeech/medium/MODEL_CARD)

#### Các nhánh cần xác minh

| Ca kiểm tra | Kết quả rà Phase 0 |
| --- | --- |
| Hồ sơ trống hoặc hỏng | Qua đọc mã, scene sẽ chuyển về thiết lập. Chờ kiểm tra trên thiết bị. |
| Thoát trước khi xác nhận kết quả | Qua đọc mã, chưa lưu hồ sơ mới. Chờ kiểm tra đóng và mở ứng dụng. |
| Sửa đáp án bằng nút quay lại | Qua đọc mã, đáp án trước được giữ và thay bằng lựa chọn mới. Chờ kiểm tra thao tác màn hình. |
| Chỉ thay nhóm tuổi hoặc mục tiêu | Đã chạy 65.536 tổ hợp bằng mã chấm điểm hiện tại (4.096 tổ hợp đáp án × 4 nhóm tuổi × 4 mục tiêu). Điểm, điểm từng nhóm kỹ năng, mức gợi ý và quy tắc ưu tiên khi hòa đều khớp. |
| Có hồ sơ hợp lệ | Qua đọc mã, mở menu chính; cảnh làng chỉ bắt đầu từ nút bắt đầu trong luồng thông thường. Chờ kiểm tra trên thiết bị. |
| Thoát khi đánh giá lại | Qua đọc mã, hồ sơ đã lưu tiếp tục dùng. Chờ kiểm tra trên thiết bị. |

## 5. Danh sách Phase 1 theo thứ tự

| Thứ tự | Công việc | Bằng chứng nghiệm thu |
| --- | --- | --- |
| 1 | Chuẩn bị Editor, license và Android Build Support. | Project import được bằng phiên bản Unity đã chốt và Android là đích build hợp lệ. |
| 2 | Kiểm tra Bootstrap, scene, input, camera và UI nền. | Play Mode chạy đúng thứ tự từ đánh giá tới menu; từ menu vào làng bằng nút bắt đầu; kiểm tra bàn phím/cảm ứng theo môi trường. |
| 3 | Kiểm tra PostgreSQL, migration, health và xác thực NestJS. | Migration chạy lại an toàn. Health phản ánh trạng thái DB. Tài khoản đọc được hồ sơ của mình bằng token hợp lệ. |
| 4 | Kiểm tra CI và tạo bản Android nội bộ. | Có kết quả CI và log build. Mở bản build trên Android và chạy luồng nền từ đầu. |
| 5 | Chốt Phase 1. | Log/test và ghi chú thiết bị cho các mục trên, mọi lỗi chặn luồng nền đã được xử lý. |

## 6. Điểm chốt Phase 0

| Hạng mục | Trạng thái |
| --- | --- |
| Đối tượng, phạm vi và thứ tự onboarding → menu → chơi | Chủ dự án duyệt phạm vi bài A1 đầu tiên và thứ tự vào game ngày 14/12/2026. |
| Wireframe, bố cục Starter Village, định hướng hình ảnh | Chủ dự án duyệt bản bấm thử và hướng hình ảnh ngày 14/12/2026. |
| Thiết kế A1 và ánh xạ kỹ năng | Đã so với mô tả CEFR, rà 6 câu đầu vào và soạn 12 nhiệm vụ mẫu có tiêu chí đạt. Chờ người có chuyên môn tiếng Anh xác nhận. |
| Backlog Phase 1 và tiêu chí kiểm tra | Đã viết theo thứ tự phụ thuộc và bằng chứng cần có. Sẵn sàng triển khai sau khi Phase 0 qua rà soát chuyên môn. |

Hạng mục còn mở là kết luận rà chuyên môn A1. Ghi người duyệt, ngày và nội dung cần sửa trong bảng này trước khi mở Phase 1.
