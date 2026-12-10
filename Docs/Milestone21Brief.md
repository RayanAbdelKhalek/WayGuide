# WayGuide — Milestone 2.1: Camera Improvements and Code Maintainability

## 1. Authorization

Milestone 2 has been manually verified and explicitly approved by the project owner.

Approved M2 commit:

`494551f30f62cd214565b1f68ec09fbbaeefe7c5`

Previous verification:

- 29 EditMode tests passed.
- 18 PlayMode tests passed.
- 47 total passing tests.
- Successfully pushed to main.

You are authorized to implement Milestone 2.1 only.

This is an intermediate refinement milestone before M3.

Do not begin M3.

Read AGENTS.md and all relevant existing project documentation before making changes.

Preserve all approved M0, M1 and M2 functionality.

## 2. Objectives

Milestone 2.1 has four objectives:

1. Introduce camera rotation exclusively in individual floor mode.
2. Improve desktop mouse-wheel zoom responsiveness.
3. Review and improve existing code readability, organization and configuration discoverability.
4. Establish permanent maintainability and documentation requirements for all future milestones.

The project owner is a software engineering student who must understand, modify and explain the application's implementation during a university course presentation.

Code readability, discoverability and maintainability are therefore explicit project requirements.

## 3. Initial inspection

Before implementation:

- Verify the repository state and approved M2 commit.
- Inspect existing camera and input components.
- Identify how camera sensitivity is currently configured.
- Inspect camera focus, panning, zoom and coordinate calculations.
- Inspect touch gesture interpretation.
- Inspect the existing runtime and Editor script organization.
- Identify duplicated logic, unnecessary abstractions, oversized responsibilities, unclear naming and insufficient documentation.
- Inspect existing Inspector configuration.
- Inspect the current test suite.
- Preserve unrelated project-owner changes.

Do not assume the existing architecture needs replacement.

Identify actual problems before refactoring.

Do not introduce new packages.

## 4. Individual floor camera rotation

Implement horizontal orbital camera rotation exclusively in individual floor mode.

### Rotation behavior

- Support continuous 360-degree horizontal rotation.
- Rotate around the current camera focus point.
- Preserve the existing configured viewing inclination.
- Preserve the current zoom level during rotation.
- Do not introduce vertical orbit rotation.
- Do not introduce camera roll.
- Keep the floor model stationary.
- Do not rotate navigation geometry.
- Do not rotate floor presentation roots to simulate camera rotation.
- Do not recalculate navigation routes when rotating the camera.

The purpose of rotation is to allow users to inspect navigation routes that may be visually obstructed by walls.

The existing approximate 60-degree viewing inclination must remain configurable.

### Desktop controls

- Left mouse button dragging continues to pan.
- Mouse wheel continues to zoom toward the cursor.
- Right mouse button dragging rotates the camera horizontally.
- Right mouse dragging must not trigger room selection.
- Right mouse dragging must not move navigation markers.
- Right mouse dragging must not simultaneously pan the camera.

Expose independent mouse rotation sensitivity.

Use horizontal mouse movement to determine horizontal rotation.

### Touch controls

- One-finger dragging continues to pan.
- Two-finger pinching continues to zoom.
- Two-finger twisting rotates the camera horizontally.

Support simultaneous pinch zoom and twist rotation.

Use the change in angle between the two touch positions to calculate rotation.

Handle angular wraparound correctly.

Do not introduce sudden camera jumps when:

- A second finger touches the screen.
- One finger is released.
- Finger ordering changes.
- A gesture is interrupted.
- The application loses focus.
- The camera interaction mode changes.

Expose independent touch rotation sensitivity.

Use appropriate configurable gesture thresholds to prevent unintended rotation caused by minor finger movement during pinch zoom.

### Mode restrictions

Rotation must remain disabled in:

- Campus mode.
- 3D floor overview mode.
- Loading transitions.
- Other states that already block camera interaction.

