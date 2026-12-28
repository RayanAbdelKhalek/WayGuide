# Development log

## 2026-12-09 — M2: Indoor navigation and multi-floor routing

**Status: implementation and verification complete; commit/push recorded in the handoff.**
Owner approved M1 567d228 and authorized M2 only plus permanent automatic pushes of verified
milestone commits to configured main. AGENTS/roadmap/decisions updated; historical no-push
records are superseded. No M3 implementation, package upgrade, signing or distribution.

Initial inspection covered M0/M1 docs, saved floor geometry/doorways, fixed roots, pointer
and camera APIs, SceneFlow and all existing tests. AI Navigation 2.0.17 already installed.
Preserved existing Android compression and Unity Version Control changes outside M2.
The approved M1 commit remains the restore point; no working systems were replaced.

Implemented unique per-floor query agent types, saved baked data and invisible editable
corridor/public-hall geometry; fifteen stable physical room bindings, multiple doorways,
two explicit staircase systems and a multi-stop elevator. Added complete-path queries,
cached weighted graph construction, deterministic Dijkstra, all-entrance endpoint evaluation,
preference filtering/fallback, explicit confirmation/Navigate session lifecycle and error handling.
Added pending marker dragging with input capture, destination highlighting, saved Canvas
controls, pooled floor-local route/marker visualization and solid/dash/arrow shader styles.
Appearance preferences persist locally; navigation sessions end with the building scene.

Verification: 29 EditMode and 18 PlayMode passed, zero failed/skipped. All M0/M1 tests retained.
Actual NavMesh isolation was proven with overlapping fixed roots and one mesh removed.
Public hall connectivity, native partial-path rejection, complete-route entrance selection,
elevator fallback, missing/invalid connector configurations, cache reuse, presentation movement,
marker drag camera exclusion and campus cleanup passed. Final 720×1280 captures reviewed;
selector moved out of the central floor view and connector/marker legend added. No final
WayGuide compiler warnings/errors or shader errors. Exact logs and earlier failures are in
Testing.md; no claims of physical Android performance or successful APK build.

