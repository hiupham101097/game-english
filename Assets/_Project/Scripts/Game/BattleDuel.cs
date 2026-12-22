using System;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class BattleDuel
    {
        private readonly FoundationUi ui;
        private readonly AdventureTrial trial;
        private readonly AgeBand age;
        private readonly EnglishLevel level;
        private readonly Action leave;
        private readonly bool training;
        private readonly string rotationKey;
        private readonly LibraryLessonBank library;
        private readonly AgeReviewBank personal;
        private int hitPoints = 3;
        private int hits, healsUsed;
        private int rotation;
        private enum Guard { Ready, Raised, Spent }
        private Guard guard;
        private readonly string checkpointKey;

        [Serializable]
        private sealed class Checkpoint
        {
            public int life, wards, deck, heals;
            public Guard guard;
            public int version;
        }

        private void Restore()
        {
            if (!LearnerPrefs.HasKey(checkpointKey)) return;
            Checkpoint state = null;
            try { state = JsonUtility.FromJson<Checkpoint>(LearnerPrefs.GetString(checkpointKey)); }
            catch (ArgumentException) { }
            if (state == null || state.version != 1 || state.life < 0 || state.life > 3 ||
                state.heals < 0 || state.heals > 3 || state.wards < 0 || state.wards > 1 || !Enum.IsDefined(typeof(Guard), state.guard) ||
                (training ? state.deck != rotation : state.wards != trial.BrokenWards))
            {
                ClearCheckpoint();
                return;
            }
            healsUsed = state.heals;
            hits = state.wards;
            hitPoints = state.life;
            guard = state.guard;
        }

        private void SaveTurn()
        {
            var state = new Checkpoint { version = 1, heals = healsUsed, life = hitPoints, wards = hits, deck = rotation, guard = guard };
            LearnerPrefs.SetString(checkpointKey, JsonUtility.ToJson(state));
            LearnerPrefs.Save();
        }

        private void ClearCheckpoint()
        {
            LearnerPrefs.DeleteKey(checkpointKey);
            LearnerPrefs.Save();
        }

        private void RaiseGuard()
        {
            if (guard != Guard.Ready) return;
            guard = Guard.Raised;
            SaveTurn();
        }

        internal BattleDuel(FoundationUi ui, AdventureTrial trial, PlacementProfile profile, Action leave)
        {
            this.ui = ui;
            this.trial = trial;
            this.leave = leave;
            age = profile.Age;
            level = profile.Level;
            training = trial.Cleared;
            hits = training ? 0 : trial.BrokenWards;
            rotationKey = $"EnglishAdventure.Duel.v1.{age}.{level}";
            rotation = Mathf.Clamp(LearnerPrefs.GetInt(rotationKey), 0, 2);
            checkpointKey = (training ? rotationKey : trial.Key) + ".turn";
            Restore();
            if (training)
            {
                library = LibraryLessonBank.Load();
                personal = AgeReviewBank.Load();
            }
        }

        internal void Show()
        {
            if (hitPoints == 0)
            {
                ui.ShowPracticeFeedback("Hết máu", training ? "Đấu lại từ lượt Nghe." :
                    hits == 1 ? "Bạn đã phá một lớp khiên. Đấu lại từ lớp cuối." : "Đấu lại để phá hai lớp khiên.",
                    "Đấu lại", Restart, "Rút lui", leave);
                return;
            }
            bool listen = training && hits == 0;
            var skill = listen ? PracticeSkill.Listening : PracticeSkill.Reading;
            var question = trial.Question;
            string passage = question?.transcript;
            bool fromAgeReview = false;
            if (training)
            {
                var extra = rotation == 0 ? personal?.Find(age, level.ToString(), skill) : null;
                fromAgeReview = extra != null;
                var fallback = rotation == 2 ? library?.continuations[(int)level] : library?.lessons[(int)level];
                question = listen ? extra?.listening ?? fallback?.listening : extra?.reading ?? fallback?.reading;
                passage = extra?.passage ?? fallback?.passage;
            }
            if (question == null || (listen && Resources.Load<AudioClip>("LearningAudio/" + question.audio) == null))
            {
                ui.ShowPracticeFeedback("Chưa tải được bài luyện", "Hãy thử lại sau.", "Rút lui", leave, null, null);
                return;
            }

            string heading = training ? $"Đấu luyện · {level} · {(listen ? "Nghe" : "Đọc")}" : $"Giáp Cổ · Khiên {hits + 1}/2";
            bool resolved = false;
            int remaining = GuardianQuest.Badges(level) - healsUsed;
            void Heal()
            {
                if (resolved || hitPoints >= 3 || remaining <= 0) return;
                resolved = true;
                healsUsed++;
                hitPoints++;
                SaveTurn();
                Show();
            }
            ui.ShowBattleTurn(heading, hitPoints, 2 - hits, question, listen ? null : passage,
                guard == Guard.Ready ? RaiseGuard : (Action)null, guard == Guard.Raised,
                remaining, Heal, choice =>
                {
                    if (resolved) return;
                    resolved = true;
                    bool correct = training ? question.options[choice] == question.answer : trial.Answer(question, choice);
                    bool blocked = !correct && guard == Guard.Raised;
                    if (guard == Guard.Raised) guard = Guard.Spent;
                    if (correct) hits++;
                    else
                    {
                        if (!blocked) hitPoints--;
                        if (training) new SkillReview(age, level.ToString(), skill).Mistake(rotation != 2, fromAgeReview);
                    }
                    bool won = hits == 2;
                    bool lost = hitPoints == 0;
                    if (won)
                    {
                        if (training) LearnerPrefs.SetInt(rotationKey, (rotation + 1) % 3);
                        ClearCheckpoint();
                    }
                    else SaveTurn();

                    string title = won ? "Chiến thắng" : lost ? "Hết máu" : correct ? "Đã phá một lớp khiên" :
                        blocked ? "Đã đỡ đòn" : "Giáp Cổ phản công";
                    string note = training ? question.optionNotes?[choice] ?? question.explanation :
                        AdventureQuestions.BattleNotes[(int)level * 2 + (correct ? hits - 1 : hits)];
                    string body = (correct ? "Bạn chọn · " : "Bạn chọn sai · ") + question.options[choice] + "\n\n" + note;
                    if (!correct) body += "\n\nĐáp án · " + question.answer;
                    if (listen) body += "\n\nLời nghe · " + question.transcript;
                    string next = won ? "Tiếp tục đi" : lost ? "Đấu lại" : correct ? "Tiếp tục" : "Thử lại";
                    ui.ShowBattleResult(title, hitPoints, 2 - hits, correct, blocked, body, next,
                        won ? leave : lost ? Restart : Show, won ? null : leave);
                }, leave);
        }

        private void Restart()
        {
            hitPoints = 3;
            healsUsed = 0;
            hits = training ? 0 : trial.BrokenWards;
            guard = Guard.Ready;
            SaveTurn();
            Show();
        }
    }
}
