# Initial project inspection — 2026-12-09

- Repository and Unity project root: `C:/Users/inven/Desktop/Unity/WayGuide`.
- Branch `main`; initially no commits, with 71 template files already staged.
  Owner approved baseline commit `187348f` before M0 changes.
- Existing unstaged changes: `Assets/TutorialInfo/Icons/URP.png` and
  `ProjectSettings/VersionControlSettings.asset` (Unity Version Control selected).
  Icon bytes are preserved; changing version-control mode to Visible Meta Files is in M0 scope.
  Original settings snapshot and icon hash are retained in ignored `Logs/M0`.
- GitHub origin already configured and preserved; no push or authentication changes.
- Git LFS 3.6.1 installed/configured. Existing .gitattributes tracks FBX, Blender, PSD and
  other binaries; scripts/scenes/prefabs/ordinary assets are text, not LFS.
  Git filters require execution outside this session's restrictive sandbox.
- Unity project and installed Editor both 6000.6.12f1 (`ab2f669eaf9f`); no discrepancy.
- No Editor was using this project before setup; no project lock existed. Unity CLI
  1.0.0-beta.13 is installed and reported 1.3.0 available; it was not upgraded.
- AndroidPlayer, SDK, NDK, OpenJDK and Windows standalone modules exist. Presence alone
  does not prove a successful Android build; see Testing.md for executed checks.
- Template contains SampleScene, InputSystem_Actions and tutorial assets; no application
  code, custom assemblies, tests or documentation existed. These assets are preserved.
- URP 17.6.0 assigned through Mobile/PC quality overrides; Graphics fallback was unassigned.
- uGUI 2.6.0 includes TMP. Input System 1.20.1 with activeInputHandler=1 already selected.
- Test Framework 1.8.0 initially transitive; AI Navigation and Localization absent.
- Initial product was `My project`, default orientation AutoRotation, landscape allowed.
  Force Text already enabled. Android minimum SDK 26, target SDK Auto and ARM64 inherited.
- Existing collab-proxy 2.14.0, Rider 3.1.0 and Visual Studio 2.0.28 are preserved.
  Template Unity modules do not imply implemented networking or telemetry features.
- No Unity MCP or Pipeline package is installed or available. Editor batch mode is used.
- Initial batch log includes headless graphics/environment messages; no pre-existing project
  test suite existed. Tests and final verification are recorded separately in Testing.md.
