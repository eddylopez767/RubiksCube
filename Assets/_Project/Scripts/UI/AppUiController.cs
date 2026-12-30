using System;
using RubiksCube.Core.Net;
using RubiksCube.Core.Profile;
using RubiksCube.Data;
using RubiksCube.Runtime.App;
using RubiksCube.Runtime.Catalog;
using RubiksCube.Runtime.Modes;
using RubiksCube.Runtime.Net;
using RubiksCube.Runtime.Persistence;
using RubiksCube.Runtime.Time;
using UnityEngine.UIElements;

namespace RubiksCube.UI
{
    public sealed class AppUiController
    {
        private readonly VisualElement _root;
        private readonly ScreenNavigator _navigator;
        private readonly IUserProfileStore _profileStore;
        private readonly IAllowedUrlOpener _urlOpener;
        private readonly AlgorithmCatalog _catalog;
        private readonly PlaygroundController _playground;
        private readonly LearnController _learn;
        private readonly ISolveTimer _timer;
        private readonly AlgorithmCatalogAsset _catalogAsset;
        private UserProfile _profile;

        public AppUiController(
            VisualElement root,
            ScreenNavigator navigator,
            IUserProfileStore profileStore,
            IAllowedUrlOpener urlOpener,
            AlgorithmCatalog catalog,
            PlaygroundController playground,
            LearnController learn,
            ISolveTimer timer,
            AlgorithmCatalogAsset catalogAsset)
        {
            _root = root;
            _navigator = navigator;
            _profileStore = profileStore;
            _urlOpener = urlOpener;
            _catalog = catalog;
            _playground = playground;
            _learn = learn;
            _timer = timer;
            _catalogAsset = catalogAsset;

            if (!_profileStore.TryLoad(out _profile) || _profile == null)
            {
                _profile = new UserProfile();
            }

            BuildChrome();
        }

        public void OnScreenChanged(ScreenId screen) => Render(screen);

        private void BuildChrome()
        {
            _root.Clear();
            var title = new Label(UiStrings.ProductTitle) { name = "app-title" };
            title.AddToClassList("h1");
            _root.Add(title);
            _root.Add(new VisualElement { name = "screen-host" });
        }

        private VisualElement Host => _root.Q("screen-host");

        private void Render(ScreenId screen)
        {
            Host.Clear();
            switch (screen)
            {
                case ScreenId.Onboarding:
                    RenderOnboarding();
                    break;
                case ScreenId.Hub:
                    RenderHub();
                    break;
                case ScreenId.Playground:
                    RenderPlayground();
                    break;
                case ScreenId.LearnList:
                    RenderLearnList();
                    break;
                case ScreenId.Settings:
                    RenderSettings();
                    break;
                case ScreenId.Notice:
                    RenderNotice();
                    break;
            }
        }

        private void RenderOnboarding()
        {
            Host.Add(new Label(UiStrings.OnboardingTitle));
            var skill = new EnumField(SkillLevel.Beginner) { label = "Skill level" };
            Host.Add(skill);
            var btn = new Button(() =>
            {
                _profile.OnboardingComplete = true;
                _profile.Skill = (SkillLevel)skill.value;
                _profile.Goals = GoalFlags.LearnSolve | GoalFlags.LearnAlgorithms | GoalFlags.PracticeScrambles;
                _profileStore.Save(_profile);
                _navigator.ResetTo(ScreenId.Hub);
            }) { text = "Continue" };
            Host.Add(btn);
        }

        private void RenderHub()
        {
            Host.Add(new Label(UiStrings.HubTitle));
            Host.Add(NavButton("Playground", ScreenId.Playground));
            Host.Add(NavButton("Learn", ScreenId.LearnList));
            Host.Add(NavButton("Settings", ScreenId.Settings));
            Host.Add(NavButton("Sources / NOTICE", ScreenId.Notice));
            if (_catalogAsset != null)
            {
                Host.Add(new Label($"Catalog v{_catalogAsset.CatalogVersion}"));
            }
        }

        private void RenderPlayground()
        {
            _playground.Enter();
            Host.Add(new Label(UiStrings.PlaygroundTitle));
            Host.Add(new Label(_timer.FormatElapsed()) { name = "timer" });
            Host.Add(new Label(_playground.ScrambleNotation) { name = "scramble" });
            var undo = new Button(() => _playground.TryUndo(out _)) { text = "Undo" };
            Host.Add(undo);
            var skip = new Button(_playground.SkipScramble) { text = "Skip scramble" };
            Host.Add(skip);
            Host.Add(BackButton());
        }

        private void RenderLearnList()
        {
            Host.Add(new Label(UiStrings.LearnTitle));
            var load = _catalog.Load(_catalogAsset);
            if (!load.IsComplete)
            {
                Host.Add(new Label(UiStrings.PartialCatalogBanner));
            }

            foreach (var item in _catalog.List())
            {
                var id = item.Id;
                Host.Add(new Button(() =>
                {
                    if (_catalog.TryGet(id, out var def) && _learn.TryStart(def))
                    {
                        _navigator.Navigate(ScreenId.LearnRunner);
                        RenderLearnRunner(def.Title);
                    }
                }) { text = item.Title });
            }

            Host.Add(BackButton());
        }

        private void RenderLearnRunner(string title)
        {
            Host.Clear();
            Host.Add(new Label(title));
            Host.Add(new Button(() => _learn.SkipStep()) { text = "Skip step" });
            Host.Add(BackButton(ScreenId.LearnList));
        }

        private void RenderSettings()
        {
            Host.Add(new Label(UiStrings.SettingsTitle));
            Host.Add(new Button(() =>
            {
                _profileStore.ResetOnboarding();
                _navigator.ResetTo(ScreenId.Onboarding);
            }) { text = UiStrings.ResetOnboarding });
            Host.Add(new Button(() =>
            {
                if (AllowedUrlPolicy.TryValidate(AllowedUrlPolicy.PrivacyPolicyUrl, out var uri, out _))
                {
                    _urlOpener.TryOpenLearnMore(uri);
                }
            }) { text = UiStrings.PrivacyLearnMore });
            Host.Add(BackButton());
        }

        private void RenderNotice()
        {
            Host.Add(new Label(UiStrings.NoticeTitle));
            Host.Add(new Label("Independent 3×3 practice app. See repo NOTICE for attributions."));
            Host.Add(BackButton());
        }

        private Button NavButton(string text, ScreenId target) => new Button(() => _navigator.Navigate(target)) { text = text };

        private Button BackButton(ScreenId? fallback = null) =>
            new Button(() =>
            {
                if (!_navigator.TryGoBack(out _))
                {
                    _navigator.ResetTo(fallback ?? ScreenId.Hub);
                }
            }) { text = "Back" };
    }
}