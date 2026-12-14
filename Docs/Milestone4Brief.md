# WayGuide — Milestone 4: Building Manager and Editor Authoring Tools

## 1. Authorization and project state

The project owner has authorized proceeding to Milestone 4.

Approved M3 baseline:

`5d2961eeec7790414ecbd9eef90c5b724e364ab8`

Previous verification:

- 47 EditMode tests passed.
- 29 PlayMode tests passed.
- 76 total passing tests.
- All fifteen prototype physical POIs migrated successfully.
- No C# compiler warnings or errors.
- Successfully pushed to main.

You are authorized to implement Milestone 4 only.

Do not begin M5 without explicit project-owner approval.

Read AGENTS.md and all relevant project documentation before implementation.

Follow the permanent maintainability, commenting, configuration discoverability, documentation and Git workflow requirements introduced in M2.1.

Preserve all approved functionality from M0 through M3.

## 2. Objectives

Implement a centralized Unity Editor authoring environment that allows the project owner to configure actual university buildings efficiently without modifying application source code.

The Building Manager must support:

- Building configuration and registration.
- Floor configuration.
- Physical POI creation and editing.
- Directory metadata management.
- Professor assignments.
- Category management.
- Entrance placement.
- Selection collider configuration.
- Staircase and elevator configuration.
- NavMesh configuration and baking.
- CSV import and export.
- Configuration validation.
- Scene View visualization and editing assistance.

The resulting workflow must be suitable for integrating the actual four-floor Eğitim Sarayı building, which has staircases but no elevator.

Do not assume the prototype's three-floor configuration represents the final building.

The owner will provide and integrate actual building models. Do not invent real building geometry or verified university directory information.

## 3. Initial inspection

Before implementation:

- Verify the repository state and approved M3 commit.
- Inspect existing building and floor definitions.
- Inspect BuildingDirectory and PoiCategory.
- Inspect RoomLocation and physical POI bindings.
- Inspect existing professor metadata.
- Inspect navigation entrances and connector components.
- Inspect existing NavMesh authoring and baking utilities.
- Inspect per-floor agent-type isolation.
- Inspect existing Editor scripts and duplicated authoring helpers.
- Inspect scene hierarchy conventions.
- Inspect existing validation logic.
- Inspect all existing automated tests.
- Identify which existing Editor utilities can be reused.

Preserve unrelated project-owner changes, including Android compression settings and intentional camera configuration changes.

Do not introduce new packages.

Do not create a competing runtime architecture.

## 4. Building Manager window

Create a dedicated Unity EditorWindow accessible through:

`Tools → WayGuide → Building Manager`

Use Unity's existing Editor UI capabilities.

Choose IMGUI or UI Toolkit based on compatibility with the current project and implementation simplicity.

Do not introduce an external Editor UI framework.

The window must provide:

- A building selector.
- Current building context.
- Current floor context where applicable.
- Clearly organized tabs.
- Scrollable content.
- Searchable lists where useful.
- Descriptive field labels.
- Helpful tooltips.
- Clear error and warning messages.
- Context-sensitive action buttons.
- Scene object selection and framing controls.
- Access to relevant documentation.

Organize the window into these tabs:

1. Building.
2. Floors.
3. Rooms & POIs.
4. Connectors.
5. Categories & Professors.
6. Import / Export.
7. Validation.

The window must remain usable when resized.

Avoid unnecessary decorative styling. This is a developer productivity tool, not the application's final user interface.

Preserve selected building, floor and tab during ordinary window interaction where practical.

## 5. Editor safety and persistence

All authoring operations must modify actual saved Unity assets, components and scene objects.

Do not generate permanent building content at application runtime.

Use appropriate Unity Editor APIs, including where applicable:

- SerializedObject and SerializedProperty.
- Undo.RecordObject.
- Undo.RegisterCreatedObjectUndo.
- Undo.DestroyObjectImmediate.
- EditorUtility.SetDirty.
- EditorSceneManager.MarkSceneDirty.
- AssetDatabase.
- PrefabUtility.

Support Undo and Redo for ordinary scene and serialized metadata operations where Unity permits.

Clearly document operations that cannot be reliably undone, including certain asset creation and NavMesh baking operations.

