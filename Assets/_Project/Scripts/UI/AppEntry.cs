using RubiksCube.Runtime.Cube;
using UnityEngine;
using UnityEngine.UIElements;

namespace RubiksCube.UI
{
    public static class AppEntry
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureBootstrap()
        {
            if (Object.FindAnyObjectByType<AppBootstrap>() != null) return;

            var root = new GameObject("3x3CubeTrainer.App");
            Object.DontDestroyOnLoad(root);
            root.AddComponent<UIDocument>();
            root.AddComponent<CubePresenter>();
            root.AddComponent<CubeInputGate>();
            root.AddComponent<AppBootstrap>();
        }
    }
}