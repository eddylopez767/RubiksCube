using System;
using System.IO;
using RubiksCube.Core.Profile;
using UnityEngine;

namespace RubiksCube.Runtime.Persistence
{
    public sealed class JsonUserProfileStore : IUserProfileStore
    {
        private readonly string _path;

        public JsonUserProfileStore(string filePath = null)
        {
            _path = filePath ?? Path.Combine(Application.persistentDataPath, "profile.json");
        }

        public string FilePath => _path;

        public bool TryLoad(out UserProfile profile)
        {
            profile = null;
            try
            {
                if (!File.Exists(_path)) return false;
                var json = File.ReadAllText(_path);
                if (string.IsNullOrWhiteSpace(json)) return false;
                profile = JsonUtility.FromJson<UserProfile>(json);
                return profile != null;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Profile load failed: {ex.Message}");
                profile = null;
                return false;
            }
        }

        public void Save(UserProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            profile.SchemaVersion = UserProfile.CurrentVersion;
            var dir = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var json = JsonUtility.ToJson(profile, true);
            var temp = _path + ".tmp";
            File.WriteAllText(temp, json);
            if (File.Exists(_path))
            {
                File.Delete(_path);
            }

            File.Move(temp, _path);
        }

        public void ClearAll()
        {
            if (File.Exists(_path)) File.Delete(_path);
            var tmp = _path + ".tmp";
            if (File.Exists(tmp)) File.Delete(tmp);
        }

        public void ResetOnboarding()
        {
            if (!TryLoad(out var profile) || profile == null)
            {
                profile = new UserProfile();
            }

            profile.OnboardingComplete = false;
            Save(profile);
        }
    }
}