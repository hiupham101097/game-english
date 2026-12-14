# Technical Architecture

## 1. Tổng quan
Unity Client (C#) ↔ NestJS API ↔ PostgreSQL.
Audio/image assets đặt trên object storage/CDN. AI và speech provider được gọi qua backend adapter, không gọi bằng secret nhúng trong client.

## 2. Unity client layers
- Presentation: scenes, UI, view controllers, UI Toolkit/uGUI.
- Gameplay: player controller, camera, interaction, quest presentation.
- Application: use cases, orchestration, state.
- Domain: lesson, question, answer, progression rules (pure C#).
- Infrastructure: API client, local cache, audio, analytics.
- Bootstrap: dependency registration and scene startup.

Không để business rules quan trọng nằm trực tiếp trong MonoBehaviour. MonoBehaviour nên tập trung vào vòng đời Unity và presentation.

## 3. Backend modules
- AuthModule
- UsersModule
- LearningPathsModule
- CoursesModule
- LessonsModule
- VocabularyModule
- GrammarModule
- ExercisesModule
- AttemptsModule
- ProgressModule
- ReviewModule
- RewardsModule
- AdminContentModule
- SpeechModule (later)
- AiTutorModule (later)

## 4. Data flow
1. Unity yêu cầu danh sách lesson.
2. API xác thực token và trả DTO versioned.
3. Client cache nội dung lesson.
4. Client hiển thị activity.
5. Client gửi attempt; backend validate answer/scoring.
6. Backend cập nhật progress/review schedule/reward.
7. Client nhận summary và render feedback.

## 5. Offline
MVP có thể cache lesson đã tải và lưu attempt tạm thời vào local queue. Khi online, đồng bộ theo idempotency key. Xác định rõ conflict strategy; không tự cộng reward lặp lại.

## 6. Security
- HTTPS.
- Access token ngắn hạn và refresh token an toàn.
- Không nhúng API key của AI/speech trong client.
- Validate input ở backend.
- Rate limit các endpoint nhạy cảm.
- Server-authoritative reward/progression.
- Không lưu audio ghi âm nếu không có mục đích và consent rõ ràng.
- Tối thiểu hóa dữ liệu cá nhân.

## 7. API conventions
- Prefix `/api/v1`.
- JSON camelCase.
- DTO validation.
- Pagination cho danh sách.
- Error format thống nhất: code, message, details, traceId.
- OpenAPI/Swagger.
