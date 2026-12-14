# API Contract — Initial proposal

Base URL: `/api/v1`

## Authentication
- `POST /auth/register`
- `POST /auth/login`
- `POST /auth/refresh`
- `POST /auth/logout`
- `GET /users/me`

## Learning
- `GET /learning-paths`
- `GET /courses?level=A1`
- `GET /courses/:courseId/units`
- `GET /lessons/:lessonId`
- `POST /lessons/:lessonId/start`
- `POST /exercises/:exerciseId/attempts`
- `POST /lessons/:lessonId/complete`

## Progress and review
- `GET /progress/overview`
- `GET /progress/skills`
- `GET /review/due`
- `POST /review/attempts`

## Game
- `GET /world/areas`
- `GET /quests/available`
- `POST /quests/:questId/accept`
- `POST /quests/:questId/progress`
- `POST /quests/:questId/claim`

## Example attempt request
```json
{
  "answer": {
    "selectedOptionId": "uuid"
  },
  "idempotencyKey": "client-generated-unique-value",
  "durationMs": 4200
}
```

## Example attempt response
```json
{
  "isCorrect": true,
  "feedback": "Correct. 'She' takes the verb form 'works' in the Present Simple.",
  "score": 1,
  "progress": {
    "masteryState": "learning",
    "nextReviewAt": "2026-12-16T10:00:00Z"
  },
  "rewards": {
    "xp": 10,
    "coins": 2
  }
}
```

## Rules
- Không trả answer key trong endpoint lấy lesson nếu client không cần.
- Attempt phải được xác thực và chống gửi lặp.
- Reward chỉ được ghi qua transaction server-side.
- Các endpoint cần auth phải kiểm tra quyền sở hữu resource.
- Dùng pagination và filter có giới hạn.
