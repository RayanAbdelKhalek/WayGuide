# WayGuide — Milestone 1: Campus and Building Interaction

## 1. Authorization and context

Milestone 0 has been manually verified and explicitly approved by the project owner.

Approved M0 commit: `0da403f`.

You are authorized to implement Milestone 1 only.

Before modifying anything, read:

- AGENTS.md
- README.md
- Docs/Requirements.md
- Docs/Architecture.md
- Docs/TechnicalDecisions.md
- Docs/DevelopmentRoadmap.md
- Docs/DevelopmentLog.md
- Docs/Testing.md
- Docs/IntegrationGuide.md

Inspect the existing implementation and reuse the established architecture. Do not recreate working M0 systems unnecessarily.

All previously approved requirements and permanent development restrictions remain applicable.

Do not begin Milestone 2 without explicit approval.

## 2. Milestone objective

Implement a functional interactive 3D campus and building exploration prototype.

At the end of this milestone, users must be able to:

1. Launch the application into the campus.
2. Pan and zoom around the campus.
3. Select supported and unsupported buildings.
4. Enter a supported building through an asynchronous scene transition.
5. Scroll through an actual 3D overview of its floors.
6. Select a floor by tapping its geometry or name.
7. Pan and zoom within the selected floor.
8. Switch directly between individual floors using a vertical floor selector.
9. Return to the floor overview.
10. Return to the campus with its previous camera state restored.

Use temporary, replaceable placeholder geometry.

Do not implement indoor navigation, room search or the complete POI directory during this milestone.

## 3. Initial inspection

Before implementation:

- Verify the repository state and approved M0 baseline.
- Inspect existing startup and scene-loading components.
- Inspect the current runtime, Editor and test assemblies.
- Verify that existing packages remain compatible.
- Identify any unexpected user changes and preserve them.
- Inspect the previously reported template icon Git LFS normalization difference.

Resolve the icon normalization difference only if this can be done without changing the original asset bytes or rewriting Git history. Keep unrelated normalization changes separate from the M1 feature commit where appropriate. Report any unresolved issue.

Do not reinstall packages unnecessarily.

Do not add dependencies without approval.

The Addressables, Newtonsoft JSON and Scriptable Build Pipeline dependencies already resolved through approved Unity packages are permitted. Do not introduce an independent Addressables-based architecture.

## 4. Placeholder campus

Populate the existing Campus scene with a simple, editable placeholder campus.

Include:

- A ground or terrain surface.
- One supported placeholder building.
- One unsupported placeholder building.
- Basic visual differentiation between buildings.
- Building labels.
- Appropriate selection colliders.
- A camera and suitable lighting using the existing scene architecture.

Use simple geometry and lightweight URP-compatible materials.

All static geometry, labels, colliders and UI must be saved scene objects or editable prefabs.

One-time Editor setup scripts are permitted.

Do not generate the static campus at runtime.

The placeholder campus is intended to verify functionality, not represent the final Near East University campus accurately.

Do not spend excessive time modeling or decorating placeholder assets.

### Building configuration

Create the minimum reusable building configuration necessary for campus interaction.

Each building must support:

- Stable building identifier.
- Display name.
- Supported or unsupported status.
- Target scene reference for supported buildings.
- Selection collider references.
- Label anchor.
- Configurable visual selection feedback.

Use an appropriate serialized data or component structure compatible with the approved future building directory architecture.

Avoid duplicating building identity across unrelated systems.

Adding another supported building should primarily require scene and data configuration, not modification of the selection or loading algorithms.

Do not implement the complete room directory yet.

## 5. Camera and input architecture

Implement reusable camera interaction components using the new Input System.

Separate input interpretation from camera movement logic where practical.

Campus and individual floor views should reuse appropriate camera behavior without requiring duplicated implementations.

Overview scrolling is a separate interaction mode.

### 5.1 Camera configuration

- Perspective bird's-eye camera.
- Initial viewing angle approximately 60 degrees above the horizontal.
- Inspector-configurable viewing angle.
- No user-controlled camera rotation.
- Configurable minimum and maximum zoom.
- Configurable panning sensitivity.
- Configurable zoom sensitivity.
- Configurable inertia and smoothing.
- Editable rectangular movement boundaries.
- Independent campus and individual floor configurations.