Do not change the existing overview layout or scrolling behavior.

### Camera behavior after rotation

Ensure that:

- Panning remains intuitive relative to the current camera orientation.
- Zoom continues to target the cursor or touch midpoint correctly.
- World raycasts remain accurate.
- Room selection remains accurate.
- Origin placement remains accurate.
- Marker dragging remains accurate.
- Camera movement boundaries remain valid.
- Route rendering remains correct.

Preserve the existing camera-state behavior where applicable.

If per-floor camera state is already retained, include the rotation angle in that state.

When returning to the overview, restore its fixed orientation.

When entering a floor without a previously retained camera state, use its configured default orientation.

## 5. Mouse-wheel zoom responsiveness

The project owner reports that the current desktop mouse-wheel zoom sensitivity is excessively low.

Inspect the implementation and determine the cause.

Check for:

- Incorrect scroll delta normalization.
- Unnecessary frame delta multiplication.
- Incorrect sensitivity scaling.
- Excessive smoothing.
- Configuration values that are too low.
- Differences between mouse-wheel and touch-pinch input units.

Correct the underlying issue rather than simply applying an unexplained large multiplier.

Requirements:

- Mouse-wheel zoom should feel responsive with ordinary desktop mouse hardware.
- Preserve cursor-centered zoom.
- Preserve minimum and maximum zoom limits.
- Preserve frame-rate-independent behavior.
- Keep mouse-wheel sensitivity independent from touch-pinch sensitivity.
- Do not modify floor overview scrolling sensitivity as an unintended side effect.
- Maintain separate campus and individual floor configuration where appropriate.

Choose a sensible provisional default based on actual implementation behavior.

Document the previous and updated values or calculations.

Do not claim physical mouse usability has been verified if only synthetic input was tested.

## 6. Camera configuration discoverability

Inspect and improve the existing camera configuration.

Reuse existing configuration assets and components where appropriate.

Do not create a second competing camera settings architecture.

Organize relevant Inspector fields into clearly labeled sections, such as:

- General.
- Panning.
- Zoom.
- Rotation.
- Smoothing and inertia.
- Movement boundaries.

Expose relevant settings, including:

- Mouse pan sensitivity.
- Touch pan sensitivity.
- Mouse-wheel zoom sensitivity.
- Touch pinch sensitivity.
- Mouse rotation sensitivity.
- Touch rotation sensitivity.
- Rotation smoothing.
- Gesture thresholds.
- Minimum and maximum zoom.
- Viewing angle.
- Default horizontal orientation.
- Pan smoothing and inertia.
- Movement boundaries.

Use descriptive serialized field names, Inspector headers and useful tooltips.

Use appropriate validation attributes where applicable.

Preserve independent configuration for campus and individual floor modes.

Avoid exposing implementation internals that are not useful configuration options.

The project owner must be able to locate and adjust camera sensitivity without searching through source code.

Document the exact Unity hierarchy location, component or asset, and Inspector field names.

## 7. Existing codebase maintainability review

Review all project-owned scripts under Assets/WayGuide.

Exclude Unity package source, generated code and unrelated third-party assets.

Inspect both runtime and Editor code.

Evaluate:

- Folder organization.
- Namespace organization.
- Class responsibilities.
- Script and class naming.
- Method and variable naming.
- Dependency relationships.
- Configuration discoverability.
- Duplicate logic.
- Unnecessary abstractions.
- Dead or unused code.
- Excessively complex methods.
- Missing explanations of important algorithms.
- Inspector readability.
- Error handling and validation.

Perform targeted improvements where justified.

Do not rewrite working systems merely to impose a different coding style.

Do not perform a broad architectural replacement.

Do not change approved behavior during readability refactoring.

Do not split scripts into unnecessary tiny classes simply to reduce line counts.

Do not merge unrelated systems into large monolithic scripts.

Prefer the simplest maintainable implementation that satisfies the existing requirements.

Preserve Unity asset references, serialized data, component bindings and scene configuration during refactoring.

