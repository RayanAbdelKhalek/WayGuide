# Testing and verification

## M1 verification — 2026-12-09

**Final result: 17 EditMode passed; 10 PlayMode passed; 0 failed; 0 skipped.** This includes
all six preserved M0 tests. Installed Unity 6000.6.12f1 compiled Runtime, Editor and both test
assemblies successfully with no final WayGuide C# compiler warnings/errors.

Evidence in ignored `Logs/M1`:

| Evidence | Actual outcome |
| --- | --- |
| `setup.log`, `setup-exit.txt` | Saved editable M1 scenes/assets; exit 0 |
| `references.log` | Corrected saved building-definition references; exit 0 |
| `presentation-final.log` | Final saved UI/layout refinements; exit 0 |
| `editmode.xml`, `editmode-exit.txt` | 17/17; 0 failed/skipped; exit 0; reported test duration 0.368 s |
| `playmode.xml`, `playmode-exit.txt` | 10/10; 0 failed/skipped; exit 0; reported test duration 6.369 s |
| `Captures/campus.png` | Actual scene/UI render at 720×1280 |
| `Captures/overview_phone.png` | Actual perspective floor overview at 720×1280 |
| `Captures/overview_tablet.png` | Actual perspective floor overview at 900×1200 |
| `Captures/individual_floor.png` | Actual floor/selector UI at 720×1280 |

Captures are test-only offscreen renders of actual runtime scenes and Canvas UI, not physical
device screenshots. Camera and Canvas capture changes are restored after each capture.
No runtime RenderTexture, preview camera or thumbnail floor system exists.

### Coverage

- EditMode: 4 original foundation tests plus 13 M1 cases. Nine layout cases cover 1, 3 and
  7 unequal floors at aspect ratios 0.45, 0.5625 and 0.75 with 11 scroll samples each.
  Additional cases cover empty-layout rejection, camera clamping, gesture classification,
  saved building references, floor configuration and fixed navigation-coordinate invariance.
- PlayMode: 2 original startup/persistence tests plus 8 M1 scenarios: complete round trip,
  unsupported message, label raycast/button switching, invalid destination recovery,
  synthetic mouse selection/UI blocking, synthetic touch drag/pinch tap suppression,
  cursor-anchor zoom/reset blocking, and actual geometry separation/captures.
- Verified no duplicate active cameras/listeners/EventSystems after transitions, Bootstrap
  survival, initial overview, all floor selections, hard scroll limits and exact campus state restoration.
- All new `.meta` files are present; no duplicate asset GUIDs. Package manifests unchanged.
- LFS pointer check passes; the owner already normalized the template icon in 755454e.
  That supersedes the historical M0 LFS warning below. No normalization/history rewrite in M1.

### Run the M1 suites

Use the PowerShell commands below with `Logs/M0` replaced by `Logs/M1`. The same assembly
filters now run both milestones' tests. Run EditMode headless and PlayMode with graphics.
Wait for each Editor process to exit before launching the next. Keep XML and exit-code checks.

### Failed attempts retained for transparency

- Initial setup: obsolete TMP wrapping API/ambiguous SafeArea type; corrected. Bundled TMP
  resource import required waiting for asynchronous completion rather than quitting immediately.
- Initial PlayMode: 0/8 due to missing saved building-definition references. Rebound persistent
  assets and strengthened the authoring test. Next run: 6/8; corrected tap-release suppression
  and configured synthetic input delivery in batch mode. Next run: 7/8; waited for newly active
  Canvas layout before asserting its screen-space UI hit. Added two selection/recovery scenarios;
  final run: 10/10. Prior log/XML files remain under M1 with descriptive suffixes.
- Visual passes: first improved labels/selector/hints; second fixed child-width layout to eliminate
  clipped selector text. Final scene captures were inspected after the changes.

### Manual M1 verification checklist

1. Open Bootstrap in Unity 6000.6.12f1. Use portrait Game view presets 720×1280,
   1080×2400 and 900×1200. Enter Play and check the whole campus is initially framed.
2. Drag with left mouse: the map follows the drag. Release to observe configurable inertia.
   Pan repeatedly to each boundary; movement must stop at the rectangle. No keyboard panning.
3. Scroll over a building/ground point; the point under the cursor should remain anchored
   until movement/zoom limits intervene. Verify both zoom limits. Click Reset view and try
   dragging during its short animation: conflicting world input must be blocked.
4. Press each building to see tint/perimeter feedback. Drag away and release: no selection
   should occur. Click Library: remain on campus, see Indoor map unavailable; dismiss or wait.
   Clicking/dragging on UI must not pan or select geometry behind it.
5. Pan/zoom to a distinctive campus view. Click Eğitim Sarayı: approach, fade/loading, then
   building overview. Rapid repeated clicks must not create concurrent transitions. Inspect
   Hierarchy: Bootstrap remains; Campus unloads; one enabled camera/listener and EventSystem.