The architecture should permit future changes to camera projection and viewing angle without rewriting unrelated systems.

Use appropriate camera framing based on configured content bounds.

Initially frame the entire campus.

### 5.2 Mobile input

Implement:

- One-finger dragging to pan.
- Two-finger pinch zoom.
- Pinch zoom centered toward the midpoint between the fingers.
- Tap detection for selecting world objects.
- Configurable drag and tap thresholds.

Correctly distinguish taps, drags and pinch gestures.

Do not trigger object selection when completing a drag or pinch.

Handle transitions between one-finger and two-finger gestures without abrupt camera jumps.

Do not implement twist rotation.

### 5.3 Desktop input

Implement:

- Left mouse button dragging to pan.
- Mouse wheel zoom toward the cursor.
- Left-click selection when movement remains within the tap threshold.

Do not implement WASD or arrow-key panning.

### 5.4 Input quality

Camera interaction must be:

- Frame-rate-independent.
- Resolution-independent.
- Responsive across portrait phones and tablets.
- Compatible with UI input blocking.
- Protected against accidental selection during camera transitions.

Interactions beginning on blocking UI must not simultaneously manipulate or select world objects.

Prevent stale gesture state when switching scenes, changing camera modes or interrupting input.

### 5.5 Camera reset

Provide an editable Canvas button that restores the campus camera to its initial framing.

Use a simple animated reset.

Block conflicting world interactions while the reset animation is running.

## 6. Campus building selection

Implement world-space building selection using appropriate raycasting and layer filtering.

### Supported buildings

When a supported building is tapped:

- Provide pressed-state visual feedback.
- Provide an outline or equivalent approved selection-outline effect.
- Begin the building-entry transition immediately after a valid tap.
- Prevent repeated transition requests.

Do not require a separate confirmation button.

### Unsupported buildings

When an unsupported building is tapped:

- Provide appropriate selection feedback.
- Display an editable UI message indicating that the indoor map is unavailable.
- Remain in the campus scene.
- Do not attempt to load an unsupported scene.

The message must be dismissible or disappear after a configurable duration.

### Building labels

- Labels must remain readable from the intended camera angle.
- Use billboard behavior where appropriate.
- Labels must be associated with their building.
- Prepare label visibility for future persistent settings integration.
- Do not implement the full settings screen yet.

Selection effects must not permanently modify shared materials or create unnecessary material instances.

Do not introduce a third-party outline package.

If the desired outline effect is disproportionately expensive or complex, implement a lightweight alternative that preserves clear selection feedback and document the limitation.

## 7. Scene transitions and persistent loading

Extend the existing M0 Bootstrap architecture rather than replacing it.

The Bootstrap scene must remain loaded.

Campus and building content scenes must be loaded and unloaded asynchronously as appropriate.

### Entering a building

Implement:

1. Capture the current campus camera state before the entry animation.
2. Perform a short configurable zoom toward the selected building where practical.
3. Fade into a blocking loading screen.
4. Load the selected building scene asynchronously.
5. Unload the Campus scene.
6. Activate the building's initial 3D floor overview.
7. Fade out the loading screen.
8. Restore user interaction.

The loading screen must be a saved, editable Canvas hierarchy associated with persistent application infrastructure.

Do not generate its static hierarchy at runtime.

Loading must not be cancellable.

Prevent concurrent or duplicate scene transition requests.

### Returning to campus

Implement:

1. Block world interaction.
2. Display the loading screen.
3. Load the Campus scene.
4. Unload the building scene.
5. Restore the captured campus camera position and zoom.
6. Hide the loading screen.
7. Restore interaction.

Provide an editable back control.

Prepare the scene lifecycle for future navigation-session cleanup without implementing navigation-session mechanics prematurely.

### Scene lifecycle safeguards

Ensure that transitions do not leave:

- Multiple active main cameras.
- Multiple active AudioListeners.
- Duplicate EventSystems.
- Duplicate persistent services.
- Stale references to unloaded scenes.
- Duplicate input subscriptions.

Handle scene-loading failures gracefully.

A failed transition must not leave the application permanently blocked behind a loading screen.

