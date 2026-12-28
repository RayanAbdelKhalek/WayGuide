# Testing and verification

## M2 final automated results — 2026-12-09

**29 EditMode passed; 18 PlayMode passed; 0 failed; 0 skipped.** All original M0/M1 tests
are preserved and rerun. Unity 6000.6.12f1 compiled Runtime, Editor and both test assemblies
without new WayGuide C# warnings/errors or route-shader errors. No new packages were added.

| Evidence under ignored Logs/M2 | Result |
| --- | --- |
| setup3.log | Scene and three per-floor baked assets saved; initial material-block lifecycle issue found and fixed afterward |
| refine2.log | Final saved marker/legend/collider-reference updates; exit 0 |
| editmode-reviewed.xml / editmode-reviewed-exit.txt | 29 passed; 0 failed/skipped; exit 0; 0.379 s reported suite duration |
| playmode-reviewed.xml / playmode-reviewed-exit.txt | 18 passed; 0 failed/skipped; exit 0; 15.635 s reported suite duration |
| Captures/same_floor_solid.png | Same-floor complete path, entrance endpoint, green/orange markers, portrait Canvas |
| Captures/same_floor_dashed.png / same_floor_arrows.png | Distinct rendered route styles; motion toggle and persisted preferences exercised |
| Captures/cross_floor_ground.png / cross_floor_second.png | Same cross-floor route on individual floors |
| Captures/cross_floor_overview_top.png / middle.png / bottom.png | Actual 3D overview at multiple scroll positions; local segments and connector continuation markers |

EditMode adds 12 cases covering complete-cost Dijkstra, non-greedy stairs, intermediate nodes,
multiple exits/entrances, deterministic zero/equal-cost ties, disconnected graphs, invalid
costs, filtering/fallback logic, session confirmation/invalidation/errors, missing connectors
and independently aligned/moving coordinate frames. PlayMode adds eight scenarios covering
actual per-floor data, public-room connectivity, ordinary-room exclusion, overlapping-root
isolation, real partial-path rejection, native paths and entrance selection, cache reuse,
invalid connector configuration, a farther-staircase full-cost winner, preferences/fallback/unreachable routes, marker drag input
without camera motion, persistence across view changes, campus cleanup and route captures.

Previous attempts: setup compile errors used two unavailable API members; corrected for the
installed Editor. RouteDisplay's native MaterialPropertyBlock initialization was moved from
field initialization to Awake. The first PlayMode suite was 16/17: an extra NavMesh raycast
falsely hit a boundary corner of a complete public-hall path. Retaining native complete corner
paths with filtered samples fixed that; the next suite was 17/17. Added configuration/cache
coverage and final scene refinements; final suite 18/18. No tests were removed or skipped.

Validation used the repository's committed Visible Meta Files mode for M0's existing assertion.
The pre-existing user Unity Version Control override was snapshotted and restored afterward,
and remains uncommitted alongside Android profile compression. Running the M0 serialization
assertion with that local override will fail until the owner selects Visible Meta Files; the
committed configuration remains valid. Android profile bytes and PlayerSettings are unchanged.

The rendered evidence uses test-only RenderTextures and temporary Canvas camera mode, not
physical screenshots. M1 synthetic touch tests and M2 synthetic mouse marker dragging passed.
No physical Android touch/performance test or APK/Gradle build was performed. Existing recovered
licensing handshake/access-token-update diagnostics remain environmental warnings. Navigation
uses native corners without smoothing; there is no accessibility claim or live position tracking.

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

## M2 manual navigation verification and Android smoke test

### Editor workflow

1. Open Bootstrap in Unity 6000.6.12f1. Use portrait 720×1280, 1080×2400 and 900×1200 Game
   views. Enter the supported building, then select Ground floor. Verify campus reset, unsupported
   Library feedback, floor selector, overview scrolling and return transitions still work.
2. Press Set start. Tap a corridor. Expect a green circle; drag it before confirming, checking
   that the camera does not pan. Drag outside the corridor: the last valid position remains and
   an instruction appears. Tapping ordinary room interior selects that known room instead of
   inventing an interior coordinate. Overview only selects floors; it cannot place a start.
3. Confirm the start. Press Destination and tap a room. Check name, floor and category in the
   panel, orange marker/highlight, then Confirm. No route should appear yet. Press Navigate.
