# Instructions for Codex

Bạn đang làm việc trên dự án English Adventure World, một game học tiếng Anh Unity 3D.

## Trước khi code
1. Đọc `README.md` và toàn bộ tài liệu liên quan trong `docs/`.
2. Kiểm tra repository hiện có trước khi thay đổi.
3. Nếu repo chưa có code, đề xuất cấu trúc và tạo skeleton tối thiểu.
4. Nêu assumptions và các quyết định cần xác nhận.
5. Lập implementation plan theo task nhỏ và tiêu chí nghiệm thu.

## Nguyên tắc
- Không triển khai tất cả tính năng trong một lần.
- Không tự ý mở rộng scope MVP.
- Ưu tiên vertical slice hoạt động đầu-cuối.
- Tách domain/business logic khỏi Unity MonoBehaviour.
- Tách nội dung học khỏi scene/UI.
- Dùng interfaces/adapters cho API, audio, speech, AI.
- Không hardcode API secrets.
- Không giả lập AI/speech scoring như thể đó là đánh giá chính xác.
- Không tạo nội dung tiếng Anh số lượng lớn nếu chưa có quy trình review.
- Mọi thay đổi schema phải có migration.
- Mọi endpoint phải có DTO validation và authorization.
- Viết test cho business logic quan trọng.
- Cập nhật README và tài liệu khi kiến trúc thay đổi.

## Coding conventions
- C# theo naming convention chuẩn: PascalCase public types/methods, camelCase local/private fields theo convention nhất quán.
- Tránh class quá lớn và singleton toàn cục không cần thiết.
- Dùng async/await có cancellation khi gọi network.
- Có loading, empty, error state.
- Không để network call chạy trực tiếp trong Update().
- Dùng ScriptableObject cho cấu hình tĩnh phù hợp; dữ liệu người dùng và nội dung động lấy từ API.
- Dùng dependency injection hoặc composition root rõ ràng.
- Không commit file build, secret, cache hoặc Library folder Unity.

## Mỗi task phải trả lời
- Đã thay đổi những file nào?
- Vì sao thay đổi?
- Cách chạy/test?
- Test nào đã chạy và kết quả?
- Rủi ro hoặc việc còn thiếu?

## Definition of Done
- Code compile.
- Test liên quan pass.
- Không để TODO giả làm chức năng hoàn chỉnh.
- Error states được xử lý.
- Tài liệu cập nhật.
- Không thay đổi ngoài scope khi chưa giải thích.