Document the recovery behavior.

## 8. Placeholder building

Populate the existing Building_Prototype scene with three editable placeholder floors:

- Ground floor.
- First floor.
- Second floor.

Use simple geometry representing recognizable indoor layouts:

- Floor surfaces.
- Corridors.
- Rooms.
- Door openings.
- Staircase areas.

Each floor should have a distinct enough layout to make floor switching visually obvious.

Include some variation in floor dimensions or model bounds to verify that the overview is not dependent on identical floor geometry.

Use consistent approximate physical scale.

Do not implement actual NavMesh baking or connector graph logic during this milestone.

The real building will eventually have four floors, but the prototype must contain three.

Do not hardcode the number of floors.

### Floor configuration

Each floor must support:

- Stable internal identifier.
- Display name.
- Configurable ordering or level index.
- Model root reference.
- Presentation root reference.
- Selection collider references.
- Floor label anchor.
- Configurable framing or bounds information.

Use an extensible hierarchy that supports future POI objects, markers, room labels and route renderers.

Preserve a clear distinction between:

- Building configuration.
- Fixed navigation coordinate space.
- Movable floor presentation space.

The navigation coordinate architecture must not depend on the current visual arrangement of floors.

Do not move future navigation geometry or navigation roots when rearranging floor presentation objects.

Document the intended coordinate conversion approach for M2.

## 9. Actual 3D floor overview

This is a central requirement of M1.

Entering the building must initially display the 3D floor overview.

The overview must use the actual 3D floor models.

It must not use:

- RenderTextures.
- Floor thumbnails.
- Flat preview images.
- UI cards containing floor previews.
- Canvas ScrollRect as the floor visualization mechanism.
- Additional cameras for rendering individual floor previews.

### 9.1 Visual arrangement

Arrange floor presentation roots vertically on screen, similarly to an exploded building view.

Requirements:

- Highest floor at the top.
- Ground floor at the bottom.
- Floor models do not visually overlap.
- Floor separation is calculated automatically.
- Separation accounts for actual projected model bounds.
- Gap between floors is configurable through the Inspector.
- Layout adapts to different floor dimensions.
- Layout supports different floor counts.
- Layout accommodates different portrait aspect ratios.

Do not simply apply an arbitrary fixed world-space Y offset and assume it prevents screen-space overlap.

Choose a stable layout strategy compatible with the perspective camera.

Account for perspective depth, camera movement and floor bounds when ensuring separation.

Validate the layout at multiple portrait aspect ratios and scroll positions.

Do not recalculate expensive bounds or rearrange all floors unnecessarily every frame.

### 9.2 Overview interaction

Implement:

- Free vertical scrolling.
- One-finger vertical drag on mobile.
- Left mouse button vertical drag on desktop.
- Mouse wheel scrolling on desktop.
- Configurable scroll sensitivity and inertia.
- Firm boundaries at both ends.
- No snapping to individual floors.
- No elastic overscroll.
- No pinch zoom.
- No horizontal panning.
- No camera rotation.

All floors must be reachable through scrolling.

Choose and document a deterministic initial scroll position.

Restoring the previous overview scroll position is not required.

### 9.3 Floor selection

Display readable floor names associated with the actual floor models.

Allow users to select a floor by tapping:

- Its actual geometry.
- Its configured selection area.
- Its floor name.

Correctly distinguish floor selection from scrolling.

The floor name must not resemble a large UI card or button containing the model.

Do not display room labels in overview mode.

Navigation lines will be added in M2 and must be able to follow their corresponding floor presentation roots.

## 10. Individual floor mode

When a floor is selected:

- Enter individual floor mode.
- Focus the camera on the selected floor.
- Hide the other floor models.
- Enable the approved pan and zoom controls.
- Frame the selected floor appropriately.
- Display its floor name.
- Display the vertical floor selector.
- Display a control to return to the overview.

The selected floor must use the same underlying visual model as the overview.

Do not create a duplicate set of floor models for the two viewing modes.

Use the presentation hierarchy to support future room labels, selection colliders, markers and route renderers.

Actual room selection and starting-position placement are deferred to M2 and M3 as appropriate.

### Direct floor switching

Implement an editable vertical floor selector similar in behavior to indoor map applications.

