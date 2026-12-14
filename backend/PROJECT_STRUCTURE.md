# Suggested NestJS Structure

src/
  main.ts
  app.module.ts
  common/
    decorators/
    filters/
    guards/
    interceptors/
    pipes/
    dto/
  config/
  database/
    migrations/
    seeds/
  modules/
    auth/
    users/
    learning-paths/
    courses/
    units/
    lessons/
    vocabulary/
    grammar/
    exercises/
    attempts/
    progress/
    review/
    quests/
    rewards/
    health/

## Module conventions
- Controller: HTTP boundary only.
- Service/use case: application orchestration.
- Entity/domain: business rules where useful.
- Repository: persistence abstraction when it adds value.
- DTO: request/response validation.
- Migration: versioned schema changes.
- Test: unit tests for rules, integration tests for endpoints.

Do not over-engineer every CRUD endpoint. Keep module boundaries clear and add abstractions when there is a concrete need.
