using System;

namespace EnglishAdventure.Presentation
{
    internal enum AgeBand { Child, Teen, Adult, PreferNotToSay }
    internal enum LearningGoal { Daily, School, Travel, Work }
    internal enum PlacementSkill { Vocabulary, Grammar, Reading }
    internal enum EnglishLevel { A1, A2, B1, B2, C1, C2 }

    internal sealed class PlacementProfile
    {
        public readonly AgeBand Age;
        public readonly LearningGoal Goal;
        public readonly int Vocabulary;
        public readonly int Grammar;
        public readonly int Reading;
        public readonly EnglishLevel Level;
        public readonly bool FromCheck;
        internal readonly EnglishLevel TestedBand;
        internal readonly PlacementMark[] Marks;
        internal readonly bool StartWithBasics;

        public PlacementProfile(AgeBand age, LearningGoal goal, int vocabulary, int grammar, int reading,
            EnglishLevel level = EnglishLevel.A1, bool fromCheck = true,
            EnglishLevel testedBand = EnglishLevel.A1, PlacementMark[] marks = null, bool startWithBasics = false)
        {
            Age = age;
            Goal = age == AgeBand.Child && goal == LearningGoal.Work ? LearningGoal.Daily : goal;
            Vocabulary = vocabulary;
            Grammar = grammar;
            Reading = reading;
            Level = level;
            FromCheck = fromCheck;
            TestedBand = testedBand;
            Marks = marks;
            StartWithBasics = startWithBasics;
        }

        public int Total => Vocabulary + Grammar + Reading;
        public string StartingPoint => (FromCheck ? "Gợi ý bắt đầu ở " : "Bắt đầu ở ") +
            (StartWithBasics ? "Pre-A1" : Level.ToString());

        public PlacementSkill Focus
        {
            get
            {
                if (Vocabulary <= Grammar && Vocabulary <= Reading) return PlacementSkill.Vocabulary;
                return Grammar <= Reading ? PlacementSkill.Grammar : PlacementSkill.Reading;
            }
        }

    }
}