Requirements:

- Display available floors in descending order.
- Clearly indicate the active floor.
- Support arbitrary floor counts.
- Allow direct switching without returning to overview.
- Update the camera framing for the newly selected floor.
- Hide the previous floor and display the selected floor.
- Prevent duplicate or stale UI entries.

Use an editable floor selector entry prefab for dynamic floor entries.

Do not hardcode Ground, First and Second floor buttons into application logic.

### Returning to overview

Provide an editable All Floors or equivalent back control.

Restore the overview layout and overview-specific input mode.

Remembering individual floor camera positions is not required.

Smooth transitions between overview and individual floor modes are optional. Implement them only if straightforward and reliable.

Prioritize correct behavior over animation complexity.

## 11. Minimal milestone UI

Create the minimum functional Canvas UI needed to test M1.

Include:

### Persistent UI

- Blocking loading screen.
- Loading indication.
- Transition fade overlay where practical.

### Campus UI

- WayGuide text branding.
- Camera reset control.
- Unsupported-building message.

### Building UI

- Building or floor title.
- Back-to-campus control.
- Vertical floor selector in individual floor mode.
- Return-to-overview control.

Use the approved general visual direction:

- Clean, light interface.
- Rounded floating controls.
- Primary burgundy accent.
- Readable typography.
- Responsive portrait layout.

Use the approved provisional palette where appropriate:

- Primary: #861F41
- Dark primary: #60152E
- Background: #F4F5F7
- Surface: #FFFFFF
- Primary text: #202124
- Secondary text: #70757A
- Border: #DADCE0

The complete theme system, Inter font integration, localization and settings interface are scheduled for M5.

Do not implement them prematurely.

Use existing appropriate TMP resources for temporary text if needed.

All static UI must be editable saved Canvas objects or prefabs.

Support safe-area-aware layout and multiple portrait aspect ratios.

Do not generate static UI through runtime scripts.

## 12. Performance and maintainability

- Keep placeholder geometry lightweight.
- Use appropriate culling.
- Avoid unnecessary cameras and rendering passes.
- Avoid per-frame object searches.
- Avoid unnecessary allocations in input and camera updates.
- Cache relevant component references and calculated bounds.
- Avoid rebuilding floor selector entries every frame.
- Use the existing 60 FPS startup configuration.
- Do not implement automatic frame-rate adaptation yet.

Ensure that the project owner can adjust:

- Camera angle.
- Camera sensitivity.
- Zoom limits.
- Movement boundaries.
- Inertia.
- Floor spacing.
- Overview scroll behavior.
- Transition durations.
- Building and floor references.
- Placeholder model assignments.

Expose these through serialized Inspector fields or appropriate configuration assets.

Use descriptive field names and tooltips where helpful.

## 13. Explicitly excluded from M1

Do not implement:

- NavMesh baking.
- NavMesh path queries.
- Dijkstra routing.
- Staircase or elevator routing.
- Origin and destination navigation logic.
- Route rendering.
- Complete POI directory.
- Professor and room search.
- Fuzzy matching.
- CSV import/export.
- Complete Building Manager Editor window.
- Final settings interface.
- Complete localization.
- Automatic FPS adaptation.
- First-launch language selection.
- Final campus or building assets.
- Android release signing or APK distribution.

Minimal structural preparation for future systems is permitted only where necessary to avoid architectural conflicts.

Do not create speculative frameworks or unused placeholder services.

## 14. Automated testing

Preserve and rerun all existing M0 tests.

Add appropriate EditMode and PlayMode tests covering the new functionality.

Where practical, test:

### EditMode

- Floor ordering.
- Floor configuration validation.
- Overview layout calculations.
- Non-overlapping projected floor bounds.
- Layout behavior with unequal floor dimensions.
- Layout behavior with different floor counts.
- Scroll boundary calculations.
- Camera movement clamping.
- Tap-versus-drag classification.
- Building support configuration.
- Camera state capture and restoration.

### PlayMode

- Bootstrap startup.
- Campus scene loading.
- Supported building entry.
- Unsupported building selection without scene loading.
- Building scene loading and Campus unloading.
- Persistent Bootstrap survival.
- Initial overview activation.
- Floor selection.
- Direct floor switching.
- Return to overview.
- Return to campus.
- Campus camera restoration.
- Duplicate transition prevention.
- Absence of duplicate active cameras and EventSystems after transitions.