Preserve .meta files and GUIDs when moving or renaming assets.

Use serialization migration attributes where necessary.

If a major structural problem requires a risky redesign, document it and request approval instead of performing the redesign silently.

## 8. Permanent code readability standards

Update AGENTS.md to establish the following permanent standards for all future milestones.

### Organization

- Organize scripts by clear feature or system responsibilities.
- Keep runtime, Editor and test code appropriately separated.
- Use consistent namespaces.
- Use descriptive filenames matching their primary class responsibilities.
- Avoid unnecessary generic utility collections.
- Avoid speculative frameworks and unused abstractions.

### Naming

- Use descriptive names for classes, methods, variables and serialized fields.
- Avoid unexplained abbreviations.
- Follow consistent C# naming conventions.
- Prefer names that communicate intent rather than implementation details alone.

### Methods and responsibilities

- Keep methods focused on understandable operations.
- Extract complex logic into clearly named methods when it improves readability.
- Avoid deeply nested conditional logic where practical.
- Avoid unnecessary indirection.
- Do not introduce interfaces, inheritance or design patterns without a practical reason.
- Keep dependencies understandable and explicit.

### Comments and documentation

Add useful comments wherever the implementation would otherwise be difficult to understand.

Use comments to explain:

- Why an operation is necessary.
- Why a particular implementation strategy was selected.
- Important assumptions.
- Coordinate-space conversions.
- Non-obvious Unity API behavior.
- Complex calculations.
- Algorithm steps.
- Edge cases.
- Input-state transitions.
- Performance-sensitive decisions.
- Important architectural restrictions.

Add concise class-level explanations to significant project-owned components.

Use XML documentation for important public APIs and reusable methods where useful.

Add method-level explanations for complex operations.

Do not add redundant comments that merely repeat obvious code.

Keep comments accurate when modifying implementation.

### Configuration

- Avoid unexplained hardcoded values.
- Expose frequently adjusted application settings through appropriate Inspector fields or configuration assets.
- Group related configuration logically.
- Use meaningful tooltips.
- Document units and valid ranges where relevant.
- Ensure the project owner can discover configuration without reading unrelated source files.

### Presentation readiness

Write code that a software engineering student can reasonably follow and explain.

Do not deliberately oversimplify correct algorithms, but explain their implementation clearly.

Avoid unnecessary engineering complexity that does not benefit the project's actual requirements.

The project owner must remain capable of understanding and maintaining the application without depending entirely on Codex.

## 9. Priority systems for code explanations

Pay particular attention to documenting the existing implementation of:

### Application lifecycle

- Bootstrap startup.
- Persistent services.
- Additive scene loading.
- Loading screen behavior.
- Scene cleanup.
- Camera state restoration.

### Camera and input

- Tap-versus-drag classification.
- Mouse and touch input interpretation.
- Pinch calculations.
- Twist rotation calculations.
- Cursor-centered zoom.
- Camera-relative panning.
- Camera boundaries.
- Smoothing and inertia.
- Interaction mode restrictions.

### Floor presentation

- Floor ordering.
- Projected-bounds layout.
- Automatic non-overlapping separation.
- Overview scrolling.
- Individual floor selection.
- Navigation and presentation transform separation.

### Navigation

- Per-floor NavMesh configuration.
- Unique agent-type isolation.
- NavMesh query filtering.
- Endpoint sampling and validation.
- Connector graph construction.
- Horizontal and vertical edge costs.
- Dijkstra's algorithm.
- Multiple room entrance evaluation.
- Staircase and elevator preferences.
- Elevator fallback.
- Fixed path caching.

### Navigation session and rendering

- Pending and confirmed endpoints.
- Navigation state transitions.
- Route invalidation.
- Floor-local route storage.
- Route renderer placement.
- Marker placement.
- Shader-based solid, dashed and arrow patterns.
- Session cleanup.

