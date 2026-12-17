# English Adventure World — Codex Project Pack

Bộ tài liệu khởi tạo dự án game học tiếng Anh. Tài liệu được viết để Codex có thể đọc, lập kế hoạch và triển khai từng module.

Điểm vào hiện tại là [hồ sơ nghiệm thu Phase 0](docs/09_PHASE_0_DISCOVERY.md), gồm luồng, wireframe, mục tiêu A1 và backlog đã xếp thứ tự.

## Nâng cấp theo Master Plan

- [Bảng rà soát bản Windows và cổng bàn giao](docs/10_MASTER_AUDIT.md)
- [Quy chuẩn học thuật và ma trận Pre-A1–C2](docs/11_ACADEMIC_STANDARD.md)

## Quyết định mặc định trong bộ tài liệu
- Game engine: **Unity 3D**
- Phong cách: **3D Cartoon Fantasy Adventure RPG**
- Backend: **NestJS**
- Database: **PostgreSQL**
- MVP: người học A1, mở rộng A2 trở lên sau khi MVP được kiểm chứng.
- Mục tiêu: học thông qua nhiệm vụ, khám phá, hội thoại và mini-game; không chỉ làm quiz có điểm thưởng.

Các lựa chọn về phong cách và công nghệ là giả định khởi đầu dựa trên định hướng đã trao đổi. Có thể thay đổi trước khi triển khai.

## Cấu trúc
- `docs/`: Product brief, PRD, learning design, gameplay, architecture, roadmap, data model, API, QA.
- `codex/`: hướng dẫn và prompt để Codex làm việc an toàn theo từng bước.
- `unity/`: đề xuất cấu trúc và quy ước kỹ thuật cho Unity.
- `backend/`: đề xuất cấu trúc và quy ước API cho NestJS.
- [Hướng dẫn chạy](../README.md) và project Unity nằm ở thư mục gốc. Skill nằm trong `skills/` và nguồn tham khảo cục bộ trong `SkillSources/`.

## Cách dùng với Codex
1. Giải nén thư mục.
2. Mở thư mục gốc của project bằng Codex.
3. Đọc `codex/AGENTS.md` và `docs/00_PRODUCT_BRIEF.md`.
4. Yêu cầu Codex lập kế hoạch trước, chưa sinh toàn bộ dự án cùng lúc.
5. Thực hiện lần lượt theo `docs/07_ROADMAP.md`, bắt đầu từ Phase 0 và Phase 1.
6. Sau mỗi phase: chạy test, cập nhật tài liệu, review thay đổi rồi mới tiếp tục.

## Nguyên tắc quan trọng
- Không tạo nội dung học thuật tùy tiện; mọi bài học phải có mục tiêu, cấp độ, đáp án và giải thích.
- Không dùng AI làm nguồn chân lý duy nhất cho đáp án ngữ pháp/phát âm.
- Không lưu API key trong Unity client.
- Không xây toàn bộ game 3D, AI, multiplayer và mọi cấp CEFR trong MVP.
- Dữ liệu bài học phải tách khỏi UI và gameplay để có thể cập nhật qua CMS/backend.
