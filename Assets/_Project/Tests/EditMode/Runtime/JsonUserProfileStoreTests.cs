using System.IO;
using NUnit.Framework;
using RubiksCube.Core.Profile;
using RubiksCube.Runtime.Persistence;

namespace RubiksCube.Runtime.Tests
{
    public sealed class JsonUserProfileStoreTests
    {
        [Test]
        public void CorruptProfile_FailsLoad()
        {
            var path = Path.Combine(Path.GetTempPath(), "rubiks-profile-corrupt.json");
            File.WriteAllText(path, "{ not json");
            var store = new JsonUserProfileStore(path);
            Assert.IsFalse(store.TryLoad(out _));
        }

        [Test]
        public void SaveAndLoad_PersistsOnboardingAndHints()
        {
            var path = Path.Combine(Path.GetTempPath(), "rubiks-profile-ok.json");
            if (File.Exists(path)) File.Delete(path);
            var store = new JsonUserProfileStore(path);
            var profile = new UserProfile
            {
                OnboardingComplete = true,
                Skill = SkillLevel.Casual,
                Goals = GoalFlags.LearnSolve | GoalFlags.PracticeScrambles,
                DefaultHint = HintPreference.Never
            };
            store.Save(profile);
            Assert.IsTrue(store.TryLoad(out var loaded));
            Assert.IsTrue(loaded.OnboardingComplete);
            Assert.AreEqual(HintPreference.Never, loaded.DefaultHint);
        }
    }
}