Baked NavMeshData is binary despite Force Text. Added a narrow .gitattributes binary rule
for Data/Navigation/*.asset to prevent newline conversion; other .asset rules remain intact.
No source-generated libraries, captures, logs, build outputs or credentials are committed.
All static UI/geometry remains saved and editable. IntegrationGuide covers replacement,
baking, rooms, connectors, fourth-floor/no-elevator configuration and disconnected regions.
Testing includes development APK and Honor X8a installation/offline smoke instructions.

Limitations: placeholder metre-scale geometry and physical costs need real-model calibration;
no path smoothing, device FPS measurement, Android APK build, final directory/search, theme,
localization or full settings. Temporary UI prioritizes workflow and remains editable. M0's
serialization test ran against committed Visible Meta Files; the user override was restored.

Intended commit: feat: implement indoor navigation and multi-floor routing (M2).
Push is authorized without force/history rewriting; preserve local work if the remote fails.
Stop after M2 and await explicit M3 approval.

## 2026-12-09 — M1: Campus and building exploration

**Status: Complete for the approved M1 scope.** M0 was manually verified and approved by
the owner. M2 was not started. No package or Editor upgrade, signing or APK distribution occurred.

### Initial inspection

Read all required project documents and the complete M1 brief. Approved 0da403f is present;
owner commit 755454e follows it, adding the Android build profile and normalizing the template
icon. The initial working tree was clean and `git lfs fsck --pointers` passed. The owner saved
and closed Unity for batch work. Closing saved Android profile compression (-1 → 2) and
Unity Version Control mode; the compression edit is preserved outside M1, while the required
Visible Meta Files mode was restored. Unity remains 6000.6.12f1 and package manifests are unchanged.

### Implemented

- Populated existing Campus with editable ground/walkway, supported Eğitim Sarayı and
  unsupported Library exteriors, billboard labels, selection colliders, property-block tint
  and lightweight saved footprint outlines.
- Added BuildingDefinition assets shared between campus and interiors, reusable pointer
  classification/Input System polling, and reusable bounds-framed perspective MapCamera.
- Added normalized tap/drag thresholds, one-finger pan, midpoint pinch, cursor zoom,
  configurable movement limits/smoothing/inertia and animated blocked camera reset.
- Extended M0 startup with a saved Bootstrap SceneFlow, one persistent EventSystem,
  blocking loading/fade Canvas and dismissible error panel. Async additive transitions retain
  Bootstrap and restore campus focus/distance on return; duplicate requests are rejected.
- Authored three unequal placeholder floor models with rooms, corridors, door openings and
  staircase areas. Fixed navigation roots remain separate from movable presentation roots.
- Implemented perspective projected-bounds overview layout, free vertical bounded scrolling,
  no overview pinch, geometry/name selection, individual-floor pan/zoom, dynamic prefab-based
  descending floor selector and All floors/Campus controls.
- Added safe-area Canvas layouts and temporary bundled TMP Essentials/Liberation Sans with
  its OFL license. No full theme, Inter, settings, localization, POIs or navigation implementation.
- Updated architecture, decisions, roadmap, instructions, integration guide and testing records.

### Verification and corrections

Final installed-Editor compilation succeeded without WayGuide C# errors/warnings.
**17 EditMode and 10 PlayMode tests passed; zero failed/skipped.** The original four EditMode
and two PlayMode M0 tests remain and pass. Tests cover perspective separation at aspect ratios
0.45, 0.5625 and 0.75, one/three/seven unequal floors, scroll endpoints/intermediate samples,
coordinate invariance, camera clamping, taps/drags/pinches, complete scene round trip, camera
restoration, UI blocking, label raycasts, saved button actions and invalid destination recovery.

Initial authoring exposed renamed TMP APIs and asynchronous resource import behavior; fixed
using the bundled archive and an awaited Editor import. Initial runtime tests found missing
saved definition references and a release condition that suppressed all taps; corrected both.
Synthetic input tests explicitly allow input in the unfocused batch Game view and restore
those settings afterward. A UI-blocking assertion now waits for the newly activated Canvas
layout before computing its screen position. No tests were removed, disabled or ignored.

Reviewed actual scene/UI captures at 720×1280 and 900×1200. First pass increased label
readability and reduced selector size; second pass corrected selector child-width layout and
mode-specific hints. Final captures show readable labels, unclipped selector entries, actual
floor geometry and separation. Capture RenderTextures exist only in tests, not runtime views.
All new asset metadata exists and no duplicate GUIDs were found.

### Limits and handoff

No physical Android/Tablet gestures, APK build or measured 60 FPS profiling was performed.
Scene-load failure recovery is implemented; the invalid-path rejection branch is exercised,
but forced engine I/O failure during an in-progress load was not injected. Layout uses
conservative bounds; very large floor counts trade apparent model size for separation.
Footprint outlines are a documented lightweight alternative to silhouette outlines.
Recoverable licensing/Hub and installed-package diagnostics remain in batch logs. No new
application runtime exceptions remain in the final suite. See Testing.md for exact evidence.

M1 commit summary: `feat: implement campus and building exploration (M1)`.
Its hash is reported in the completion response; no push is performed. The user-saved Android
profile compression edit remains uncommitted. Stop pending explicit M2 approval.

## 2026-12-09 — M0: Project foundation

**Status: Complete for the approved M0 scope**, with the non-blocking pre-existing and
platform-verification limitations below. M1 was not started.

### Inspection and preservation

Confirmed project/repository root, main branch, exact Unity 6000.6.12f1 revision, package
manifest/lock, template scenes, URP assets, settings, Git ignore/LFS, installed Editor and
Android modules. Initially no commits; owner approved preserving 71 already-staged template
files as baseline `187348f`. Original template assets and input actions remain untouched.
The pre-existing icon normalization difference is excluded from the M0 commit, with file
hash unchanged. The pre-existing version-control setting was changed to Visible Meta Files
as explicitly required. Origin and authentication were not modified; nothing was pushed.

### Implementation

- Established every requested Assets/WayGuide folder and Unity-generated metadata.
- Added Runtime, Editor, EditMode and PlayMode assemblies with feature namespaces.
- Added one startup component with configurable target frame rate and initial scene path.
- Authored Bootstrap (Application object), Campus and Building_Prototype (camera/light)
  through Unity Editor APIs, saved under Assets/WayGuide/Scenes, and set shared build order.
- Configured WayGuide product name, portrait-only orientations, provisional Android identifier,
  Mobile URP fallback and Visible Meta Files; retained Force Text, Input System and quality assets.
- Selected Android using the installed Editor; preserved minimum API/signing/release defaults.
- Installed AI Navigation 2.0.17 and Localization 1.5.14; made Test Framework 1.8.0 direct.
  Existing URP 17.6.0, uGUI/TMP 2.6.0 and Input System 1.20.1 remain unchanged.
- Owner explicitly approved Localization's required offline dependencies; UPM resolved
  Addressables 2.11.2, Newtonsoft JSON 3.2.2 and Scriptable Build Pipeline 3.0.3 transitively.
  No remote content, services or Addressables scene-loading framework was implemented.
- Added permanent rules, full product requirements, approved M0–M7 roadmap, architecture,
  decisions, model-integration plan, project context, testing commands and verification evidence.
- Preserved existing .gitignore and .gitattributes: their required rules already exist.

### Validation and corrective work

Unity package resolution and one-time authoring completed successfully. Four assembly
boundaries compile in the installed Editor. Final tests: **4/4 EditMode, 2/2 PlayMode**,
zero failures/skips. Startup enters Play Mode, advances frames, targets 60 and loads Campus
while retaining Bootstrap. The same Bootstrap survives content unload/reload.
Initial EditMode cleanup failed on an empty batch scene setup (3/4 passed); changed tests
to preview-scene inspection and reran successfully. Deprecated test object APIs were updated.
Verified saved references, URP renderers, portrait/input/serialization, metadata and ignore rules.
See Testing.md for exact log/XML locations and commands.

### Limitations and decisions

No blocking M0 verification remains. Licensing startup falls back from an incompatible Hub
client and reports unavailable token refresh, but resolves the license and completes runs.
Headless rendering/package diagnostics are documented in Testing.md.
LFS pointer audit finds the original raw Git template icon; preserving owner work takes
precedence over unrelated history normalization. No history rewrite or asset migration occurred.
Android module support is recognized, but no APK/Gradle build, device run, portrait tablet
check or physical 60 FPS measurement was performed. These remain integration checks.

Implementation choices: one runtime assembly; additive persistent Bootstrap instead of a
singleton; serialized startup path; mobile fallback URP; minimal scenes. Minimum Android API,
signing, release settings, NavMesh isolation strategy, runtime UI/theme/font and all M1–M7
systems remain undecided or deferred as documented. Dates do not override verification gates.

### Local commits

- Baseline: `187348f` — `chore: preserve initial Unity template baseline` (owner-approved).
- M0: `feat: establish WayGuide project foundation (M0)`; obtain the exact self-referential
  commit hash with `git log -1 --format=%H` after this log is committed. The completion
  response records that hash. Only M0 files/settings/packages are staged for that commit.
- No push. Stop here until the owner explicitly approves M1.

Tool guidance used: Unity onboarding, feature implementation and build validation;
Unity CLI `unity-cli.md` / `references/build-run-test.md`, and
`unity-package-management.md` (Editor C# package API fallback).

## 2026-12-10 — M2.1 camera and maintainability refinement

Inspected approved M2 HEAD 494551f30f62cd214565b1f68ec09fbbaeefe7c5, existing runtime/Editor/test
scripts and saved references. Preserved the owner's Android build-profile compression change.
No Unity version, package, bake, navigation architecture or unrelated UI changes were needed.

Implemented focus-based horizontal orbit, separate right-button/touch-twist events and device
sensitivities. Rotation is individual-floor-only, keeps pitch/roll/distance and fixed roots,
and does not calculate routes. Touch IDs, pair rebasing, threshold consumption and release-after-
cancel handle mixed/interrupted input. CameraState includes yaw; overview restores yaw zero.
Fixed double normalization of Input System wheel steps: .001 old log-distance per step becomes
.18 configurable per normalized step; pinch remains 1 and overview scrolling remains unchanged.

Reviewed every project-owned script. Decomposed gesture ownership, Dijkstra nearest/reconstruction
and status formatting; named the query batch constant; added explanations of registration,
query isolation, cache invalidation, route placement and lifecycle. Added Inspector sections and
migration attributes. One-time CameraSetup saved only new/migrated settings in the two scenes;
all existing fileIDs and object-reference lines remain unchanged. No scripts/assets moved.
Historical one-time authoring helper duplication remains intentionally, avoiding a risky framework.

Created CodeGuide.md and ConfigurationGuide.md with actual files, flow diagrams, algorithms,
Inspector paths, units, effects and rebake steps. Updated permanent readability/documentation
rules in AGENTS.md plus architecture, decisions, roadmap, requirements, README and testing.
Original owner scope/authorization is retained in Milestone21Brief.md. M3 remains unstarted.

Verified Unity compilation and 29 EditMode + 26 PlayMode = 55 passes, zero final failures/skips.
All 47 original tests retained; eight added. First new room-selection fixture hit UI; reframed
its target without weakening selection gates. Focus/mode cancellation and smoothing tested.
Startup licensing diagnostics recovered; no C# warning/error. See Testing.md for log paths,
iterations and manual desktop/Android instructions. Physical device feel and APK builds remain
unverified. Commit/push authorized by the owner; Git history records the final milestone hash.

## 2026-12-15 · M3 directory and search

Started from approved e22f616 on main. Preserved the Android compression edit. Migrated 15
physical IDs to PrototypeDirectory with five reusable categories and fictional bilingual examples.
Retained every previous scene object ID, selection collider and entrance array. The first
authoring attempt lost an unloaded Library reference, then the corrected migration saved
the assets and both editable Canvases. Added a reusable result prefab, cached local matching,
category cycling, preview and explicit confirmation. Campus transfers IDs through SceneFlow
and rolls back invalid destinations. Building search shares the existing endpoint and route
session. Updated validation, guides, decisions, roadmap and verification evidence.

Unity 6000.6.12f1 passed 47 EditMode and 29 PlayMode tests after correcting anchor visibility
and the result-list fixture. See Testing.md for diagnostics, timing, nine captures and physical
checks still pending. No new dependencies, device claims or M4 implementation.

## 2026-12-15 · M4 Building Manager

Started from approved 5d2961e. Added a seven-tab Editor-only manager, scoped placement and
overlays, serialized authoring, visual model assignment, deliberate floor bakes, read-only
validation, category and staff workflows, and previewed UTF-8 CSV with pending placeholders.
Existing fictional assignments received three explicit person-ID values for two people.
All existing room IDs, scenes, packages, bakes and agent settings are preserved. Pre-existing
Android compression, EditorBuildSettings Addressables registration and Addressables folder
remain outside M4. Added BuildingManagerGuide.md and DirectoryExample.csv and updated both
living guides and related documentation.

Final Unity verification passed 59 EditMode and 29 PlayMode tests. A transient four-floor
fixture used four actual isolated NavMeshes and routed over three stair links without an
elevator. Saved prototype validation and CSV round trip passed without dirtying the scene.
Testing.md records earlier failures, recovered environment diagnostics, manual checks and
the limits of batch verification. No real geometry integration, M5 work or release builds.

## M5 · 2026-12-15

Implemented Milestone5Brief.md on approved M4 commit 46b6545. Authored the editable mobile UI and Inter theme, bilingual tables and translation editor. Added settings, first-run language confirmation, label and sensitivity controls, route style integration, Back handling, Android haptics and sustained-performance fallback. No new dependencies or M6 work.

All 75 EditMode and 31 PlayMode cases passed in the three-scene project. The working project passed 31 PlayMode cases and has one known EditMode mismatch with the owner's fourth enabled scene. Kept the original test and local scene list. See Testing.md for the initial failures, final evidence, 13 local captures and Honor X8a checklist. Development APK succeeded with four warnings and no errors. No device performance, keyboard, insets or vibration claims. Preserved local Android compression, Addressables configuration, build settings and Building.unity outside the M5 commit.

## M5.1 · Interface ready for visual review

Audited 6db86fe and captured M5 before editing. Revised the saved map controls, navigation, search, settings and dialogs. Added Material Symbols Rounded and a measured map content area with projected scroll limits. Kept 3D assets, routing and performance policy unchanged. All 86 EditMode and 32 PlayMode tests passed using the configurations in Testing.md. Reviewed 30 new renders and assembled five comparisons under Logs/M51. Development APK succeeded with five warnings. Device testing remains outstanding. The owner’s Android profile, Addressables configuration, fourth scene and build settings are outside this work. No M5.1 commit or push pending the owner's explicit visual approval. No M6 work.

### 2026-12-26 — M5.1 final visual corrections pending owner review

Replaced the status-label markup with saved destination fields in Campus and Building_Prototype. Removed the populated result count, tightened the list inset and collapsed absent preview details. Checked interface translations for markup and reviewed the intentional rich text in the floor header against the renders. Adjusted MapCamera initial horizontal fit for the asymmetric rail. Retained the overview spacing after checking both extremes. Updated MapInterfaceTests and the configuration, code, UI design and testing guides. Unity passed 119 tests. No staging, commit, push or M6 work.

### M5.1 selector correction

Moved selection styling after control activation to prevent initial theme setup from replacing the highlight. Bound generated entries by stable floor ID and refreshed after rebuild. Preserved existing styling and camera behavior. All 120 tests passed. Awaiting owner approval.

### Approved same-floor navigation correction

Added request-specific readiness checks and development-only failure reporting. A ready floor can route independently while another registered floor is unfinished. Kept strict building validation and full graph routing for completed buildings. Added five PlayMode regressions. Confirmed all three reported routes in a separate copy of Eğitim Sarayı without configuring the first floor. Awaiting owner verification.
