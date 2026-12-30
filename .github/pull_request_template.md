## Summary

Greenfield **3×3 Cube Trainer** (Unity 6000.6.7f1, URP, UI Toolkit) on branch `3x3-cube-trainer`, implementing the agreed v1 product contract: offline core, bundled algorithm catalog, Playground/Learn domain layer, onboarding → Hub shell, Sources/NOTICE, and HTTPS allowlist (no analytics, no “Rubik’s” in marketing copy).

**Confirmed verdict:** User interview complete; authoritative scope unchanged. **Architect design:** **Agreed** — locked assembly map (`RubiksCube.Core` without `UnityEngine`, Data/Runtime/UI/Editor), chair defaults P1–P13 / S1–S15 / R1–R18 where they do not expand scope.

This PR lands the **implementation slice** (Core + data + Editor importer + Runtime controllers + UI shell + CI/release greps). It is **not** a release candidate: integrated Learn/Playground UX and full AC 1–28 certification remain open per Reviewer carve-out and QA dual record.

## Changes

| Layer | Files / behavior |
|--------|------------------|
| **Core** (`RubiksCube.Core`) | Cubie engine, `WcaMoveParser`, `ScrambleGenerator` (≥20 QT, 180°=2, no same-face consecutive), `CubeSession` (`MaxHistory = 1000`), `TutorialRunner` (strict WCA step match, `setupFromSolved`, skip), `AllowedUrlPolicy` SSOT, profile/hint models |
| **Tests** | 21 EditMode tests mirrored under `dotnet/`; `Scripts/ci/run-core-tests.sh` |
| **Data** | DTOs, `AlgorithmCatalogAsset` / entries, `catalog.bundle.json` (`catalog_version: 1`), LBL + named algs + sample OLL/PLL + phase labels |
| **Editor** | `AlgorithmJsonImporter`, `CatalogValidator`, importer EditMode tests (bundled URL allowlist) |
| **Runtime** | `JsonUserProfileStore` (`profile.json`, atomic write, corrupt → load fail), `AllowedUrlOpener`, `SolveTimer` (`mm:ss.cs`), `PlaygroundController` / `LearnController`, input gate, orbit camera stub, catalog load |
| **UI** | `AppUiController` shell (onboarding, hub, playground, learn list, settings, NOTICE), `AppEntry` auto-bootstrap, English `UiStrings` |
| **Compliance** | Root `NOTICE`, privacy URL via allowlist, `Scripts/ci/check-release-gates.sh` (R3/R14) |
| **CI** | `.github/workflows/mobile-ci.yml` — core tests + release greps |

**Intentionally thin / integration gaps (documented, not fixed in this PR):** full 3D cubies, face-drag, notation bar, keyboard shortcuts, snap views; placeholder `App.unity`; default `AppEntry` without scene-wired catalog; `LearnRunner` not in `Render()`; goals hard-coded on onboarding; `CatalogFilter` unused; `CubePresenter.AnimateMove` early `onComplete` while `_animating`; Playground gated-input → `HistoryCapReached` semantics.

## Results

Checks that ran in this session (not run = not pass):

| Check | Result | Evidence |
|--------|--------|----------|
| `bash Scripts/ci/run-core-tests.sh` | **Pass** | `Passed! Failed: 0, Passed: 21, Skipped: 0, Total: 21` (RubiksCube.Core.Tests.DotNet, net8.0) |
| `bash Scripts/ci/check-release-gates.sh` | **Pass** | `R14 trademark grep`, `R3 analytics deny list`, `Release gate greps passed.` |
| Unity EditMode (full assemblies) | **Not run** | Includes `JsonUserProfileStoreTests`, `SolveTimerTests`, `Bundled_AttributionUrls_AreAllowlisted` (R1) |
| Unity PlayMode / device E2E | **Not run** | |
| Airplane-mode soak | **Not run** | |
| Integrated Learn/Playground/timer/nav | **Fail / not passed** | Static gaps + Reviewer carve-out (see QA) |

## Review

| Scope | Outcome |
|--------|---------|
| Architecture, `RubiksCube.Core`, offline security controls, maintainability **structure** | **Pass** — advance Reviewer for these scopes |
| Learn + Playground **runtime** vs v1 contract | **Open** — not Reviewer-complete / not release-correct until fixed or descoped |

**Open integration items (blocking shippable Learn/Playground sign-off):**

1. **AC 17–18** — Input not blocked during user-turn animation; `CubePresenter.AnimateMove` may call `onComplete` immediately while `_animating`.
2. **AC 2 / 5** — Onboarding persists all goals regardless of UI; `CatalogFilter` unused — hub/Learn do not honor stored goals.
3. **AC 7–8** — `AppEntry` / `AppBootstrap` default path leaves catalog unloaded (`Load(null)` → empty Learn without Editor/scene wiring).
4. **Hygiene** — `PlaygroundController` returns `SessionApplyResult.HistoryCapReached` when input is gated or scramble is active.

**Submit binding:** **R1**, **R3**, **R14** at store submit; external navigation only via `IAllowedUrlOpener` / `AllowedUrlPolicy`.

**Non-blocking notes:** empty `expectedNotation` steps may auto-complete; optional OpenURL/WebView grep in R1; Editor bundled URL test vs pre-built asset path honesty; monolithic `AppUiController` acceptable for slice; CI labeled Core-via-dotnet until Unity EditMode on release path.

**No blocking dissent** on scoped Reviewer motion (unanimous AGREE with Learn/Playground carve-out).

## QA

**QA step complete; product sign-off blocked.** Fail-closed dual record.

**AC matrix:** **9 pass · 13 partial/fail · 6 not run** (of 28). Checks not executed are **not** a pass.

| Record | Scope |
|--------|--------|
| **Evidenced** | Headless Core 21/21 (this session); partial release gates R3/R14 (this session); code walks (onboarding/settings/NOTICE, URL policy, tutorial strict-match, timer format, corrupt-profile path) |
| **Not passed** | Unity EditMode/PlayMode, manual E2E, airplane mode, integrated Learn/Playground/timer/navigation, catalog on default `AppEntry` bootstrap |

**Lift-the-block (QA-G1–G7):** all **open** — fix carve-out ACs, run/walk every NOT RUN AC with artifacts, keep dotnet Core green after integration, extend release greps + R1 EditMode URL scan, exploratory + regression matrices, reconcile AC 1–28 to pass or documented waiver.

## Release recommendation

**Not ready** — do **not** submit to stores or treat this tree as a release candidate.

Architecture and headless Core support **continuing implementation**; v1 product contract (AC 1–28) is **not** met. No mobile, desktop, or store QA/release sign-off on this build.

Revisit **ready** only after QA-G1–G7 (or explicit product waivers) and submit gates **R1**, **R3**, **R14** (plus **R2**, **R11**, **R4** as applicable) with **fresh** evidence.

## How to test

```bash
# Headless Core (required; expect 21/21)
bash Scripts/ci/run-core-tests.sh

# Release greps (R3 analytics deny, R14 trademark)
bash Scripts/ci/check-release-gates.sh
```

**Unity 6000.6.7f1 (follow-up, not run in CI for this PR):**

1. Open project; resolve packages (URP, Input System).
2. **RubiksCube → Import Algorithm Catalog**; assign `AlgorithmCatalog.asset` on bootstrap.
3. Run EditMode: `RubiksCube.Core.Tests`, `RubiksCube.Editor.Tests`, `RubiksCube.Runtime.Tests`.