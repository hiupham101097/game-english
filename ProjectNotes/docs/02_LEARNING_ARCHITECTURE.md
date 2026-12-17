# Learning Architecture — Khung nội dung và năng lực

## 1. Nguyên tắc
Dùng CEFR làm khung tham chiếu. Bản Windows có bài nhập môn A1 với Mira và một bài mẫu cho từng cấp A1–C2 ở thư viện. Người chơi chọn cấp hiện tại hoặc làm bài đánh giá từ A1. Mỗi cấp A1–C2 có hai bộ luân phiên cho từng nhóm tuổi, mỗi bộ gồm một đoạn nghe có câu hỏi, một đề trả lời qua micro, một đoạn đọc hiểu và một đề tự viết. Nói và Viết được nhận xét bằng AI chạy cục bộ. Cả bốn kỹ năng phải đạt yêu cầu mới có thể thử cấp tiếp theo. Màn hình kết quả báo trạng thái từng kỹ năng ở cấp vừa làm và gợi ý cấp bắt đầu. Hồ sơ cũ vẫn đọc được. Mục **Bài của bạn** dùng cấp đã lưu, với đề nói và viết chọn theo nhóm tuổi và mục đích. Các cấp khác vẫn có thể mở trực tiếp trong thư viện.

| Cấp | Chủ đề và kỹ năng luyện |
| --- | --- |
| A1 | Gặp bạn mới. Nhận ra thông tin ngắn, giới thiệu bản thân và viết lời hẹn đơn giản. |
| A2 | Đổi kế hoạch. Nghe thông báo, đọc tin nhắn, giải thích thay đổi và đưa phương án khác. |
| B1 | Tổ chức sự kiện. Theo dõi lý do và quyết định, kể lại sự việc và viết hướng dẫn cho nhóm. |
| B2 | So sánh phương án. Nhận ra quan điểm, cân nhắc ưu nhược điểm và bảo vệ đề xuất. |
| C1 | Đọc hàm ý. Xác định điều kiện trong lập luận, phát hiện giới hạn của bằng chứng và viết đề xuất có điều kiện. |
| C2 | Tổng hợp và điều chỉnh giọng điệu. Nhận ra nhượng bộ tinh tế, dung hòa hai ý kiến và đổi cách trình bày theo người nghe. |

Thư viện dùng `LibraryLessons.json` cùng audio ngoại tuyến. Bài nghe và đọc hiểu ghi hoàn thành khi chọn đúng. Bài đọc thành tiếng đối chiếu bản nhận dạng với câu mẫu. Bài nói dùng bản nhận dạng để đánh giá ngữ pháp và mức độ đáp ứng đề theo hai tiêu chí riêng. Bài viết và bài mẫu cho phép tự đối chiếu. Đây là các hoạt động ngắn để luyện theo cấp. Việc đánh giá năng lực toàn cấp cần thêm nhiều nhiệm vụ, rubric và dữ liệu thực hành. [Thang mô tả CEFR](https://rm.coe.int/common-european-framework-reference-for-languages-learning-teaching/16809ea0d4)

Hồ sơ v1 gồm năm trường vẫn đọc được với cấp A1. Bản lưu mới thêm cấp bắt đầu và cách xác định cấp, trong cùng khóa để giữ tuổi, mục đích và tiến độ cũ. Người dưới 13 tuổi có các lựa chọn giao tiếp, học ở trường và du lịch. Bản nháp theo tình huống được lưu riêng để khi đổi mục đích, bài của chủ đề cũ vẫn còn.

## 2. Các miền kiến thức
1. Vocabulary: nghĩa, từ loại, word family, collocation, synonyms/antonyms.
2. Grammar: cấu trúc, cách dùng, ví dụ, lỗi phổ biến.
3. Phonetics: IPA, nguyên âm, phụ âm, trọng âm, nối âm.
4. Pronunciation: luyện âm/từ/câu; phản hồi phát âm khi có công cụ đủ tin cậy.
5. Listening: nhận diện từ, nghe câu, hội thoại, ý chính.
6. Speaking: phản hồi theo tình huống, diễn đạt ý.
7. Reading: đọc câu/đoạn, ý chính, suy luận ngữ cảnh.
8. Writing: chính tả, sắp xếp câu, viết câu/đoạn.
9. Semantics: nghĩa theo ngữ cảnh, từ đa nghĩa, sắc thái.
10. Pragmatics: lịch sự, yêu cầu, đề nghị, từ chối, ngữ cảnh xã hội.

## 3. Cấu trúc nội dung
LearningPath → Course → Unit → Lesson → Activity → Exercise/Question.

Mỗi lesson nên có:
- `title`
- `cefr_level`
- `topic`
- `learning_objectives`
- `estimated_minutes`
- `prerequisites`
- `content_blocks`
- `activities`
- `assessment`
- `review_items`

## 4. Mẫu Unit A1: Daily Life
### Learning objectives
- Nhận biết và dùng từ vựng về sinh hoạt hằng ngày.
- Dùng Present Simple trong câu khẳng định đơn giản.
- Hỏi và trả lời về thói quen.
- Hiểu một hội thoại ngắn về buổi sáng.

### Lesson 1: Daily routine vocabulary
Từ mẫu: wake up, get dressed, have breakfast, go to work, go to school, go to bed.
Hoạt động: nghe từ, ghép từ-hình, chọn nghĩa, điền từ vào câu.

### Lesson 2: Present Simple
Nội dung: câu khẳng định, phủ định và câu hỏi cơ bản; he/she/it + verb-s.
Hoạt động: sửa lỗi, sắp xếp từ, chọn dạng động từ.

### Lesson 3: Talk about your day
Nội dung: hỏi giờ, mô tả thói quen, trạng từ tần suất cơ bản.
Hoạt động: nghe hội thoại, chọn phản hồi, sắp xếp câu, viết 3–5 câu.

## 5. Nguyên tắc thiết kế bài tập
- Mỗi câu hỏi kiểm tra một mục tiêu chính.
- Tránh câu hỏi mơ hồ có nhiều đáp án đúng nhưng chỉ chấp nhận một.
- Có giải thích ngắn và ví dụ.
- Có distractor hợp lý.
- Độ khó tăng dần.
- Không dùng dịch từng từ làm phương pháp duy nhất.
- Phân biệt lỗi kiến thức và lỗi thao tác game.

## 6. Spaced repetition
Bắt đầu bằng lịch đơn giản có thể cấu hình, ví dụ 1, 3, 7, 14, 30 ngày. Điều chỉnh theo kết quả nhớ/khó/dễ và lịch sử trả lời. Không coi đây là lịch tối ưu cố định.
Lưu `next_review_at`, `interval_days`, `ease_factor` hoặc một mô hình scheduler có thể thay thế.

## 7. Mastery
Theo dõi riêng từng kỹ năng và mục tiêu:
- unseen
- learning
- familiar
- mastered
- needs_review

Một item chỉ được xem là mastered khi người học thể hiện khả năng nhớ lại qua nhiều lần, có khoảng cách thời gian và nhiều dạng bài.