4. Repeat with Classroom 01 as known-room origin and Restroom 05 as same-floor destination.
   Its two exits participate in shortest-path selection. Ordinary rooms must not become shortcuts.
   Try an arbitrary start inside Public hall 03 to verify the connected public walkable area.
5. Choose a destination on Second floor. Compare Use stairs and Use elevator; change preference
   and verify the old route clears until Navigate. To test fallback, disable Elevator in Play
   Mode after selecting elevator preference, then Navigate: expect the stairs-required message.
   Disable all connectors and retry: expect an unreachable message and no stale route.
6. Switch among all floors and All floors. The route and confirmed endpoints must remain.
   Scroll the overview top to bottom: floor-local lines and blue connector markers follow each
   actual floor, with no line crossing empty space. Intermediate stair continuation shows a
   connector marker. Moving Presentation transforms must not move any NavMesh data.
7. Cycle Route: Solid / Dashed / Arrows; toggle Motion. Check arrow direction toward destination,
   dashes/arrow motion, width and clearance above surfaces. Restart Play: appearance persists.
   Beginning a new origin/destination selection or changing preference clears the old route.
8. Press Campus and reenter: session is empty. Repeat transitions; Console should have no new
   application errors. Check one active content camera/listener and one Bootstrap EventSystem.
9. Inspect saved scene geometry/UI outside Play Mode. Use the navigation validation menu,
   rebake workflow and integration guide. For a four-floor/no-elevator fixture, duplicate/rebind
   a floor with a new agent type/bake, extend stairs and remove elevator; no code edits required.

### Honor X8a development APK preparation

No Android APK build or physical-device performance measurement was performed for M2.
Existing portrait, Input System, package identifier com.wayguide.app, minimum API 26,
ARM64 and Android profile compression settings are preserved. Installed Android module,
SDK/NDK/OpenJDK presence is not a successful packaging or device compatibility claim.

1. Save Editor work. Open File > Build Profiles, select the existing Android profile and
   Switch Platform if needed. Keep its shared scenes Bootstrap, Campus, Building_Prototype.
2. For a smoke test, duplicate the profile for a temporary development build so the owner's
   profile remains intact. Enable Development Build; enable Script Debugging only if needed.
   Build APK (not App Bundle), use the existing ARM64 target and default development/debug
   signing. No release keystore or release signing is required. Do not commit the temporary
   profile or build artifacts as milestone source changes.
3. Select Build to an ignored Builds/Android/WayGuide-M2-development.apk path. Record Unity's
   actual result/warnings; if SDK/Gradle dependency download is required, complete it before
   offline app testing. SDK installation alone does not guarantee a completed build.
4. On Honor X8a, enable Developer options and USB debugging. Connect USB and approve the
   computer on the device. Use Unity Build And Run or the SDK platform-tools adb executable:
   `adb devices`, then `adb install -r Builds/Android/WayGuide-M2-development.apk`.
5. Launch WayGuide, disconnect networking/use airplane mode, and repeat steps 1–8 above with
   one-finger pan/marker drag and two-finger pinch. Confirm touch/UI separation, safe areas,
   loading overlay, all route styles and fallback. Test pause/resume and repeated transitions.
6. Record OS version, screen layout, errors, route-calculation responsiveness and measured
   Profiler frame time/memory if profiling. Do not infer 60 FPS or accessibility from the demo.
   Report Android-specific failures before proceeding to real-model integration.

## M2.1 manual camera verification

Run from Bootstrap at portrait aspect. These are owner checks; synthetic tests do not prove
physical mouse feel or Android touch usability.

1. On Campus, pan with left drag/one finger and zoom at an off-center cursor/midpoint. Try
   right-drag/twist: orientation must stay fixed. Reset view and enter the supported building.
2. In All floors, verify the existing separation, floor order and vertical scrolling. Right-drag
   and twist must not rotate the overview; pinch must not turn it into a zoomable map.
3. Select Ground floor. Right-drag horizontally across the screen twice (180 degrees per screen
   width by default) for a full orbit. Try vertical right-drag: no vertical orbit or roll. Keep
   a feature at the focus and check distance and approximately 60-degree inclination stay fixed.
4. Scroll one wheel step at an off-center feature: zoom should change visibly (about 16.5% closer
   at .18 sensitivity) while retaining the cursor anchor unless a movement boundary is reached.
   Compare .10 and .25 in Main Camera > Map Camera > Zoom > Mouse Wheel Zoom Sensitivity;
   restore .18. Pinch response and overview scroll must not change with this field.
