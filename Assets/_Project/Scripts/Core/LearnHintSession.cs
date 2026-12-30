using RubiksCube.Core.Profile;

namespace RubiksCube.Core
{
    public sealed class LearnHintSession
    {
        public HintPreference? SessionOverride { get; set; }

        public bool ShouldShowHint(HintPreference settingsDefault, bool stepHasHint)
        {
            if (!stepHasHint) return false;

            var effective = SessionOverride ?? settingsDefault;
            return effective switch
            {
                HintPreference.Always => true,
                HintPreference.Never => false,
                HintPreference.Ask => SessionOverride == HintPreference.Always,
                _ => false
            };
        }
    }
}