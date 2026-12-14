# Prompt 3 — Learning Vertical Slice

Triển khai một luồng học hoàn chỉnh:
NPC → Quest → Lesson → Word Match → Feedback → Reward → Progress.

Yêu cầu:
- Tạo lesson data mẫu A1 với chủ đề Daily Life.
- Có 8–12 vocabulary items đã cấu trúc.
- Có 3–5 câu hỏi Word Match.
- Có giải thích đúng/sai.
- Tách lesson content khỏi UI.
- Tạo interface repository để sau này lấy lesson từ NestJS.
- Có mock repository để chạy offline trong prototype.
- Lưu tiến độ local tạm thời, thiết kế để thay bằng API.
- Viết test cho answer validation và XP.
- Không tạo hàng trăm bài học; chỉ tạo dữ liệu mẫu đủ để kiểm chứng.

Đối chiếu `docs/01_PRD.md`, `docs/02_LEARNING_ARCHITECTURE.md` và `docs/03_GAME_DESIGN.md`.