Document the actual implementation, not a generic explanation of how such a system could work.

## 10. Code Guide

Create:

`Docs/CodeGuide.md`

This document must be understandable to the project owner and useful for university presentation preparation.

Include:

1. High-level application architecture.
2. Project folder structure.
3. Main runtime systems.
4. Main Editor systems.
5. Important script inventory.
6. Each important script's purpose and responsibilities.
7. Important dependencies between scripts.
8. Application startup execution flow.
9. Campus-to-building transition flow.
10. Camera input processing flow.
11. Floor overview and individual floor behavior.
12. Navigation endpoint selection flow.
13. Complete route calculation flow.
14. Route visualization flow.
15. Important algorithms and why they were selected.
16. Important architectural decisions and their tradeoffs.
17. Common code modification examples.
18. How to locate the relevant code when investigating a feature.

Use actual filenames, class names and project-relative paths.

Use concise diagrams or Mermaid diagrams where they improve understanding.

Include a section explaining the core implementation in straightforward language suitable for preparing a university project presentation.

Do not produce generic programming tutorials unrelated to WayGuide.

The document must reflect the actual current codebase.

## 11. Configuration Guide

Create:

`Docs/ConfigurationGuide.md`

Provide a practical reference for modifying the application through Unity.

For each important configuration, identify:

- Scene or asset location.
- GameObject or configuration asset.
- Component name.
- Inspector section.
- Exact field name.
- Purpose.
- Units or valid range where applicable.
- Expected effect of increasing or decreasing the value.
- Whether rebaking or other additional steps are required.

Include configuration for:

- Campus camera.
- Individual floor camera.
- Mouse-wheel zoom.
- Touch pinch zoom.
- Camera rotation.
- Panning.
- Smoothing and inertia.
- Camera boundaries.
- Floor overview spacing.
- Overview scrolling.
- Scene transition durations.
- Building definitions.
- Floor definitions.
- NavMesh agent settings.
- Endpoint snapping tolerance.
- Room entrances.
- Staircase and elevator connections.
- Connector traversal costs.
- Route width and height offset.
- Route colors.
- Route animation.
- Navigation markers.

Begin with a quick-reference section covering the most frequently adjusted settings.

The mouse-wheel sensitivity setting must be particularly easy to locate.

Do not invent configuration fields that do not exist.

## 12. Permanent documentation maintenance

Update AGENTS.md to require that future milestones maintain both:

- Docs/CodeGuide.md
- Docs/ConfigurationGuide.md

Whenever a milestone introduces, removes or substantially modifies a system, update the corresponding documentation.

Whenever a milestone introduces or changes an important Inspector setting, update the Configuration Guide.

Documentation must remain synchronized with the implementation.

Do not postpone documentation until the final submission milestone.

## 13. Testing

Preserve and rerun all existing M0, M1 and M2 tests.

Add appropriate tests for the new functionality.

Cover:

- Horizontal orbital rotation.
- Preservation of camera focus and zoom during rotation.
- Rotation angle wraparound.
- Right-mouse rotation input.
- Two-finger twist interpretation.
- Simultaneous pinch and twist.
- Gesture transitions without sudden jumps.
- Rotation disabled in campus mode.
- Rotation disabled in overview mode.
- Rotation disabled during blocked interactions.
- Camera-relative panning after rotation.
- Cursor-centered zoom after rotation.
- Mouse-wheel sensitivity configuration.
- Room selection after rotation.
- Origin placement after rotation.
- Route stability during camera rotation.
- Correct overview orientation after leaving individual floor mode.

Use deterministic tests where practical.

Verify that readability refactoring does not break existing functionality.

Do not remove, weaken or skip existing tests merely to obtain a passing result.

The previously reported local Unity Version Control override may conflict with an existing M0 assertion.

Preserve unrelated project-owner settings and report any configuration-dependent test results transparently.

Do not silently overwrite unrelated user settings.

## 14. Manual verification

Provide clear instructions for verifying:

- Right-click dragging rotates an individual floor camera.
- Rotation can complete a full 360-degree orbit.
- Camera inclination remains stable.
- Camera focus remains stable.
- Mouse-wheel zoom is noticeably more responsive.
- Panning remains intuitive after rotation.
- Room selection works after rotation.
- Origin marker placement and dragging work after rotation.
- Existing routes remain correctly positioned.
- Previously obstructed routes can be inspected from another angle.
- Returning to overview restores the fixed overview orientation.
- Campus rotation remains disabled.
- Overview rotation remains disabled.
- Inspector settings are easy to locate and modify.
- Existing navigation functionality remains operational.

Explain how to verify touch rotation and simultaneous pinch zoom on Android.

Clearly distinguish synthetic touch testing from physical-device testing.

## 15. Scope restrictions

Do not implement:

- M3 directory or search functionality.
- Complete Building Manager tools.
- Final settings UI.
- Complete localization.
- Final visual theme.
- New navigation algorithms.
- Route smoothing.
- Automatic camera occlusion handling.
- Wall transparency systems.
- Automatic camera rotation.
- New third-party dependencies.

Do not change the approved navigation architecture.

Do not perform unrelated UI redesigns.

Do not introduce unnecessary systems merely to demonstrate code organization.

## 16. Acceptance criteria

M2.1 is complete only when:

- Individual floor camera rotation works.
- Desktop right-click rotation works.
- Touch twist rotation is implemented and tested where possible.
- Pinch zoom and twist can operate simultaneously.
- Campus and overview rotation remain disabled.
- Mouse-wheel zoom responsiveness is improved.
- Mouse and touch sensitivity settings are independently configurable.
- Important camera settings are easy to locate.
- Existing navigation and camera functionality remains operational.
- Existing project-owned code has been reviewed for readability.
- Targeted maintainability improvements are implemented where justified.
- Important complex code contains useful explanations.
- Existing serialized references remain intact.
- CodeGuide.md accurately documents the implementation.
- ConfigurationGuide.md accurately documents available settings.
- AGENTS.md contains permanent maintainability requirements.
- Existing and new automated tests pass under the documented valid configuration.
- No unapproved packages or future milestone features are introduced.
- All limitations and implementation decisions are reported.

## 17. Git workflow

Follow the project owner's previously approved automatic commit and push authorization.

Use the following commit summary:

`feat: improve floor camera controls and code maintainability (M2.1)`

Write a concise and accurate commit description based on the actual completed changes.

Include:

- Individual floor camera rotation.
- Mouse-wheel zoom improvements.
- Actual readability and configuration improvements.
- New documentation.
- Actual automated verification results.

Do not claim changes or verification that did not occur.

Stage only relevant milestone changes.

Preserve unrelated project-owner changes.

Push the successfully verified commit to main.

Do not force-push or rewrite published history.

## 18. Required completion report

Provide a structured report containing:

1. Initial inspection findings.
2. Camera rotation implementation.
3. Desktop and touch gesture behavior.
4. Identified cause of low mouse-wheel zoom sensitivity.
5. Zoom improvements and updated configuration values.
6. Exact Unity Inspector location for changing mouse-wheel sensitivity.
7. Exact Inspector locations for rotation sensitivity.
8. Existing codebase maintainability findings.
9. Scripts refactored and reasons for each significant change.
10. Important comments and documentation added.
11. Any scripts or assets moved or renamed.
12. Permanent AGENTS.md changes.
13. CodeGuide.md and ConfigurationGuide.md locations.
14. Compilation results.
15. Existing and new automated test results.
16. Manual verification instructions.
17. Known limitations and unresolved maintainability concerns.
18. Decisions made without explicit project-owner guidance.
19. Git commit hash, summary and complete description.
20. Git push result.
21. Final milestone status.

Stop after completing M2.1.

Do not begin M3 without explicit approval.

Begin by inspecting the existing implementation and documentation.
