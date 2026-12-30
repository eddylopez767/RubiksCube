using RubiksCube.Core.Profile;

namespace RubiksCube.Runtime.Persistence
{
    public interface IUserProfileStore
    {
        bool TryLoad(out UserProfile profile);
        void Save(UserProfile profile);
        void ClearAll();
        void ResetOnboarding();
    }
}