Require confirmation before destructive operations.

Never silently delete:

- Building models.
- Existing scenes.
- Directory assets.
- NavMesh assets.
- Professor records.
- Categories.
- Physical POIs.
- Entrance objects.
- Connector objects.

Do not automatically save unrelated modified scenes.

Respect unsaved project-owner work when opening or switching scenes.

Disable structural authoring operations during Play Mode.

Do not automatically modify assets merely because the Building Manager window was opened.

## 6. Building tab

Provide a centralized interface for inspecting and editing registered buildings.

Support:

- Building display name.
- Stable building identifier.
- English and Turkish names.
- Search aliases.
- Supported status.
- Associated building scene.
- Associated directory asset.
- Campus representation reference or binding.
- Existing building configuration fields.

Provide actions to:

- Select an existing building.
- Locate its definition asset.
- Locate its directory asset.
- Open its building scene.
- Inspect its campus representation.
- Create a building definition.
- Create an associated directory when required.
- Register a building using the existing campus architecture.
- Validate the selected building.

Reuse existing BuildingDefinition assets and registration mechanisms.

Do not create a second building registry.

### New building setup

Provide a straightforward workflow for preparing a new supported building.

Where appropriate, allow the owner to create a building scene using the existing approved hierarchy conventions.

Any generated scene must be saved and editable.

Reuse existing prefabs and shared components where appropriate.

Do not duplicate Bootstrap services, cameras, audio listeners or EventSystems incorrectly.

Do not automatically create fictional rooms, floor geometry or navigation connections.

If creating a complete building scene requires assumptions about the current architecture, inspect and reuse the existing prototype setup.

Provide a documented manual alternative for any setup step that cannot safely be automated.

## 7. Floors tab

Display all configured floors belonging to the selected building.

For each floor, expose:

- Stable floor identifier.
- Display name.
- English and Turkish captions where supported.
- Floor ordering.
- Associated physical model.
- Presentation root.
- Fixed navigation root.
- NavMesh configuration.
- Agent type.
- Existing overview spacing configuration.
- Relevant floor bounds.

Provide actions to:

- Add a floor.
- Select a floor.
- Rename a floor.
- Change floor ordering.
- Locate the floor model in the Scene View.
- Frame the selected floor.
- Assign or replace a floor model.
- Inspect its navigation geometry.
- Validate its configuration.
- Bake its NavMesh.
- Remove a floor with explicit confirmation and dependency checks.

Support arbitrary floor counts.

Do not hardcode three floors.

The actual building requires four floors:

- Ground floor.
- First floor.
- Second floor.
- Third floor.

Preserve the existing highest-first overview presentation behavior.

### Floor caption consistency

Address the M3 limitation involving duplicated floor captions.

Use the existing authoritative floor definition as the source of display information wherever practical.

Directory entries should reference stable floor identifiers rather than require independently maintained floor names.

If existing serialized captions must remain for technical reasons, provide a synchronization and validation mechanism.

Do not create multiple competing sources of truth.

## 8. Floor model replacement

Provide a safe workflow for replacing prototype floor models with imported FBX models.

The workflow must preserve, where possible:

- Stable floor identifiers.
- Existing directory entries.
- Physical POI bindings.
- Entrance objects.
- Connector endpoints.
- Navigation configuration.
- Presentation and navigation root relationships.

Do not automatically destroy existing room or navigation objects when replacing a visual model.

Clearly distinguish:

- Visual floor geometry.
- Selection colliders.
- Physical POI bindings.
- Navigation bake geometry.
- Presentation transforms.
- Fixed navigation transforms.

Do not assume an imported FBX automatically contains valid navigation geometry.

Allow the owner to inspect alignment and manually correct positions.

Warn when model replacement may require:

- Repositioning entrances.
- Updating colliders.
- Adjusting floor bounds.
- Rebuilding navigation geometry.
- Rebaking NavMeshes.
- Updating connector endpoints.

Document the exact model replacement workflow.

## 9. NavMesh authoring and floor isolation

Preserve the approved M2 per-floor NavMesh architecture.

Each floor must retain isolated navigation queries using the correct agent type and matching query filter.

Provide Editor assistance for:

- Inspecting the assigned agent type.
- Detecting duplicate agent-type assignments within a building.
- Configuring agent radius.
- Configuring agent height.
- Configuring step height and maximum slope.
- Inspecting navigation surfaces.
- Inspecting included geometry and layers.
- Baking the selected floor.
- Baking all configured floors in the selected building.

Where supported by Unity's existing APIs, provide safe assistance for assigning or creating appropriate agent types.

Do not modify global agent settings silently.

Do not remove agent types that may be used elsewhere.

If automatic agent-type creation is unreliable or requires unsupported Unity internals, provide a clear guided manual workflow instead.

Maintain ordinary room exclusion and publicly traversable area support.

Do not bake selection colliders as walkable geometry.

Do not introduce runtime NavMesh baking.

Validate that a floor has a usable baked NavMesh and correct query configuration.

Do not claim a floor is valid solely because a NavMesh asset exists.

## 10. Rooms & POIs tab

Provide a searchable list of directory entries and their corresponding physical scene bindings.

Allow filtering by:

- Floor.
- Category.
- Room name.
- Room code.
- Professor.
- Searchable status.
- Validation status.

For each entry, display useful identifying information.

Allow the owner to edit:

- Room display name.
- English and Turkish names.
- Room code.
- Category.
- Search aliases.
- Professor assignments.
- Optional description.
- Searchable status.
- Floor association.
- Publicly traversable configuration.

Keep descriptive metadata in the building directory.

Keep physical configuration in the existing scene binding components.

Do not duplicate metadata into physical objects.

Provide actions to:

- Create a POI.
- Edit a POI.
- Select its physical scene object.
- Frame it in the Scene View.
- Inspect its entrances.
- Inspect its selection colliders.
- Locate its directory entry.
- Validate it.
- Delete it with explicit confirmation.

Duplicate room display names must remain supported.

Stable identifiers must remain independent of mutable room names and room codes.

## 11. Scene-click POI creation

Implement an interactive Scene View authoring mode.

The intended workflow is:

1. Select a building.
2. Select a floor.
3. Click Create POI.
4. Click the desired physical location in the Scene View.
5. Create a saved physical POI binding.
6. Generate a unique stable identifier.
7. Create the corresponding directory entry.
8. Edit room metadata.
9. Configure selection colliders.
10. Add one or more entrances.

Use the selected floor's coordinate system and appropriate physical geometry when resolving placement.

Do not accidentally place POIs on another floor.

Do not create a new building mesh when creating a POI.

Provide a clear Scene View indication when placement mode is active.

Support cancellation through Escape or an explicit cancel action.

Ensure normal Scene View interaction is restored after completion or cancellation.

Clean up Scene View callbacks when the window closes, selection changes or assemblies reload.

Do not leave hidden placement tools active.

Provide a manual transform-based creation alternative if Scene View placement cannot resolve a suitable surface.

## 12. Stable identifier management

Automatically generate stable identifiers for newly created buildings, floors and POIs using the existing identity conventions.

Identifiers must:

- Be unique within the appropriate scope.
- Remain stable after renaming.
- Remain stable after changing room codes.
- Remain stable after moving objects.
- Remain stable after changing categories.
- Remain suitable for CSV updates.

Do not regenerate existing identifiers during validation.

Do not use hierarchy paths as identity.

Detect duplicates and missing identifiers.

If identifier repair is required, provide an explicit repair action with a preview of affected references.

Never silently resolve ambiguous identifiers by choosing an arbitrary room.

Preserve all fifteen existing prototype POI identifiers.

## 13. Entrance authoring

Provide tools for managing multiple entrances per physical POI.

Support:

- Adding an entrance through Scene View placement.
- Adding an entrance through manual transform configuration.
- Selecting an entrance.
- Moving an entrance.
- Renaming an entrance for authoring convenience.
- Removing an entrance with confirmation.
- Inspecting entrance positions.
- Validating entrances against the correct floor NavMesh.

Use saved editable entrance objects and the existing entrance-reference architecture.

Display entrance markers in the Scene View.

Where practical, display whether an entrance can resolve to a valid walkable navigation position.

Do not silently move an entrance to a distant NavMesh position.

Expose or reuse the existing sampling tolerance.

Ordinary rooms must continue to route through their valid entrances.

