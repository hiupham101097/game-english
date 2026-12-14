# Data Model — Logical schema

Đây là mô hình logic ban đầu. Codex cần chuyển thành migrations/entity phù hợp, không tạo tất cả bảng nếu MVP chưa dùng.

## Core
### users
- id UUID PK
- email unique nullable
- password_hash nullable (nếu dùng external auth thì không lưu)
- display_name
- created_at, updated_at

### user_profiles
- user_id UUID PK/FK
- native_language
- target_level (A1 default)
- daily_goal_minutes
- avatar_id nullable

### learning_paths
- id, title, description, status

### courses
- id, learning_path_id FK, title, cefr_level, sort_order

### units
- id, course_id FK, title, topic, sort_order

### lessons
- id, unit_id FK, title, objectives JSONB, estimated_minutes, sort_order, status

## Learning content
### vocabulary_items
- id, lemma, part_of_speech, cefr_level, difficulty, metadata JSONB

### vocabulary_meanings
- id, vocabulary_item_id FK, language_code, meaning, usage_note

### vocabulary_examples
- id, vocabulary_item_id FK, sentence, translation, audio_asset_id nullable

### phonetic_entries
- id, vocabulary_item_id FK, accent (US/UK), ipa, audio_asset_id nullable

### grammar_points
- id, title, cefr_level, explanation, form, usage_notes JSONB

### exercises
- id, lesson_id FK, type, prompt, explanation, skill, difficulty, payload JSONB

### exercise_options
- id, exercise_id FK, content, is_correct, sort_order
  Note: với nội dung production, cân nhắc tách answer key khỏi payload trả về client.

### audio_assets
- id, storage_key, language_code, accent, transcript, duration_ms, license_source

## User learning
### lesson_attempts
- id, user_id FK, lesson_id FK, started_at, completed_at, score

### question_attempts
- id, user_id FK, exercise_id FK, is_correct, response JSONB, answered_at, time_ms

### user_item_mastery
- id, user_id FK, item_type, item_id, mastery_state, correct_streak, last_seen_at, next_review_at

### review_events
- id, user_id FK, item_type, item_id, rating, interval_days, reviewed_at, next_review_at

### user_progress
- id, user_id FK, lesson_id FK, status, completion_percent, updated_at

## Game
### quests
- id, title, description, objective_type, objective_config JSONB, reward_config JSONB

### user_quests
- id, user_id FK, quest_id FK, status, progress JSONB, completed_at

### reward_transactions
- id, user_id FK, currency, amount, source_type, source_id, idempotency_key unique, created_at

### user_inventory
- id, user_id FK, item_code, quantity, acquired_at

## Design notes
- Dùng UUID cho ID public.
- Có created_at/updated_at phù hợp.
- Index các foreign key và truy vấn theo user_id/next_review_at.
- Dùng migrations; không chỉnh schema production thủ công.
- Không lưu `is_correct` trong dữ liệu client có thể chỉnh sửa; backend phải xác minh.