6. Overview initially shows the highest floor. Drag vertically and use mouse wheel to reach
   the ground floor. Check different floor dimensions and non-overlap at top, middle and bottom.
   Boundaries must be firm, with no snap/elastic overscroll. Horizontal drag must not pan.
7. Click a floor's actual geometry, then repeat with its name. It should open that same model,
   hide other floors and frame the selected floor. Pan/zoom; test independent camera limits.
8. Use the descending vertical selector to switch directly between all floors. Active entry
   must be highlighted, with one entry per floor. All floors restores overview at its initial top.
9. Click Campus: loading blocks input, Campus reloads, building unloads and the saved pre-entry
   focus/zoom returns. Repeat several times and check Console for new errors or duplicate services.
10. Stop Play. Inspect saved geometry, labels, UI and prefab in the Editor. Adjust angle,
    sensitivity, boundaries, inertia, gap and transition durations via fields described in IntegrationGuide.
    Add a fourth test floor through configuration and validate its layout (do not confuse it with M2).
11. Review Console without clearing pre-existing evidence. Known Hub licensing fallback and
    installed URP diagnostics are distinct from application errors. No new exceptions are expected.

### Touch simulation and hardware boundary

The automated PlayMode suite creates temporary Input System Mouse/Touchscreen devices,
queues actual state events and removes the devices/restores input settings afterward. This
verified drag/pinch transitions and tap suppression in simulation, not physical Android behavior.
Unity's Input Debugger touch simulation (if exposed by the installed Input System menu) can
map a mouse to one touch; it does not by itself prove a two-finger pinch. The included synthetic
two-touch test covers that sequence. Do not install another simulator package without approval.
On Honor X8a/tablet, later verify one-finger pan, two-finger midpoint pinch, one↔two transitions,
UI starts, interrupted touches, disabled overview pinch, safe-area/system navigation and real FPS.
APK/device/performance validation was not run and is not included in the M1 completion claim.

### Remaining limitations

No forced mid-load engine I/O failure was injected; invalid target rejection is tested and
source-scene recovery code is present. No physical touch or measured performance claim is made.
Large floor counts may produce smaller models because perspective depth scales to preserve
separation. Outline feedback is a saved footprint, not a silhouette postprocess.
M1 test-only rendering captures are not a substitute for final device UI/visual QA in M6.

---

The following sections preserve M0 commands and historical evidence.

## Conventions

- Use EditMode tests for configuration, pure logic and authoring invariants; use PlayMode
  tests for lifecycle, scene loading and runtime behavior. Future navigation/search tests
  must exercise boundaries, ambiguity, complete route costs and invalid inputs.
- Test observable behavior. Keep test assemblies separate from runtime/Editor assemblies.
- Never modify saved production scenes in tests. EditMode scene checks use preview scenes.
  PlayMode tests unload their content and restore the frame target during teardown.
- Inspect compilation and unexpected logs; do not suppress failures to obtain passing results.
- Keep generated logs/results in ignored `Logs/M0`. Commit concise evidence here instead
  of full Editor logs, which can contain machine/licensing details.
- Run one Editor per project. Close/save the interactive project before batch testing.
- Static inspection does not prove compilation; Editor tests do not prove Android builds,
  physical device performance, visual layouts or release readiness.

## Reproducible commands

From the repository root in PowerShell (use the actual installed Editor path):

```powershell
$unityEditor = 'C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe'
$projectPath = (Get-Location).Path
New-Item -ItemType Directory -Force Logs/M0 | Out-Null
& $unityEditor -batchmode -nographics -projectPath $projectPath -runTests -testPlatform EditMode -assemblyNames WayGuide.Tests.EditMode -testResults Logs/M0/editmode.xml -logFile Logs/M0/editmode.log
& $unityEditor -batchmode -projectPath $projectPath -runTests -testPlatform PlayMode -assemblyNames WayGuide.Tests.PlayMode -testResults Logs/M0/playmode.xml -logFile Logs/M0/playmode.log
```

Wait for each Editor to exit before starting the next (in PowerShell automation use
`Start-Process -WindowStyle Hidden -PassThru` and `WaitForExit()`, with quoted project paths).
Do not pass `-quit` to asynchronous tests or package installation. Test Runner exits itself.
Exit 0 plus passing XML is required; a missing XML file is not a pass.

One-time setup used the installed Editor with `-batchmode -nographics -quit -buildTarget Android`
and `-executeMethod WayGuide.Editor.FoundationSetup.Create`. This method refuses to overwrite
existing foundation scenes. Do not rerun it on the completed project.
`FoundationPackages.Install` was run without `-quit`, using Unity Package Manager's
`Client.AddAndRemove`; the final resolved versions are pinned in manifest/lock files.
Normal clones only require normal Unity package resolution, not either setup method.

## Actual results — 2026-12-09

Unity 6000.6.12f1, Android active target, Windows host:

