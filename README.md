# WayGuide

Offline, Android-first 3D indoor navigation for SWE488, Near East University.
The first supported building will be Eğitim Sarayı. The owner supplies the campus
and floor models separately. Development targets: prototype December 10, 2026;
feature freeze December 12; submission preparation December 13; deadline December 14.

## Current scope

Milestone 2 adds offline indoor routing to the editable campus and building explorer: per-floor NavMeshes, multiple entrances, stairs/elevator routing, confirmed endpoints and floor-local route styles. Full directory/search, final settings/localization and real models remain planned.
See [development log](Docs/DevelopmentLog.md) for actual verification status.

## Environment and setup

- Unity **6000.6.12f1** (revision `ab2f669eaf9f`), C#, URP 17.6.0.
- Android is the intended platform; Windows is the desktop development/test platform.
- Install the matching Editor and Android Build Support with SDK, NDK and OpenJDK via Unity Hub.
- Install Git LFS before cloning, then run `git lfs pull` for tracked binary assets.
- Open this repository root as the Unity project. Allow package resolution and asset import.
- Open `Assets/WayGuide/Scenes/Bootstrap.unity`, then enter Play Mode.
- Bootstrap remains loaded and Campus opens additively. Drag to pan, scroll to zoom,
  tap Eğitim Sarayı to enter its three-floor prototype, or Library to see an unavailable
  message. In overview, drag vertically and tap floor geometry/name; use the floor selector,
  All floors and Campus controls to switch views. Touch uses drag and pinch (no overview pinch).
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
`ExplorationSetup.ImportAndCreate` is also a one-time authoring tool, not a runtime generator.
Read IntegrationGuide.md to replace geometry or add floors/buildings through the Inspector.
Verified milestone commits are authorized to push to the configured main branch; never force-push.

M2 adds offline indoor routing: choose a floor, Set start (corridor or known room), Confirm,
choose Destination and Confirm, then press Navigate. Cross-floor routes support stairs or
elevator preference with explicit stairs fallback. Routes persist across floor/overview views
and clear on endpoint changes or campus return. See Docs/IntegrationGuide.md for saved NavMesh,
room and connector configuration, and Docs/Testing.md for 29 EditMode / 18 PlayMode results,
manual checks and Honor X8a development APK instructions. M3 adds offline directory search. See Docs/ConfigurationGuide.md for authoring.


M2.1 adds individual-floor horizontal orbit: right-button drag on desktop, two-finger twist on
touch (simultaneous with pinch). Campus and overview remain fixed-orientation. Wheel zoom now
uses normalized input correctly. To tune it, open Campus or Building_Prototype, select Main
Camera, then Map Camera > Zoom > Mouse Wheel Zoom Sensitivity (0.18).
See [Code Guide](Docs/CodeGuide.md) for implementation/presentation preparation and
[Configuration Guide](Docs/ConfigurationGuide.md) for exact settings and rebake requirements.
Physical mouse feel and Android touch remain manual checks; see [Testing](Docs/Testing.md).
