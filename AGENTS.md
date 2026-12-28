# WayGuide implementation instructions

## 3. Permanent development rules

These rules apply to this milestone and all future milestones.

### Architecture

- Use modular, maintainable and extensible architecture.
- Follow separation of concerns and single-responsibility principles.
- Avoid monolithic scripts, unnecessary abstractions and overengineering.
- Use appropriate C# namespaces and Assembly Definitions.
- Use strongly typed references and data structures where practical.
- Use Inspector-configurable serialized fields instead of hardcoded values.
- Use C# events and UnityEvents where appropriate.
- Avoid unnecessary global state and excessive singleton usage.
- Avoid unnecessary per-frame allocations and expensive Update operations.
- Do not introduce temporary workarounds that compromise the approved architecture.
- Report architectural blockers rather than silently changing requirements.

### Unity scenes, prefabs and UI

This is a strict requirement:

- All static scene objects must exist as saved, editable Unity GameObjects.
- All static UI must exist as editable Canvas hierarchies or prefabs.
- Use Unity uGUI and TextMeshPro for runtime interfaces.
- Do not use UI Toolkit for runtime application UI.
- Editor-only tooling may use appropriate Unity Editor GUI technologies.
- Do not generate static application UI, buildings, floor geometry or scene hierarchies at runtime.
- One-time Editor scripts are permitted to create, configure and save scene objects, prefabs and assets.
- Runtime instantiation of existing editable prefabs is permitted for genuinely dynamic content, such as search results, markers and floor selector entries.
- Runtime generation of calculated navigation paths is permitted.
- Any placeholder geometry must be easily replaceable through the Unity Editor.
- Do not require code changes when replacing placeholder models or adding supported buildings.

### Packages and dependencies

- Only install explicitly approved packages.
- Do not introduce third-party packages, frameworks, paid assets or external services without approval.
- Verify package compatibility with the actual Unity Editor version.
- Do not unnecessarily upgrade existing compatible packages.
- Do not introduce networking, authentication, cloud databases or online dependencies.

### Development workflow

- Inspect the repository and existing project before modifying anything.
- Preserve existing user work.
- Do not overwrite or delete unrelated files.
- Keep changes within the assigned milestone.
- Maintain documentation and a development log.
- Perform compilation and relevant automated tests.
- Clearly distinguish verified results from assumptions.
- Report all blockers, warnings, incomplete requirements and limitations.
- Create a local Git commit after successful milestone completion.
- Push successfully verified milestone commits to the configured main branch. Never force-push, rewrite published history, change remotes/authentication, or destructively resolve divergence. Preserve local work and report push failures.
- Never expose or store authentication tokens or credentials.
- Stop after completing the assigned milestone and wait for approval.


## Repository workflow

- Current approved scope is M5.1 only under Docs/Milestone51Brief.md. M5 baseline is 6db86fe05519a764f5316a8a332a0eba5b0fdecb. M5.1 requires explicit owner visual acceptance before any milestone commit or push. Obtain explicit owner approval before M6.
- Read Docs/Requirements.md, Docs/Architecture.md, Docs/TechnicalDecisions.md and Docs/DevelopmentLog.md before work.
- Inspect Git status and existing assets first. Preserve unrelated work and metadata. Never change Unity versions without approval.
- Use Unity 6000.6.12f1, URP, C#, Android-first portrait and Windows development; all application features must work offline.
- Approved direct dependencies: URP, uGUI (including TMP), Input System, AI Navigation, Localization and Test Framework. Preserve compatible existing packages. No Cinemachine, third-party frameworks or services.
- Owner exception dated 2026-12-09: Localization may bring required Addressables, Newtonsoft JSON and their resolution dependencies for offline localization only. No remote content or Addressables scene-loading framework.
- Use WayGuide feature namespaces; runtime must not reference Editor assemblies. Add assemblies only at meaningful boundaries.
- Generate scenes/assets with explicit Editor tools when useful; all static content must remain saved and editable. Never generate static UI or scene geometry at runtime.
- Bootstrap stays loaded; load/unload content scenes additively. Do not silently replace this architecture with persistent singleton objects.
- Keep navigation coordinates independent from presentation transforms and enforce per-floor NavMesh query isolation in all navigation work.
- Compile using the installed Editor, run relevant EditMode/PlayMode tests, inspect logs and serialized references, then review the diff. Static inspection is not compilation.
- Report actual test counts and failures. Do not call a milestone complete if critical verification is unavailable.
- Commit only relevant verified milestone work, then push to configured main (owner authorization in Docs/Milestone4Brief.md continues automatic commit/push). Never force-push, rewrite published history, change remotes/authentication, or commit credentials/generated files. Preserve the owner Android compression change outside milestone commits.
- Update the development log and testing evidence at each milestone. Stop at the assigned milestone boundary.


## Map interface

- Follow Docs/UIDesignGuide.md. Preserve measured safe-area and sheet clearance, test both scroll limits, inspect actual English and Turkish Unity renders and keep the design guide synchronized.

## Permanent readability and documentation standards

- Organize scripts by feature/system responsibility; separate runtime, Editor and tests. Use
  consistent namespaces and descriptive filenames matching the primary class. Avoid generic
  utility collections, speculative frameworks and unused abstractions.
- Use descriptive class, method, variable and serialized-field names, consistent C# conventions
  and intent-revealing names. Avoid unexplained abbreviations.
- Keep methods focused. Extract complex operations into named methods when this helps the
  reader, reduce deep nesting where practical, and keep dependencies explicit. Do not add
  interfaces, inheritance, patterns or indirection without a concrete requirement.
- Explain why: assumptions, coordinate conversions, non-obvious Unity behavior, calculations,
  algorithm steps, edge cases, input-state transitions, performance decisions and architectural
  restrictions. Add concise class explanations to significant components, method explanations
  for complex operations and XML documentation for useful public/reusable APIs. Avoid comments
  repeating obvious code; update explanations whenever behavior changes.
- Avoid unexplained hardcoded tuning values. Expose useful application settings through existing
  Inspector components or suitable configuration assets, with logical headers, useful tooltips,
  units and valid ranges. Make configuration discoverable without unrelated source reading.
- Write implementations a software engineering student can follow, modify and explain.
  Explain correct algorithms rather than replacing them with inaccurate simplifications.
  Avoid complexity without practical benefit; the owner must be able to maintain the project.
- Maintain Docs/CodeGuide.md whenever a milestone introduces, removes or substantially changes
  a system. Maintain Docs/ConfigurationGuide.md whenever important Inspector settings change.
  Keep both synchronized with actual code, paths, units and workflows in every milestone;
  never postpone this documentation until final submission.
