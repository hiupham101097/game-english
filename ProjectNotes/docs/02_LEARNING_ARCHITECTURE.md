# Learning Architecture — Khung nội dung và năng lực

## 1. Nguyên tắc
Dùng CEFR làm khung tham chiếu. Nội dung MVP tập trung A1. AI rà và tự duyệt trắc nghiệm cho bản thử nội bộ theo tiêu chí trong [hồ sơ Phase 0](09_PHASE_0_DISCOVERY.md). Kết quả đầu vào gợi ý bài luyện A1 trong game.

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
