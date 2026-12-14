# Game Design Document (GDD) — MVP

## 1. Fantasy
Người chơi là một nhà thám hiểm đến Starter Village. Ngôi làng đang mất đi các “Knowledge Crystals”; người chơi giúp cư dân khôi phục chúng bằng cách học và sử dụng tiếng Anh.

## 2. Core loop
Lần đầu: Thiết lập lộ trình → Xem gợi ý → Menu chính → Bắt đầu chơi.

Trong làng: Explore → Talk to NPC → Accept Quest → Learn → Play Challenge → Get Feedback → Earn Reward → Unlock next activity. Bản thử Phase 2 dùng Mira và một bài mẫu để kiểm chứng phần khám phá, luyện tập, phản hồi và lưu tiến độ.

## 3. World
MVP chỉ có một khu vực nhỏ: Starter Village.
- Village Square: hub.
- Learning Library: vocabulary/reading.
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