Use deterministic tests where possible.

Do not rely exclusively on manual testing.

Do not claim touch behavior has been verified on physical hardware unless it has actually been tested.

## 15. Manual verification instructions

Provide the project owner with specific Unity Editor testing steps.

Include verification for:

- Campus initial framing.
- Mouse panning.
- Cursor-centered zoom.
- Camera movement limits.
- Camera reset.
- Building selection feedback.
- Unsupported-building message.
- Supported-building entry.
- Loading screen.
- Actual 3D floor overview.
- Non-overlapping floors.
- Free vertical scrolling.
- Firm scroll boundaries.
- Floor selection.
- Individual floor panning and zoom.
- Direct floor switching.
- Return to overview.
- Return to campus.
- Campus camera restoration.
- Portrait phone and tablet Game view layouts.
- Inspector editability.
- Console errors and warnings.

Explain how to test touch gestures through available Unity simulation tools if supported.

Clearly distinguish simulated touch testing from physical Android testing.

## 16. Acceptance criteria

M1 is complete only when:

- The approved M0 foundation remains functional.
- The campus contains one supported and one unsupported building.
- Campus camera controls work as specified.
- Building selection works.
- Unsupported buildings display an appropriate message.
- Supported buildings load through the persistent scene architecture.
- The building initially displays an actual 3D floor overview.
- All three placeholder floors are reachable.
- Floors do not visually overlap at tested aspect ratios and scroll positions.
- Overview scrolling is free and bounded.
- Overview pinch zoom is disabled.
- Users can select actual floor geometry or floor names.
- Individual floor mode supports panning and zooming.
- The vertical floor selector works.
- Returning to overview works.
- Returning to campus restores its previous camera state.
- Static scene geometry and UI are editable in Unity.
- The system supports configurable floor counts and replaceable geometry.
- Existing and new automated tests pass.
- No unapproved dependencies are introduced.
- No future milestone functionality is prematurely implemented.
- Documentation is updated.
- All limitations are reported.

If critical verification cannot be completed, report the milestone as Awaiting Verification or Blocked.

## 17. Documentation

Update the relevant existing documentation:

- Architecture.md
- DevelopmentLog.md
- TechnicalDecisions.md
- Testing.md
- IntegrationGuide.md
- DevelopmentRoadmap.md

Document:

- Implemented scene lifecycle.
- Camera and input architecture.
- Building selection configuration.
- Floor hierarchy and presentation architecture.
- Overview layout strategy.
- Placeholder model replacement procedure.
- How to add another floor.
- How to configure another supported building.
- Actual test results.
- Known limitations.
- Decisions made without explicit owner guidance.

Do not overwrite previously approved requirements with implementation shortcuts.

If implementation requires changing an approved requirement, stop and request approval.

## 18. Git workflow

After successful implementation and verification:

- Review the working tree.
- Include only relevant milestone changes.
- Preserve unrelated user changes.
- Create a local Git commit.

Use the following commit summary:

`feat: implement campus and building exploration (M1)`

Include a short commit body describing the functionality actually implemented, along with significant verification results.

Keep the commit body concise, approximately two to four sentences.

Do not include claims about features that were not completed or tests that were not executed.

Do not push to GitHub. The project owner will review and push approved milestone commits to main.

## 19. Required completion report

Provide a structured report containing:

1. Initial inspection findings.
2. Implemented functionality.
3. Important files, scenes and prefabs created or modified.
4. Camera and input architecture.
5. Scene transition architecture.
6. Floor overview layout implementation.
7. Individual floor interaction implementation.
8. Inspector configuration and model replacement instructions.
9. Compilation results.
10. Automated test counts and results.
11. Manual verification instructions.
12. Performance considerations.
13. Known limitations, warnings and blockers.
14. Decisions made without explicit project-owner guidance.
15. Git commit hash, summary and description.
16. Final milestone status.

Stop after completing Milestone 1.

Do not begin Milestone 2.

Begin by inspecting the existing project and approved documentation, then implement the milestone.
