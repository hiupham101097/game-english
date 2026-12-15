# Product Requirements Document (PRD)

## 1. Mục tiêu MVP
Phát hành prototype có thể kiểm chứng vòng lặp: **Explore → Learn → Practice → Earn → Review**.

## 2. Phạm vi MVP
### Có trong MVP
- Onboarding và chọn mục tiêu học.
- Đánh giá trình độ cơ bản (không tuyên bố là bài thi CEFR chính thức).
- Home/World Map.
- Một khu vực game: Starter Village.
- Một nhân vật người chơi đơn giản.
- 3–5 NPC có hội thoại viết sẵn.
- 1 learning path A1, tối thiểu 3 unit mẫu.
- Vocabulary và Grammar cơ bản.
- Hai mini-game: Word Match, Sentence Builder.
- Audio playback cho từ/câu (asset thu âm hoặc TTS đã kiểm tra).
- XP, level, coins và quest đơn giản.
- Lưu tiến độ và lịch sử trả lời.
- Màn hình Progress và Review Mistakes.

### Không có trong MVP
- Multiplayer/PvP/guild.
- Open world liền mạch.
- PvE combat phức tạp.
- Tạo nội dung học tự do bằng AI mà không duyệt.
- Chấm phát âm chuyên sâu.
- AI NPC realtime voice.
- CEFR A1–C2 hoàn chỉnh.
- Marketplace hoặc giao dịch tiền thật.

## 3. User stories
- Là người mới học, tôi muốn chọn mục tiêu để nhận lộ trình phù hợp.
- Là người học, tôi muốn biết nghĩa, cách dùng và phát âm của từ.
- Là người học, tôi muốn luyện đặt từ thành câu.
- Là người học, tôi muốn nhận giải thích sau khi trả lời.
- Là người học, tôi muốn thấy tiến bộ theo kỹ năng.
- Là người học, tôi muốn ôn lại nội dung đã quên.
- Là người chơi, tôi muốn nhận phần thưởng khi hoàn thành nhiệm vụ học.

## 4. Luồng người dùng chính
1. Lần đầu mở game, chọn nhóm tuổi hoặc bỏ qua.
2. Chọn mục tiêu, làm bài đánh giá ngắn và xác nhận lộ trình đề xuất.
3. Mở menu chính sau khi lưu hồ sơ. **Bắt đầu chơi** đưa người chơi vào Starter Village. Người đã có hồ sơ mở thẳng menu và có thể đánh giá lại.
4. Nhận quest từ NPC.
5. Mở lesson.
6. Học từ/cấu trúc.
7. Chơi mini-game luyện tập.
8. Nhận feedback và XP.
9. Kết thúc lesson, lưu tiến độ.
10. Xem phần cần ôn tập.

## 5. Yêu cầu chức năng
### Learning
- Nội dung có level, topic, learning objective, explanation, examples.
- Một vocabulary item có spelling, part of speech, meaning, phonetic transcription, audio, example, tags.
- Một grammar point có rule, form, usage, examples, common mistakes.
- Bài tập hỗ trợ: multiple choice, matching, fill blank, reorder words.
- Mỗi câu hỏi có đáp án, giải thích, độ khó và kỹ năng được đánh giá.
- Chấm điểm xác định bằng đáp án/rule; không gửi đáp án lên LLM để quyết định.

### Game
- Điều khiển nhân vật cơ bản: di chuyển, camera, tương tác.
- Quest có điều kiện bắt đầu/hoàn thành.
- Reward được cấp từ server hoặc logic xác thực.
- Không cho phép client tự quyết định phần thưởng có giá trị kinh tế.
- Gameplay không khóa người dùng quá lâu khỏi nội dung học.

### Progress
- Lưu lesson status, score, attempts, mistakes, review due date.
- Dashboard phân biệt game progress và learning mastery.
- Mastery không chỉ dựa vào một lần trả lời đúng.

### Audio
- Nút nghe lại.
- Chọn accent khi có dữ liệu (US/UK).
- Có phụ đề/phonetic support.
- Không tự động ghi âm người dùng khi chưa xin quyền.

## 6. Yêu cầu phi chức năng
- Kiểm thử hiệu năng trên Windows x64 trước. Khi tích hợp Android, tối ưu cho thiết bị tầm trung.
- Màn hình học phải đọc rõ trên điện thoại nhỏ.
- API có version `/api/v1`.
- Có logging, error handling và crash reporting.
- Bảo vệ token và dữ liệu cá nhân.
- Có unit test cho scoring, progression, review scheduling.
- Có loading, empty, offline và error states.

## 7. Tiêu chí nghiệm thu MVP
- Người dùng mới có thể hoàn tất onboarding.
- Có thể vào Starter Village và tương tác NPC.
- Có thể học qua ba unit A1 đã xác định. Mốc Phase 2 kiểm chứng một bài đầu-cuối trước khi mở rộng.
- Word Match và Sentence Builder chạy được.
- Đáp án sai có giải thích hữu ích.
- Tiến độ còn nguyên sau khi đóng/mở app.
- Có danh sách câu/từ cần ôn tập.
- Backend từ chối request không hợp lệ và xác thực quyền truy cập.