Publicly traversable POIs must retain their approved navigation behavior.

Preserve multiple-entrance shortest-path selection.

## 14. Selection collider authoring

Provide practical utilities for configuring room selection colliders.

Support:

- Creating a BoxCollider for a POI.
- Assigning an existing collider.
- Assigning multiple colliders.
- Creating or assigning a MeshCollider where appropriate.
- Editing collider center and size.
- Selecting collider objects in the Scene View.
- Removing collider references.
- Validating collider ownership and configuration.

A single POI may use multiple colliders to represent irregular room shapes.

Provide a basic optional bounds-based collider creation utility where practical.

The owner must remain able to manually adjust generated collider dimensions.

Do not claim automatic bounds generation can accurately infer arbitrary room boundaries from a combined floor mesh.

Do not attempt complex automatic room segmentation from imported geometry.

Selection colliders must remain excluded from navigation baking.

Preserve the existing raycast selection behavior.

Warn about missing, disabled or invalid collider references.

Detect obvious conflicting collider ownership.

## 15. Scene View visualization

Provide optional authoring visualization for:

- POI identifiers.
- Room names and codes.
- Category colors.
- Label anchors.
- Entrance positions.
- Entrance validity.
- Selection collider bounds.
- Connector endpoints.
- Floor boundaries.
- Navigation roots.
- Presentation roots.

Use Unity Gizmos, Handles or equivalent Editor-only visualization.

Provide controls for enabling or disabling visualization categories.

Allow visualization to focus on the selected building, floor or POI.

Avoid excessive Scene View clutter.

Editor visualization must not create runtime GameObjects or affect Android rendering performance.

## 16. Connectors tab

Provide a centralized interface for configuring staircase and elevator systems.

Display existing connector definitions and their floor connections.

Support:

- Stable connector identifiers.
- Connector display names.
- Connector type.
- Enabled state.
- Associated floors.
- Endpoint transforms.
- Traversal costs.
- Existing direction or connection configuration where applicable.

Provide actions to:

- Create a staircase connector.
- Create an elevator connector.
- Add a floor connection.
- Place an endpoint through Scene View interaction.
- Select and frame endpoints.
- Edit traversal costs.
- Remove connections with confirmation.
- Validate connector configuration.

Reuse the existing M2 weighted graph and connector architecture.

Do not introduce a second routing system.

Support arbitrary valid floor connections and floor counts.

Do not require every connector to serve every floor.

Do not require a building to contain an elevator.

For the actual Eğitim Sarayı building, a staircase-only configuration must be valid.

### Traversal costs

Preserve approved cost semantics:

- Staircase costs approximate actual walking length.
- Elevator costs represent vertical travel distance.

Provide clear units and tooltips.

Do not silently assign unrealistic costs.

Validate invalid, negative or otherwise unusable traversal costs.

Where useful, provide a distance-based estimate that the owner can explicitly accept or modify.

## 17. Categories & Professors tab

Provide centralized management of reusable POI categories and professor assignments.

### Categories

Allow the owner to:

- Create a category.
- Edit its display name.
- Edit English and Turkish names.
- Edit aliases and synonyms.
- Change its color.
- Assign an optional icon.
- Inspect rooms using the category.
- Reassign rooms to another category.
- Validate category references.

Reuse existing PoiCategory assets.

Do not hardcode category definitions.

Prevent silent deletion of categories that are currently referenced.

Category deletion or replacement must display affected entries.

### Professors

Address the M3 limitation involving repeated inline professor assignments.

Provide a centralized view of professors and their associated rooms.

Support:

- Professor display name.
- Academic title.
- Search aliases.
- Multiple room assignments.
- Multiple professors assigned to one room.
- Finding all entries associated with a professor.
- Updating professor information consistently.
- Adding or removing room assignments.

Prefer the simplest solution compatible with the existing directory architecture.

A centralized Editor synchronization workflow is acceptable if it avoids a risky runtime migration.

If introducing shared professor records, preserve existing search behavior and migrate prototype metadata safely.

Do not merge different people solely because their display names are identical.

Do not introduce an unnecessary university-wide personnel database.

Document the selected approach and its limitations.

## 18. CSV import and export

Implement CSV-based bulk directory metadata management.

