# WayGuide

Offline, Android-first 3D indoor navigation for SWE488, Near East University.
The first supported building will be Eğitim Sarayı. The owner supplies the campus
and floor models separately. Development targets: prototype December 10, 2026;
feature freeze December 12; submission preparation December 13; deadline December 14.

## Current scope

Milestone 0 only: folders, assembly boundaries, approved packages, portrait project
configuration, three editable scenes, minimal startup, tests and documentation.
Navigation, camera controls, building selection, search, UI and real models are
**planned, not implemented**. See [development log](Docs/DevelopmentLog.md) for verification status.

## Environment and setup

- Unity **6000.6.12f1** (revision `ab2f669eaf9f`), C#, URP 17.6.0.
- Android is the intended platform; Windows is the desktop development/test platform.
- Install the matching Editor and Android Build Support with SDK, NDK and OpenJDK via Unity Hub.
- Install Git LFS before cloning, then run `git lfs pull` for tracked binary assets.
- Open this repository root as the Unity project. Allow package resolution and asset import.
- Open `Assets/WayGuide/Scenes/Bootstrap.unity`, then enter Play Mode.
- Expected M0 result: Bootstrap remains loaded and Campus opens additively. A blank
  light background is intentional; there is no campus model or application UI yet.
- Build Profiles uses the shared scene list, with Bootstrap first. Select Android for
  device development; Standalone Windows is available for desktop tests.
- Minimum Android API 26 is an inherited template setting, **not an approved minimum**.
  `com.wayguide.app` is provisional. No release signing is configured by M0.

The runtime is offline. Package installation requires development-time internet access.
Localization's required Addressables/JSON dependencies are owner-approved for offline
localization only; no remote-content or Addressables scene-loading framework is implemented.

## Source layout

Application assets live in `Assets/WayGuide`. Original template assets under
`Assets/Settings`, `Assets/Scenes` and `Assets/TutorialInfo` are preserved.
`WayGuide.Runtime` contains runtime code; `WayGuide.Editor` contains explicit setup
tools; separate EditMode and PlayMode test assemblies do not ship with the application.
Keep every Unity asset with its `.meta` file. Empty feature folders reserve structure,
not placeholder classes. Unity recreates empty folders from their tracked folder metadata.

## Documentation

- [AGENTS.md](AGENTS.md): permanent implementation and Git rules.
- [Requirements](Docs/Requirements.md): complete approved product requirements.
- [Architecture](Docs/Architecture.md): implemented foundation and planned systems.
- [Roadmap](Docs/DevelopmentRoadmap.md): M0–M7 and milestone boundaries.
- [Development log](Docs/DevelopmentLog.md): dated changes and actual outcomes.
- [Technical decisions](Docs/TechnicalDecisions.md): approved decisions and open questions.
- [Testing](Docs/Testing.md): reproducible commands, results and manual checks.
- [Integration guide](Docs/IntegrationGuide.md): intended model/POI/NavMesh workflow.
- [Project context](Docs/UnityProjectContext.md): initial inspection evidence.

Do not rerun `FoundationSetup.Create` on an authored project: it intentionally refuses
to overwrite existing foundation scenes. Open and edit the saved scenes normally.
No push to GitHub is part of milestone implementation.
