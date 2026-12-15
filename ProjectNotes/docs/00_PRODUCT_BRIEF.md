# Product Brief — English Adventure World

## 1. Tầm nhìn
Xây dựng một game mobile học tiếng Anh, trong đó người chơi tiến bộ trong thế giới game bằng cách vận dụng tiếng Anh. Game kết hợp chương trình học có cấu trúc với trải nghiệm RPG: khám phá bản đồ, gặp NPC, làm nhiệm vụ, giải đố và nhận phần thưởng.

## 2. Vấn đề cần giải quyết
Người học thường:
- Học từ rời rạc nhưng khó dùng trong câu và tình huống.
- Thiếu động lực duy trì việc học.
- Không biết mình yếu ở kỹ năng nào.
- Thiếu môi trường thực hành nghe, nói và giao tiếp.

## 3. Giá trị cốt lõi
1. Học có lộ trình theo CEFR, bắt đầu từ A1.
2. Học từ vựng trong ngữ cảnh và tái sử dụng qua nhiều hoạt động.
3. Game hóa để tăng động lực nhưng không đánh đổi chất lượng học.
4. Theo dõi tiến bộ theo năng lực, không chỉ theo XP.
5. Cá nhân hóa nội dung ôn tập theo lỗi sai và lịch sử ghi nhớ.

## 4. Đối tượng
MVP tập trung người mới bắt đầu A1, ưu tiên kiểm thử với người từ 13 tuổi trở lên và người trưởng thành. Từ đầu, thiết kế hình ảnh và thao tác cũng phục vụ trẻ em, với phương án kiểm thử có người lớn đi cùng. Xem [hồ sơ Phase 0](09_PHASE_0_DISCOVERY.md) để biết các nhóm người chơi và phạm vi kiểm thử đề xuất.

## 5. Nền tảng và công nghệ mặc định
- Unity 3D, C#.
- Windows x64 trước. Tích hợp Android và iOS khi bản desktop ổn định.
- NestJS REST API.
- PostgreSQL.
- Object storage cho audio/image.
- Speech recognition/TTS là tích hợp giai đoạn sau; thiết kế interface để thay nhà cung cấp dễ dàng.

## 6. Định hướng hình ảnh
3D Cartoon Fantasy Adventure RPG:
- Màu sắc tươi sáng, thân thiện.
- Nhân vật cách điệu, biểu cảm rõ.
- Thế giới chia khu vực nhỏ, mở khóa theo tiến độ.
- UI học tập dễ đọc, độ tương phản cao.
- Hiệu ứng thưởng ngắn, không gây nhiễu khi học.
- Tránh phong cách quá trẻ con nếu sản phẩm hướng tới nhiều độ tuổi.

## 7. Nguyên tắc sản phẩm
- Learning-first: gameplay phục vụ mục tiêu học.
- Session ngắn: một phiên học khoảng 5–15 phút.
- Feedback rõ: giải thích vì sao đúng/sai.
- Accessibility: phụ đề, điều chỉnh âm lượng, không bắt buộc âm thanh trong mọi bài.
- Offline-friendly: cache nội dung bài học đã tải khi có thể.
- Privacy by design: xin quyền microphone đúng lúc, giải thích mục đích, cho phép bỏ qua.

## 8. Thành công của MVP
- Người dùng hoàn thành onboarding và bài đánh giá đầu vào.
- Người dùng hoàn thành được một unit A1.
- Có ít nhất 2 mini-game hoạt động.
- Tiến độ và câu trả lời được lưu.
- Có thể xem lại lỗi sai và ôn tập.
- Nội dung được tải từ backend hoặc seed data có cấu trúc.
- Không có lỗi nghiêm trọng trong luồng học cốt lõi.