5. At several yaw angles pan horizontally/vertically; verify screen-relative motion and focus
   bounds. Select a room clear of the Canvas, choose and confirm a destination; place a corridor
   origin, drag its pending marker, then confirm. Right-drag must neither select nor move markers.
6. Calculate a same-floor and a cross-floor route. Orbit around walls: lines remain on their
   floors, endpoints stay put and no calculation state appears. Switch floors and All floors;
   overview returns to fixed orientation and route/session remain. Returning to Campus clears it.
7. On Android (use the existing development-APK instructions above), use two fingers away from
   UI: pinch, twist, then both simultaneously. Small twists below 3 degrees should not rotate.
   Add/remove the second finger, replace one finger, cross the +/-180 angle and briefly add a
   third finger. There must be no abrupt pan/zoom/orientation jump or accidental room selection.
8. Start gestures over buttons; camera must remain unaffected. Switch floor/overview while a
   pointer remains held, then release and start again. Background/resume the application during
   a gesture: held/stale input must not resume; a new gesture must work. During loading/reset
   transitions no camera input may leak through. Repeat with mixed mouse buttons on Windows.
9. Inspect editable scene objects, markers and Canvas; tune only saved settings. Record device,
   OS, aspect, input hardware, outcomes and any issues. Do not treat these instructions as an
   executed physical-device test or an APK-build claim.

## M2.1 automated evidence — 2026-12-10

Unity 6000.6.12f1 on Windows, batch mode with graphics (no -nographics). Migration compiled and
saved Campus/Building_Prototype successfully, exit 0. Final PlayMode compilation reported no C#
errors or warnings. EditMode: **29/29 passed**, 0 failed/skipped. Final PlayMode: **26/26 passed**,
0 failed/skipped: all 18 existing tests plus 8 new CameraRefinementTests. Total **55 passing**.
The existing M0 Version Control assertion passes with the owner's current Visible Meta Files
setting; this milestone did not overwrite that setting. Owner Android compression stays excluded.

New coverage includes complete yaw orbit/wrap and pitch/roll/focus/distance preservation; unchanged
floor matrices; campus/overview/transition locks; right-button ownership and UI blocking; stable
touch IDs, angle wrap, threshold, pinch/twist and count/cancel transitions; normalized/native wheel
units, sensitivity independence, zoom bounds and rotated cursor anchor; camera-relative pan,
room selection, arbitrary origin and marker drag after rotation; unchanged route/query count;
positive smoothing, simulated focus callbacks and held-input cancellation across mode changes.

The first new-suite run was 24/25: its room target projected behind the navigation Canvas, and
UI blocking correctly rejected the click. The fixture now frames the room in the clear viewport;
no product UI gate or existing test was weakened. Rerun 25/25, then final expanded suite 26/26.
The initial migration attempt could not acquire the open project; it was rerun after the owner
saved and closed Unity. Logs also report a licensing-client protocol mismatch and unavailable
access-token update; Unity launched the compatible client, used its license and completed runs.
These are environment diagnostics, not project compiler errors. No credentials were stored.

Local ignored evidence: Logs/M21/setup2.log, editmode.xml/log, playmode-final.xml/log and exit
files. Final PlayMode duration 24.3533 seconds; EditMode duration 0.4104 seconds. No Android APK,
physical touch, hardware wheel feel, manual UI walkthrough or device performance claim is made.