The owner should be able to prepare or edit room information using spreadsheet software, including Google Sheets, and import it into Unity.

Use standard C# functionality or existing approved project capabilities.

Do not introduce a third-party CSV package.

Support UTF-8 and Turkish characters.

Correctly handle:

- Quoted fields.
- Commas inside quoted fields.
- Escaped quotation marks.
- Empty optional fields.
- Line-ending differences.
- UTF-8 byte order marks where present.
- Multiline quoted values where practical.

Do not implement CSV parsing by blindly splitting every line on commas.

### CSV schema

Define and document a clear schema compatible with the existing directory architecture.

Include fields representing:

- Building identifier.
- POI identifier.
- Floor identifier.
- Room code.
- Display name.
- English name.
- Turkish name.
- Category identifier.
- Aliases.
- Professor information.
- Optional description.
- Searchable status.
- Publicly traversable status where appropriate.

Define an unambiguous representation for multiple aliases and professor assignments.

The exact column names and multi-value encoding may be selected based on the existing implementation.

The resulting format must remain understandable and editable in ordinary spreadsheet software.

Provide an example CSV template containing fictional demonstration entries.

### Export

Support exporting the selected building directory.

Preserve stable identifiers.

Export sufficient metadata for a reliable import/export round trip.

Do not include scene object references, Unity instance IDs or machine-specific paths.

Physical transforms and navigation geometry are not required in the metadata CSV.

### Import

Support:

- Creating new directory entries.
- Updating existing entries by stable identifier.
- Generating identifiers for new entries when explicitly requested or when the documented new-entry convention is used.
- Preserving existing physical bindings during metadata updates.
- Validating building identifiers.
- Validating floor identifiers.
- Validating category identifiers.
- Detecting duplicate rows and identifiers.
- Reporting malformed values.

Do not match existing entries solely by room name or room code.

Provide a preview before applying changes.

The preview must identify:

- Entries to create.
- Entries to update.
- Unchanged entries.
- Warnings.
- Errors.
- Entries requiring physical configuration.

Do not automatically delete entries missing from an imported CSV.

Block applying imports with critical errors.

Do not silently apply only part of an invalid import.

### Physical placeholders

For newly imported entries, support creating saved physical placeholder objects using the existing POI hierarchy and identity architecture.

Do not invent accurate room locations.

Clearly mark placeholders requiring manual placement, collider configuration or entrance configuration.

Unconfigured placeholders must not become usable search destinations.

Preserve the requested searchable metadata where practical, while ensuring incomplete physical bindings cannot be offered as valid navigation destinations.

Provide a clear workflow for completing and activating imported placeholders.

## 19. Validation tab

Implement a centralized building validation interface.

Distinguish between:

- Errors: invalid configurations that prevent reliable functionality.
- Warnings: incomplete or potentially problematic configurations.
- Informational messages: useful authoring observations.

Provide:

- Validate selected POI.
- Validate selected floor.
- Validate selected building.
- Validate all registered supported buildings where practical.
- Error and warning counts.
- Filterable validation results.
- Descriptive messages.
- Relevant object or asset references.
- Select or frame affected objects.
- Suggested corrective actions.

Validation must not silently modify project data.

Explicit repair actions may be provided for safe and predictable corrections.

### Building validation

Check for:

- Missing building identifiers.
- Duplicate building identifiers.
- Missing scene references.
- Missing directory references for supported buildings.
- Invalid registration.
- Invalid floor configuration.
- Required scene availability in the build configuration.

Unsupported buildings must not be reported as invalid merely because they lack a room directory.

### Floor validation

Check for:

- Missing or duplicate floor identifiers.
- Missing visual model references.
- Missing presentation or navigation roots.
- Invalid floor ordering.
- Invalid or duplicated agent-type assignments.
- Missing navigation surfaces.
- Missing or unusable baked navigation data.
- Invalid floor bounds.
- Directory entries referencing nonexistent floors.

### POI validation

Check for:

- Missing or duplicate stable identifiers.
- Missing directory entries.
- Missing physical bindings.
- Invalid floor associations.
- Invalid category references.
- Missing selection colliders.
- Invalid collider ownership.
- Missing required entrances.
- Invalid entrance references.
- Entrances outside acceptable NavMesh sampling tolerance.
- Searchable entries without valid physical configuration.
- Incomplete imported placeholders.