| Check | Result | Evidence |
| --- | --- | --- |
| Package resolution | Passed | `Logs/M0/packages.log`: all requested packages resolved |
| Unity compilation and scene authoring | Passed | `setup-exit.txt`: 0; `setup.log`: successful batch exit |
| EditMode final | **4 passed, 0 failed, 0 skipped** | `editmode.xml`; exit 0; 0.101 s reported test duration |
| PlayMode final | **2 passed, 0 failed, 0 skipped** | `playmode.xml`; exit 0; 0.337 s reported test duration |
| Runtime startup | Passed | Bootstrap retained, Campus active, frames advance, target 60 |
| Persistence contract | Passed | Campus unload → prototype load/unload → Campus reload; same Bootstrap object |
| Saved scene references | Passed | Three scene assets, no missing scripts, exactly one bootstrap component |
| URP configuration | Passed | Default URP and both quality renderers validated |
| Portrait/Input/serialization | Passed | Settings assertions; only new Input System compiled |
| Metadata | Passed | No missing `.meta` files under Assets/WayGuide |
| Ignore/LFS rules | Passed | Generated paths ignored; FBX/Blend/PSD use LFS; C#/scene/prefab/asset do not |
| Existing LFS pointer integrity | Known pre-existing issue | Template URP.png stored as raw Git blob, not LFS pointer |
| Android module recognition | Passed | BuildPipeline.IsBuildTargetSupported(Android) returned true |
| Android APK/Gradle build | **Not run** | Module recognition is not a functional build claim |
| Honor X8a/tablet, actual FPS, visual QA | **Not run** | Deferred to integration/device testing |

The initial EditMode run was **3 passed, 1 failed**: its cleanup tried restoring an empty
batch scene setup. Replaced that approach with isolated preview scenes; the original failure
is retained in `editmode-initial.xml`/`.log`. Updated deprecated object-query test APIs for
Unity 6.6. The final compilation logs have no C# errors or C# warnings from WayGuide code.
No tests were disabled or skipped. PlayMode ran with graphics enabled and no unexpected
runtime test logs; this is behavioral verification, not a visual screenshot review.

## Warnings and boundaries

- Editor licensing startup logs an incompatible Hub licensing protocol handshake and an
  unavailable access-token update, then launches its compatible client and resolves a valid
  entitlement. All final invocations succeeded; these environment messages remain unresolved.
- Headless setup reports unsupported conservative-rasterization chart shaders; no renderer
  asset failure was found by the configuration test. An installed URP package emits a partial
  Unity.Object source diagnostic during reload. These are not WayGuide C# compiler failures.
- Git LFS 3.6.1 and tracking rules work, but `git lfs fsck --pointers` reports the template icon
  in baseline 187348f as a raw blob. It was staged this way before M0. Do not migrate history
  or silently include its pre-existing normalization diff in the M0 commit. Its actual file
  SHA256 remained `1D17A9FF3537859ABE2C008603D29D90CF43191AE77AA386167CC65E53BA03D9`.
- Android SDK/NDK/OpenJDK directories exist, and Unity recognizes Android support. No claim
  is made that Gradle, APK packaging, device installation or 60 FPS hardware performance works.
- Minimum API 26 and release settings are inherited, not finalized. Tests do not finalize them.
- Git's default whitespace check flags Unity-generated empty YAML values in scenes/meta files;
  these native serialized files are preserved. Source/configuration text has no whitespace errors.

## Manual Editor verification

1. Open with Unity 6000.6.12f1; wait for imports. Review Console and distinguish the known
   environment/package diagnostics above from new application errors.
2. In Build Profiles, verify shared scene order: Bootstrap, Campus, Building_Prototype.
   Select Android on a fresh checkout; active target is local Editor state, not Git-tracked.
3. Check Player Settings: WayGuide, Portrait, landscape disabled, Input System only;
   Graphics: Mobile_RPAsset fallback, Mobile/PC quality overrides; Editor: Force Text;
   Version Control: Visible Meta Files. Do not change minimum API/signing yet.
4. Open Bootstrap. Inspect Application: Target Frame Rate 60 and Campus scene path.
   Press Play. Expect Bootstrap plus Campus, one camera/listener and a plain light background.
   Stop Play; confirm the scenes remain editable. This is intentionally not an interactive map.
5. Open Campus and Building_Prototype separately; inspect saved camera/light objects.
   No model/UI/POI objects are expected in M0.
6. Run Test Runner's WayGuide EditMode and PlayMode assemblies (4 and 2 tests). Save
   any personal work first; PlayMode scene tests intentionally replace runtime content scenes.
7. Later, build a development APK and validate on Honor X8a and a portrait tablet; record
   actual build/device/performance results before claiming Android integration readiness.

M0 acceptance is satisfied by the executed foundation checks. Device/APK and future feature
validation remain outside this milestone's completion claim. M1 requires explicit approval.