Reproduce with the project closed (replace the result/log basename for each suite):

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe' -batchmode -projectPath 'C:\Users\inven\Desktop\Unity\WayGuide' -runTests -testPlatform EditMode -testResults 'Logs/M21/editmode.xml' -logFile 'Logs/M21/editmode.log'
& 'C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Unity.exe' -batchmode -projectPath 'C:\Users\inven\Desktop\Unity\WayGuide' -runTests -testPlatform PlayMode -testResults 'Logs/M21/playmode-final.xml' -logFile 'Logs/M21/playmode-final.log'
```

Wait for each Editor process to exit before starting the next. Test runner controls exit; do not
add -quit. Review XML totals/failures and logs; a launched process alone is not verification.

## M3 offline directory · 2026-12-15

Unity 6000.6.12f1 Windows batch runs with graphics, -runTests -testPlatform EditMode or
PlayMode, using the same project and executable as M2.1. Final Logs/M3/edit2.xml records
47/47 and Logs/M3/play2.xml records 29/29. Zero skipped or failed. All original 55 tests
remain. DirectoryTests adds 18 cases and DirectoryIntegrationTests adds 3 workflows.
Compilation reported no C# errors or warnings. Licensing handshake/update and D3D12 info
queue diagnostics appeared at startup. Both suites exited 0. First EditMode run passed 46,
then the six-tier ranking comparison was added. First PlayMode run passed 27/29. Hiding
the entire label anchor broke an existing geometry test, so only text is now disabled.
The new fixture counted the floor selector and was corrected to address Directory/Results.
Cached Find took 54.50 ms for 500 alternating D101 and labortaory queries in the final
Windows Editor run (84.50 ms earlier). This includes sorting but excludes UI and indexing.

### Reproduce manually from Bootstrap

1. Open Search. Empty or spaces show no rows. D1 gives four rooms. Cycle Category to
   Classroom for D101 only. Try unknownxyz for no matches. Clear and close. Check scrolling
   and tapping never pan, zoom, rotate or select the underlying map.
2. Kütüphane gives Library and its unavailable feedback. Education Palace enters the supported
   building without a room. Return and search Prof. Cagla Sahin for D102 and D202. Inspect
   D102 and close to cancel. Repeat and confirm. Check the ground office highlight and start prompt.
3. Search D301 as starting room. Check the second floor and no route until Navigate. Calculate,
   then preview Laboratory 14 and cancel. Confirm D204 instead and verify the start remains,
   the old route disappears and Navigate is required again. Test manual corridor placement,
   room taps, overview labels, rotation and campus return. Re-enter without stale endpoints.
4. D-101 and D1O1 suggest D101. D109 should not suggest an adjacent room. Try calssroom,
   Derslik, Özgür Işık and wc. The second-floor restroom is selectable only on the map.
   Staff names, codes and assignments are fictional. Test offline on portrait phone and tablet,
   check keyboard dismissal, safe areas and scrolling. Physical Android testing remains pending.

Unity-rendered 720×1280 captures under ignored Logs/M3/Captures are campus.png, filter.png,
empty.png, professor.png, confirmation.png, retained.png, origin.png, route.png and building.png.
These use a render texture and programmatic UI interaction. No APK or device timing was tested.

## M4 · 2026-12-15

Unity 6000.6.12f1 Windows batch verification used the same project and executable as M3.
Final EditMode result in Logs/M4/edit4.xml is 59 passed, zero failed or skipped.
Final PlayMode result in Logs/M4/play.xml is 29 passed, zero failed or skipped.
All 76 prior tests remain intact. The 12 new EditMode cases in ManagerTests cover registration,
unsupported buildings, four isolated temporary bakes, three stair links without an elevator,
duplicate agents, invalid cost, missing stop, disconnected levels, pairing, multiple entrances
and colliders, identity and model replacement, caption synchronization, malformed CSV, quoting,
Unicode, multiline, preview, update, round trip, pending activation gate, omitted rows, grouped
Undo/Redo and five atomic rejection cases. The temporary root and transient bakes are discarded.
Tests use the four installed agent types and never create global settings.

A read-only batch probe in Logs/M4/probe.log checked the actual saved prototype. Three floors,
15 entries, three connectors, no errors or warnings. Export and preview produced zero changes.
Docs/DirectoryExample.csv preview produced two creates. The scene dirty flag stayed false.
No saved scene or bake changed. Test evidence remains in ignored local logs.

The initial compiler pass exposed a missing namespace and unavailable NavMeshData property.
The first two EditMode attempts each passed 47/58 because temporary scene creation conflicted
with the untitled runner scene, then a Play Mode-only API. A disposable fixture below the
runner scene fixed setup. The next run passed 57/58 and exposed a null initial registration
array. After correction and adding paired-import Undo/Redo coverage, 59/59 passed. Final runs
had no C# compiler warnings/errors. Environment diagnostics included licensing signature,
handshake/update and D3D12 info queue messages. Both final test processes exited successfully.
No interactive Editor screenshots or Android measurements were produced in batch mode.

### Hands-on acceptance sequence

Work on a disposable project copy with separate directory and scene assets. Open Tools →
WayGuide → Building Manager, select Prototype and inspect the three floors and 15 rooms.
Open Campus additively to check registration. Confirm that viewing tabs and validating do
not dirty content. In Rooms choose Ground floor, a category and a fictional name. Start
Create POI, cancel once with Escape, then place on a visual collider. Inspect the paired ID,
move the binding, fit a box, assign a second selection shape and add a walkable entrance.
Check red/green overlay feedback and floor scope. Validate, activate and save the working
copy. Run Bootstrap alone, search by name, confirm, choose a start and Navigate. Exit Play Mode.

Export CSV. Change the temporary display name while keeping IDs. Preview one update, apply,
check entrances and colliders, then Undo and Redo. Try a duplicate ID and verify Apply stays
disabled. Preview the fictional example. Validate placeholder warnings before activation.
Inspect stair stops and profile settings. Exercise deletion confirmation and restore with Undo.
Discard the practice copy when finished. Do not retain training entries in the approved prototype.
Follow BuildingManagerGuide.md for the separate four-floor model rehearsal.

## M5 verification · 2026-12-15

Unity 6000.6.12f1. Use Window > General > Test Runner and run all EditMode and PlayMode tests. Run serially. The PlayMode namespace fixture snapshots the eight typed WayGuide preference keys, establishes a confirmed English test session and restores prior values and key absence. First-run cases clear the completion flag inside that scope. The service uses its own table references, leaving global localization state alone.

- The first local EditMode run passed 74/75. FoundationConfigurationTests.BuildScenesHaveBootstrapEntryAndBothContentScenes asserts exactly the three committed scenes. The local owner configuration also enables an untracked Building.unity. Both that scene and the local scene list were preserved. The unchanged suite passed 75/75 in an isolated project assembled from M4 tracked files and the M5 changes. The final run is Logs/M5/finalEdit.xml. That includes all 59 earlier tests and 16 new cases.
- The first PlayMode run passed 26/29. Width-only scaling covered simulated room, floor and marker taps in the short Editor viewport. Switching to Expand fixed all three without changing their tests. Logs/M5/play3.xml records 31/31 in the working project, including 29 existing cases. Added flows cover onboarding, restart, toggles, settings, visibility without losing colliders, both languages, exit cancellation and route identity plus unchanged path query count.
- Unity-rendered PNGs in Logs/M5/Captures are local evidence. The 720-wide targets use heights 1280 (9:16), 1560 (9:19.5), 1600 (9:20) and 960 (3:4). Inspect welcome, campus, tall-campus, results-tr, filters-tr, confirmation-tr, origin-tr, floor-tablet, route, overview, settings-tr, exit-tr and loading. The loading image recreates the opaque phase using the saved Canvas and actual translated caption. A separate assertion reads the real transition. These simulations do not emulate OS insets or the hardware keyboard. The synthetic timing tests cover stable, briefly slow, continuously slow, interrupted, invalid and latched samples.

### Honor X8a smoke procedure

1. Use Unity's existing Android profile, Development Build, APK, ARM64 IL2CPP, portrait, minimum API 26, com.wayguide.app and the owner's compression setting. Keep normal debug signing. Do not edit the owner's enabled scene list. Install the local development APK via USB debugging using `adb install -r Builds/Android/WayGuide-M5-development.apk`. Use a fresh test profile for onboarding. Reinstalling with -r retains saved data.
2. Launch in airplane mode. Select Türkçe, check that confirmation is required, then relaunch and verify that the choice persists. Check both system bars, the cutout and rounded corners. Test drag, pinch, bounds, reset and the unsupported library message. Verify campus has no rotation.
3. Search English and Turkish names, professor and code D102. Scroll filters and results with the keyboard open. Test clearing, dismissing the keyboard, inspecting and confirming. Enter the supported map, switch floors, scroll the 3D overview and combine pinch with twist. Check labels, taps and dragging the start marker.
4. Choose origin D301 and destination D102. Start navigation explicitly. Switch between stairs and elevator. Change route style, motion, sensitivity and language. Verify camera, floor and route persist. Test both label settings and haptics on and off, including no repeated vibration during drags. Relaunch and verify the preferences again. Cancel and confirm reset.
5. Exercise Android Back through dialogs, settings, filters, search, pending selection, floor, overview and campus. Cancel exit and then confirm it. Background and resume the app. Measure achieved FPS with Unity Profiler during sustained use, compare the displayed target, and check that loading and resume spikes do not trigger fallback. Record actual device, OS version, thermal state, keyboard, insets and timing separately.

The final isolated PlayMode run also passed 31/31 (Logs/M5/finalPlay.xml). In total 106/106 passed on the three-scene milestone configuration with zero skipped. The isolated project was populated from the tracked M4 project plus M5 application and test assets. The two suites ran with no C# compiler diagnostics. The working project still has the known four-scene assertion mismatch. Logs/M5/Captures/index.html links all 13 local images. Logs, the isolated copy and captures are excluded from Git.

### Android result

The Android development APK built successfully in 11 min 3 s with zero errors and four warnings. Output C:\Users\inven\Desktop\Unity\WayGuide\Builds\Android\WayGuide-M5-development.apk is 49,715,640 bytes (47.41 MiB). SHA-256 CAA0BF4B0226223709EE288B9C6A61F3AE7DEA5D29F2B515E5ECD6F94F554054. Built via BuildPipeline.BuildPlayer with Development and CompressWithLz4HC, preserving the local enabled scenes including Building.unity. The smoke artifact therefore includes local owner content outside the commit. Android SDK aapt confirmed com.wayguide.app, debuggable, ARM64, minimum API 26, target 36, portrait and VIBRATE. INTERNET and a dynamic receiver permission are also declared. M5 adds no network service. Logs/M5/apk.log confirms both direct StringTables, the shared data and both locales were packaged.

Three IL2CPP warnings split large TMP methods into separate C++ files (TMP_TextParsingUtilities initializer and both GenerateTextMesh implementations). Unity Localization warned that Android App Info metadata is unconfigured. Android OS app metadata is not localized. The in-app UI uses directly referenced tables. Startup logs also reported licensing client handshake retries and a D3D12 info queue diagnostic. Batch runs completed. No physical device testing was performed.

## M5.1 verification

Baseline commit 6db86fe05519a764f5316a8a332a0eba5b0fdecb. Verified M5 XML totals of 75 EditMode and 31 PlayMode. The pre-edit Unity recapture passed 31/31 (Logs/M51/before.xml). Final Unity 6000.6.12f1 reports show 86/86 EditMode and 32/32 PlayMode, zero skipped (Logs/M51/finalEdit.xml and finalPlay.xml). All 106 existing tests remained unchanged. The 11 new EditMode cases exercise area math, snap boundaries, navigation states and references. The new PlayMode flow covers setup in either order, inspection, drag ownership, constrained scrolling, route preservation, search, settings and projected limits. C# compilation ended with no diagnostics.

As in M5, the working project includes the owner's fourth enabled scene. The original exact-list assertion requires the three tracked scenes. Run EditMode in an isolated copy using the committed scene list plus the M5.1 assets and tests. PlayMode was run in the actual working project. No scene was removed from the owner's list. An intermediate EditMode compile had an ambiguous SelectionMode import, corrected via the AssetDatabase alias. Initial PlayMode passed 30/32. The camera now waits for scaled layout dimensions before applying clearance, and the synthetic handle gesture uses the restored Canvas after capturing. Both original and new tests passed on rerun.

Logs/M51/index.html contains the 30 reviewed Unity renders and five comparisons. RenderTexture captures use the actual map camera and saved canvases. They simulate 720 × 1280, 1080 × 1920, 1080 × 2340, 1080 × 2400 and 1200 × 1600. Ground-floor captures include 2.5% simulated insets on each side, 6% at top and 4.5% at bottom. The initial review found the ground-floor obstruction, repeated text and visual weight of M5 actions. Later passes corrected an aspect mismatch in the camera, long floor wrapping and tight tablet action spacing. Inspect the selected floor and caption above the moving sheet at both ends of the overview. Automated checks cover geometry and behavior. Visual approval belongs to the owner.

### M5.1 physical-device checklist

1. Install the development build on the authorized test phone with `adb install -r Builds/Android/WayGuide-M5.1-development.apk`. Reinstalling retains settings. Use a fresh test profile for language selection. Enable airplane mode.
2. Check touch targets, system bars, cutout, navigation inset and Turkish labels. Try the search pill, settings and camera reset. Confirm campus gestures remain independent.
3. Enter the supported building. Scroll to the highest and lowest floors while browsing, then with collapsed and expanded routes. Check each label. Use layers and the floor selector. Inspect a room, dismiss, then confirm. Set the origin first and destination first in separate runs. Drag a manual marker, pan, pinch and rotate outside the sheet.
4. Drag slowly and quickly across the midpoint, then drag the body separately. Check that the map stays still. Interrupt with a second finger, Back, settings and background/resume. Verify recovery. Test a shorter display where body scrolling is needed.
5. Search for D102 and D301, filter, clear and confirm. Check keyboard overlap and Back while typing. Check that closing search preserves the route and camera. Switch languages. Verify explicit Navigate, connector choice, endpoint editing and clearing.
6. Compare UI response times and measured FPS during repeated transitions and sheet drags, using Unity Profiler on a development device. Confirm that the target starts at 60 and ordinary transitions do not cause fallback. Test reset and exit confirmations. Record device and OS version separately. Physical testing is outstanding.

### M5.1 Android build

Development APK built in 5 min 17 s with zero errors and five warnings. Local path `C:\Users\inven\Desktop\Unity\WayGuide\Builds\Android\WayGuide-M5.1-development.apk`. Size 69,974,310 bytes (66.73 MiB). Unity used the owner's enabled scene list including Building.unity, IL2CPP ARM64, Development and CompressWithLz4HC. Android SDK inspection confirmed com.wayguide.app, min API 26, target 36, portrait and debuggable. APK Signature Scheme v2 verified. SHA-256 4B2E16BCB42AC19E7D8CF843148157EF060D6BF4C4E925760A5DD1F33D6B6BFB.

Three IL2CPP notices concern large TextMeshPro methods split into dedicated C++ files. Android App Info localization metadata remains unconfigured. Unity also reported a transient orphaned Addressables link.xml.meta during build processing. Neither link.xml nor that sidecar remained after exit. The build retained INTERNET and VIBRATE permissions. No new service was added. Startup logs included licensing and Direct3D diagnostics. The APK includes local owner content and is larger than the M5 artifact. See Logs/M51/apk.log. No device installation or physical test performed.

### M5.1 final corrections — 2026-12-26

Unity 6000.6.12f1 compiled without C# diagnostics. Logs/M51/reviewPlay.xml passed 33/33 in the working project. Logs/M51/reviewEdit.xml passed 86/86 in Logs/M5/Verified with synchronized WayGuide changes and the baseline three-scene list required by FoundationConfigurationTests. Comparing test names to finalEdit.xml and finalPlay.xml confirmed all 118 originals plus DirectoryShowsPlainLocalizedPreviewWithoutResultCount. No skips. Licensing client validation, token update and D3D12 info queue diagnostics persisted at startup. Both runs exited successfully.

Logs/M51/FinalVisualReview.zip includes the gallery and 32 updated PlayMode renders. Confirmed D102 in English and Turkish, Library availability, results, placement and individual browsing. The floor test checks horizontal containment and more than 85% usable width. Both projected overview endpoints passed with expanded sheet across all five inset sizes. Inspected ground labels above the sheet. No device run or new APK. The extra owner Building.unity scene was neither migrated nor validated for this layout.

### M5.1 floor selector

Unity 6000.6.12f1 passed 86/86 EditMode in the synchronized three-scene copy and 34/34 PlayMode in the working project. See Logs/M51/selectorEditMode.xml and selectorPlayMode.xml. SelectorTracksActiveFloorAcrossEntrySwitchAndRebuild checks first entry through SelectFloor, switching, overview re-entry, rebuild and overlay return. Reviewed selector-entry, selector-switch, selector-rebuilt and floor PNGs under Logs/M51/after. Licensing and D3D12 startup diagnostics persisted. No physical device run.

### Same-floor navigation during integration

Unity 6000.6.12f1, isolated prototype suite: 92/92 EditMode and 39/39 PlayMode (Logs/fixSuiteEdit.xml and fixSuitePlay.xml). Added five tests covering cached graph isolation, both directions, best entrance cost, manual starts, unfinished endpoints, duplicate identity and conflicting active agents. Existing multi-floor, disconnected and unavailable-connector cases retained. A disconnected request emitted the expected Editor warning.

Separate real-scene PlayMode probe (Logs/fixReal.xml, fixRealEvidence.txt): 1/1. Invoked the saved Navigate button and checked Session.Route.Cost within 0.01 m. ES0-D01 to ES0-Office01 measured 24.7562 m. The original corridor start (0.9036, 0.0135, -9.1845) to ES0-Office01 measured 23.0193 m and to ES0-D01 measured 1.7370 m. All showed Route ready. First floor still inactive, agent -1, no data, zero connectors. No Android device run. Licensing and D3D12 startup diagnostics persisted.
