# Development log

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
