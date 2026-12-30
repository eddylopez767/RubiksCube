using System;

namespace RubiksCube.Core.Profile
{
    public enum SkillLevel
    {
        Beginner,
        Casual,
        Speedcuber
    }

    [Flags]
    public enum GoalFlags
    {
        None = 0,
        LearnSolve = 1 << 0,
        LearnAlgorithms = 1 << 1,
        PracticeScrambles = 1 << 2
    }

    public enum HintPreference
    {
        Always,
        Never,
        Ask
    }

    [Serializable]
    public sealed class UserProfile
    {
        public const int CurrentVersion = 1;

        public int SchemaVersion = CurrentVersion;
        public bool OnboardingComplete;
        public SkillLevel Skill = SkillLevel.Beginner;
        public GoalFlags Goals = GoalFlags.None;
        public HintPreference DefaultHint = HintPreference.Ask;
        public string LastAlgorithmId;
    }
}