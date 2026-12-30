using RubiksCube.Data;
using RubiksCube.Runtime.App;
using RubiksCube.Runtime.Catalog;
using RubiksCube.Runtime.Cube;
using RubiksCube.Runtime.Modes;
using RubiksCube.Runtime.Net;
using RubiksCube.Runtime.Persistence;
using RubiksCube.Runtime.Time;
using UnityEngine;
using UnityEngine.UIElements;

namespace RubiksCube.UI
{
    public sealed class AppBootstrap : MonoBehaviour
    {
        [SerializeField] private UIDocument _uiDocument;
        [SerializeField] private AlgorithmCatalogAsset _catalogAsset;
        [SerializeField] private CubePresenter _cubePresenter;
        [SerializeField] private CubeInputGate _inputGate;

        private readonly ScreenNavigator _navigator = new ScreenNavigator();
        private AppUiController _ui;
        private ISolveTimer _timer;

        private void Awake()
        {
            var profileStore = new JsonUserProfileStore();
            var urlOpener = new AllowedUrlOpener();
            _timer = new SolveTimer();
            var catalog = new AlgorithmCatalog();
            catalog.Load(_catalogAsset);
            var playground = new PlaygroundController(_cubePresenter, _inputGate, _timer);
            var learn = new LearnController(_cubePresenter, _inputGate);
            _ui = new AppUiController(_uiDocument.rootVisualElement, _navigator, profileStore, urlOpener, catalog, playground, learn, _timer, _catalogAsset);
            _navigator.ScreenChanged += _ui.OnScreenChanged;

            if (profileStore.TryLoad(out var profile) && profile.OnboardingComplete)
            {
                _navigator.ResetTo(ScreenId.Hub);
            }
            else
            {
                _navigator.ResetTo(ScreenId.Onboarding);
            }

            Application.focusChanged += OnFocusChanged;
        }

        private void OnDestroy() => Application.focusChanged -= OnFocusChanged;

        private void OnFocusChanged(bool focused)
        {
            if (!focused) _timer.Pause();
            else if (_navigator.Current == ScreenId.Playground) _timer.Resume();
        }
    }
}