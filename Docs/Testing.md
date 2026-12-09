# Testing and verification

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