Do not report duplicate display names as critical errors.

Do not report missing optional descriptions, room codes or professors as critical errors.

Selectable but non-searchable POIs must remain valid.

### Connector validation

Check for:

- Missing or duplicate identifiers.
- Invalid floor references.
- Missing endpoints.
- Invalid endpoint positions.
- Invalid traversal costs.
- Unusable connections.
- Duplicate or conflicting connections.
- Disconnected floor networks where applicable.

Do not require elevators.

### Search metadata validation

Check for:

- Missing required display information.
- Invalid category references.
- Duplicate identifiers.
- Invalid professor assignments.
- Inconsistent duplicated professor information where applicable.
- Stale floor captions where applicable.
- Searchable entries with incomplete physical bindings.

Do not automatically treat shared professor assignments or identical names as errors.

## 20. Maintainability and Editor architecture

Follow all permanent M2.1 standards.

Keep Editor code inside the appropriate Editor assembly.

Do not introduce UnityEditor dependencies into runtime assemblies.

Organize the Building Manager into understandable feature responsibilities.

Avoid placing every tab, CSV operation, validation rule and Scene View interaction inside one enormous EditorWindow script.

Also avoid unnecessary fragmentation into dozens of tiny classes.

Use clear boundaries between:

- Window presentation.
- Building and floor authoring.
- POI authoring.
- Scene View placement.
- Connector authoring.
- CSV parsing and import planning.
- Validation.

Reuse existing runtime validation and metadata APIs where appropriate.

Avoid duplicating the same validation rules in multiple unrelated tools.

Consolidate previously duplicated Editor helpers only where doing so provides a clear maintainability benefit.

Preserve existing asset GUIDs and serialized references.

Add useful comments explaining:

- Editor asset persistence.
- Undo behavior.
- Stable identifier generation.
- Scene View coordinate conversion.
- Placement mode lifecycle.
- Physical and descriptive data synchronization.
- CSV parsing.
- Import preview and application.
- Validation severity decisions.
- NavMesh authoring restrictions.

The project owner must be able to understand and modify the tool without relying entirely on Codex.

## 21. Real-building integration readiness

Do not implement the complete real building integration milestone.

However, M4 must prepare a usable workflow for integrating the owner's actual building.

Document a complete authoring sequence covering:

1. Importing separate floor FBX files.
2. Configuring a supported building.
3. Creating or configuring four floors.
4. Assigning visual models.
5. Aligning floor origins.
6. Configuring presentation roots.
7. Configuring fixed navigation roots.
8. Creating or assigning navigation geometry.
9. Configuring isolated NavMesh agent types.
10. Baking each floor.
11. Creating rooms manually or importing directory metadata.
12. Configuring room selection colliders.
13. Placing entrances.
14. Configuring staircase connections.
15. Validating the building.
16. Testing search.
17. Testing same-floor navigation.
18. Testing cross-floor navigation.

Use the actual current project structure and Inspector field names.

Do not assume elevators exist in the real building.

Where practical, verify that the authoring tools can prepare a temporary four-floor, staircase-only fixture without modifying the approved prototype.

Do not commit unnecessary temporary fixture assets.

## 22. Automated testing

Preserve and rerun all 76 existing M0 through M3 tests.

Add appropriate automated tests for M4.

Prioritize deterministic EditMode tests for authoring operations.

### Building and floor tests

Cover:

- Building creation and registration.
- Directory association.
- Stable identifier generation.
- Duplicate identifier detection.
- Floor creation.
- Floor ordering.
- Arbitrary floor counts.
- Four-floor configuration.
- Model replacement preserving unrelated bindings.
- Duplicate agent-type detection.

### POI authoring tests

Cover:

- Creating a physical POI and directory entry together.
- Stable identifier preservation after renaming.
- Stable identifier preservation after room-code changes.
- Multiple entrances.
- Multiple selection colliders.
- Directory and physical binding consistency.
- Selectable but non-searchable POIs.
- Incomplete placeholder detection.
- Invalid floor references.
- Safe handling of duplicate identifiers.

### CSV tests

Cover:

- Basic parsing.
- Turkish characters.
- Quoted commas.
- Escaped quotation marks.
- Empty optional fields.
- Multiline fields if supported.
- UTF-8 BOM handling.
- Export/import round trip.
- Creating new entries.
- Updating by stable identifier.
- Preserving physical bindings.
- Duplicate row detection.
- Invalid floor and category references.
- Import preview accuracy.
- Rejection of invalid imports without partial modifications.
- Preservation of entries absent from the imported CSV.
- Placeholder creation and validation.

### Connector and validation tests

Cover:

- Staircase creation.
- Elevator creation.
- Multiple floor connections.
- Staircase-only buildings.
- Invalid traversal costs.
- Missing endpoints.
- Disconnected floor networks.
- Error and warning classification.
- Optional metadata handling.
- Unsupported building handling.
- Validation without unintended asset mutation.

### Regression testing

Verify that:

- Existing campus exploration remains functional.
- Existing building exploration remains functional.
- Camera rotation remains functional.
- Search remains functional.
- Existing directory metadata remains valid.
- Existing navigation remains functional.
- Existing NavMesh isolation remains functional.
- Existing multi-entrance routing remains functional.
- Existing scene transitions remain functional.

Do not weaken or remove existing tests merely to obtain passing results.

Clean up temporary test assets and scenes safely.

Do not leave test-created agent types or project settings modifications behind.

## 23. Manual and visual verification

Provide clear instructions for opening and using the Building Manager.

Where practical, provide actual Unity Editor screenshots demonstrating:

- Building tab.
- Floors tab.
- Rooms & POIs tab.
- Scene View POI placement.
- Entrance placement.
- Collider configuration.
- Connectors tab.
- Categories & Professors tab.
- CSV import preview.
- Validation results.

Provide a practical manual verification sequence:

1. Open the Building Manager.
2. Select the prototype building.
3. Inspect its three existing floors.
4. Inspect the fifteen existing POIs.
5. Create a temporary test POI.
6. Assign its category and metadata.
7. Configure its collider.
8. Place an entrance.
9. Validate it.
10. Verify it appears in search after valid configuration.
11. Verify navigation to it.
12. Export the directory.
13. Modify temporary metadata in a CSV.
14. Preview the import.
15. Apply the import.
16. Verify existing physical bindings remain intact.
17. Test Undo and Redo where supported.
18. Remove temporary authoring data safely.

Do not permanently modify approved prototype data solely for demonstration.

Distinguish actual interactive verification from automated testing.

## 24. Performance and safety requirements

The Building Manager must not affect runtime mobile performance.

Editor-only code must not be included in Android player assemblies.

Avoid:

- Continuous expensive validation every Editor frame.
- Repeated scene-wide searches during ordinary window repaint.
- Unnecessary AssetDatabase refreshes.
- Rebuilding NavMeshes after metadata-only changes.
- Automatic destructive synchronization.
- Excessive Editor allocations.
- Unbounded Scene View callbacks.

Refresh authoring data when relevant changes occur or when explicitly requested.

Keep the implementation practical for one faculty building and future campus expansion.

Do not introduce unnecessary background processing infrastructure.

## 25. Explicitly excluded from M4

Do not implement:

- Final application UI redesign.
- Final theme and typography.
- Complete runtime settings interface.
- Complete application localization.
- First-launch language selection.
- Automatic frame-rate fallback.
- GPS or indoor positioning.
- Route smoothing.
- Alternative route suggestions.
- Automatic room recognition from floor plans.
- Automatic segmentation of arbitrary imported meshes.
- Cloud synchronization.
- External databases.
- Complete real-building integration.
- Final Android release packaging.
- New third-party dependencies.

Do not begin M5.

## 26. Acceptance criteria

M4 is complete only when:

- The Building Manager is accessible from the Unity Tools menu.
- Existing buildings can be inspected and configured.
- Building directories can be managed.
- Arbitrary floor counts are supported.
- Four-floor staircase-only configuration is supported.
- Floor models can be assigned or replaced safely.
- NavMesh configuration and baking are accessible.
- Floor isolation remains intact.
- Physical POIs can be created through Scene View placement.
- Stable identifiers are generated automatically.
- Directory entries and physical bindings remain synchronized.
- Multiple entrances can be configured.
- Multiple selection colliders can be configured.
- Scene View authoring visualization is functional.
- Staircase and elevator connectors can be configured.
- Categories can be managed.
- Professor assignments can be managed consistently.
- CSV export works.
- CSV import supports preview and validation.
- Existing entries can be updated by stable identifier.
- Imported placeholders can be created and completed.
- Incomplete placeholders cannot become invalid navigation destinations.
- Validation distinguishes errors and warnings.
- Validation provides useful corrective information.
- Ordinary authoring operations support Undo where appropriate.
- Destructive operations require confirmation.
- Existing prototype functionality remains intact.
- All existing and new automated tests pass.
- Documentation accurately explains the implementation.
- No unapproved packages or later milestone functionality are introduced.

If critical requirements cannot be implemented or verified, report the milestone as Awaiting Verification or Blocked rather than claiming completion.

## 27. Documentation

Update relevant existing documentation:

- AGENTS.md, where permanent authoring rules require clarification.
- Architecture.md.
- TechnicalDecisions.md.
- DevelopmentRoadmap.md.
- DevelopmentLog.md.
- Testing.md.
- IntegrationGuide.md.
- CodeGuide.md.
- ConfigurationGuide.md.

Create:

`Docs/BuildingManagerGuide.md`

The Building Manager Guide must provide a practical user manual for the project owner.

Include:

- How to open the manager.
- Explanation of every tab.
- How to register a building.
- How to configure floors.
- How to replace floor models.
- How to create a room.
- How to place entrances.
- How to configure selection colliders.
- How to configure staircases.
- How to configure elevators.
- How to manage professors.
- How to manage categories.
- How to import and export CSV files.
- CSV schema and example values.
- How to resolve common validation errors.
- How to prepare a four-floor staircase-only building.
- Which operations require rebaking.
- Which operations support Undo.
- Known limitations.

Provide a reusable example CSV template in an appropriate project documentation location.

CodeGuide.md must explain the Editor architecture and its interaction with runtime data.

ConfigurationGuide.md must include exact menu locations, component names, asset locations and important settings.

Documentation must reflect actual implementation rather than proposed functionality.

## 28. Git commit and push

Follow the previously approved automatic Git workflow.

Use the commit summary:

`feat: implement building manager and authoring tools (M4)`

Write a concise and accurate commit description based on the actual completed implementation.

Use approximately two to four sentences or short paragraphs.

Describe:

- Centralized building and floor authoring.
- Physical POI and connector configuration.
- CSV import/export and validation.
- Actual automated verification results.

Do not claim functionality or verification that did not occur.

Stage only relevant milestone changes.

Preserve unrelated project-owner modifications.

Exclude temporary assets, generated logs, build artifacts and credentials.

Push the successfully verified milestone commit to main.

Do not force-push or rewrite published history.

Verify that the remote commit hash matches the intended local commit.

If pushing fails, preserve the local commit and report the failure.

## 29. Required completion report

Provide a structured completion report containing:

1. Initial inspection findings.
2. Implemented functionality.
3. Important scripts, assets and files created or modified.
4. Building Manager menu location and tab organization.
5. Building registration workflow.
6. Floor configuration and model replacement workflow.
7. NavMesh configuration and baking workflow.
8. Physical POI creation workflow.
9. Stable identifier generation strategy.
10. Entrance and collider authoring.
11. Scene View visualization.
12. Connector authoring.
13. Category and professor management.
14. Floor caption and professor synchronization improvements.
15. CSV schema and import/export behavior.
16. Placeholder creation and activation workflow.
17. Validation rules and severity classification.
18. Undo support and destructive-operation safeguards.
19. Four-floor staircase-only integration readiness.
20. Code organization and maintainability.
21. Compilation results.
22. Existing and new automated test results.
23. Visual verification evidence.
24. Manual verification instructions.
25. Documentation locations.
26. Known limitations, warnings and blockers.
27. Decisions made without explicit project-owner guidance.
28. Git commit hash, summary and complete description.
29. Git push result.
30. Final milestone status.

Stop after completing M4.

Do not begin M5 without explicit project-owner approval.

Begin by inspecting the approved M3 implementation, existing Editor tools and project documentation.