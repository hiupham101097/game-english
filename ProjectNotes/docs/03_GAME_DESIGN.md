# Game Design Document (GDD) — MVP

## 1. Fantasy
Người chơi là một nhà thám hiểm đến Starter Village. Ngôi làng đang mất đi các “Knowledge Crystals”; người chơi giúp cư dân khôi phục chúng bằng cách học và sử dụng tiếng Anh.

## 2. Core loop
Lần đầu: Thiết lập lộ trình → Xem gợi ý → Menu chính → Bắt đầu chơi.

Trong làng: Explore → Talk to NPC → Accept Quest → Learn → Play Challenge → Get Feedback → Earn Reward → Unlock next activity. Bản thử Phase 2 dùng Mira và một bài mẫu để kiểm chứng phần khám phá, luyện tập, phản hồi và lưu tiến độ.

## 3. World
Bản Windows dùng bản đồ 2D nhìn từ trên xuống. Đường lát đá từ lối vào nối với quảng trường làng. Mira ở giữa, thư viện ở phía trái và sổ từ vựng ở phía phải. Người chơi đi đến mỗi điểm để mở nội dung tương ứng.

Phía nam quảng trường có đường tới Vườn học. Vườn có lối quay lại ở phía bắc, một khoảng lát đá liền nhau, điểm luyện nói cạnh giàn hoa và điểm luyện viết phía hồ. Chân nhân vật được neo sát nền, trạng thái bước đổi theo quãng đường và dùng góc trước hoặc sau.

Rừng ở phía nam Vườn học, nối tiếp qua Hầm ngục rồi Chiến trường. Rừng có hai lối đi quanh một cụm cây và suối. Người chơi bấm tên địa điểm tiếng Việt để đi theo lối mòn và tương tác, hoặc tự di chuyển và nhấn E khi đến gần. Biển tiếng Anh chỉ đường qua vòm đá hoặc cầu gỗ theo cấp người chơi và có bản dịch tùy chọn. Chọn nhầm hiện gợi ý ngay trên bản đồ. Lối đúng lưu dấu đường. Hoàn thành câu đọc với Quái Rêu nâng song sắt ở cổng bắc. Bản đồ Rừng được dựng bằng ImageGen theo phong cách minh họa 2D của dự án.

Hầm ngục có ba hành lang đá bắc qua vực, nối sảnh dưới với sảnh trên. Mỗi hành lang có cửa song sắt và một mốc nhận diện gồm tinh thể xanh, đuốc hoặc cột đá đỏ. Người chơi nghe chỉ dẫn ở Đá vọng âm, đi đến cửa phù hợp và thử mở. Qua cửa, người chơi nghe mật lệnh tại Vệ Binh Đá và chọn hai biểu tượng đúng thứ tự để nâng song sắt cổng bắc. Hai đoạn nghe thay đổi theo cấp A1–C2, lưu sau mỗi khóa. Bản đồ ImageGen dựa theo phong cách minh họa 2D của dự án, dùng đá tím, vực nước, mộ đá và đuốc.

Giáp Cổ tuần tra ở Chiến trường. Mỗi câu đọc đúng phá một lớp khiên và lưu tiến độ. Từ mỗi khu đều có thể quay về Vườn học bằng **Về vườn**.
- Village Square: hub.
- Learning Library: bài mẫu nghe, nói, đọc và viết theo sáu cấp A1–C2.
- Grammar Workshop: grammar.
- Sound Studio: listening/pronunciation.
- Quest Board: nhiệm vụ hằng ngày.

## 4. NPC
- Mira: hướng dẫn trong làng và bài luyện đầu tiên sau khi người chơi hoàn tất thiết lập lộ trình.
- Theo: grammar.
- Pip: listening.
- Shopkeeper: reward/cosmetics.
NPC MVP dùng dialogue tree viết sẵn; chưa cần AI realtime.

## 5. Mini-games
### Word Match
- Hiển thị từ và 3–4 lựa chọn hình/meaning/audio.
- Người chơi chọn cặp phù hợp.
- Có feedback tức thời và giải thích.
- Chấm điểm dựa trên độ chính xác; tốc độ chỉ là yếu tố phụ.

### Sentence Builder
- Hiển thị các word tiles bị xáo trộn.
- Người chơi sắp xếp thành câu.
- Hỗ trợ kiểm tra, reset và hint.
- Backend/learning module xác định đáp án; game chỉ trình bày tương tác.

## 6. Progression
- XP: phản ánh hoạt động hoàn thành.
- Level: tiến trình game.
- Coins: tiền tệ ảo chỉ dùng cosmetic trong MVP.
- Quest: mục tiêu học tập cụ thể.
- Streak: số ngày học, không phạt nặng khi đứt chuỗi.
- Achievement: thành tựu theo kỹ năng và thói quen.

## 7. Reward design
- Thưởng cho hoàn thành và nỗ lực, không chỉ tốc độ.
- Không khuyến khích spam câu dễ để farm XP.
- Giới hạn phần thưởng có thể cấu hình server-side.
- Không dùng cơ chế loot box trả phí trong MVP.

## 8. UX
- Session 5–15 phút.
- Có nút pause/exit.
- Có thể tắt nhạc/âm thanh nền.
- Nội dung học luôn rõ ràng hơn hiệu ứng.
- Feedback đúng/sai không làm người mới xấu hổ.
