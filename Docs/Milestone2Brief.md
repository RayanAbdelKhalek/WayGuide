# WayGuide — Milestone 2: Indoor Navigation System

## 1. Authorization and project state

Milestone 1 has been manually verified and explicitly approved by the project owner.

Approved M1 commit:

`567d22878298975f516fb8bcf070c1acf41aedff`

Previous verification results:

- 17 EditMode tests passed.
- 10 PlayMode tests passed.
- Zero failures or skipped tests.
- No WayGuide C# compiler errors or warnings.

You are authorized to implement Milestone 2 only.

Read AGENTS.md and all relevant project documentation before modifying anything. Inspect and reuse the existing M0 and M1 architecture.

Do not unnecessarily replace working camera, input, scene-transition or floor-presentation systems.

Do not begin M3 without explicit approval.

## 2. Updated permanent Git authorization

The project owner has explicitly authorized automatic Git pushes following successful milestone implementation and verification.

This authorization supersedes previous instructions prohibiting automatic pushes.

Update AGENTS.md and relevant development documentation accordingly.

The permanent Git workflow is now:

- Inspect the repository state before implementation.
- Preserve unrelated user changes.
- Stage only relevant milestone changes.
- Create a meaningful conventional commit summary.
- Include a concise, accurate commit body describing the actual implementation and significant verification results.
- Push successfully verified milestone commits to the configured main branch.
- Do not force-push.
- Do not rewrite published history.
- Do not silently resolve remote divergence through destructive operations.
- Do not modify repository authentication or remote configuration without approval.
- Report push failures without losing or altering local work.
- Report the commit hash, summary, description and push result.
- Stop after the assigned milestone and wait for explicit approval before implementing the next milestone.

A successful push does not authorize implementation of the next milestone.

The previously reported user-owned Android build-profile compression change must remain preserved and excluded from unrelated milestone commits.

## 3. Milestone objective

Transform the existing interactive 3D campus and building viewer into a functional offline indoor navigation prototype.

At the end of M2, users must be able to:

1. Enter the supported prototype building.
2. Select their current floor.
3. Manually specify their current position or select a known room.
4. Confirm their starting position.
5. Select a destination room on the same or another floor.
6. Choose stairs or elevators where applicable.
7. Press a separate Navigate button.
8. Receive the shortest valid route according to their connector preference.
9. View the route in individual floor mode and the actual 3D floor overview.
10. Switch between floors without losing navigation state.
11. Change either endpoint and calculate a replacement route.
12. Return to campus and clear the navigation session.

Use the existing placeholder building and editable temporary assets.

Do not implement the complete room directory, professor search, fuzzy search or Building Manager during M2.

## 4. Initial inspection

Before implementation:

- Verify the repository state and approved M1 implementation.
- Inspect existing building and floor definitions.
- Inspect floor presentation roots and fixed coordinate structures.
- Inspect the camera input and world-selection architecture.
- Inspect the existing scene lifecycle.
- Inspect saved floor geometry, colliders and door openings.
- Verify the installed AI Navigation package.
- Inspect the existing test suite.
- Identify any conflicts between the current implementation and approved navigation requirements.

Preserve all existing user work.

Do not add new packages without approval.

If a fundamental architectural conflict requires changing an approved requirement, stop and request approval.

## 5. Navigation architecture

Implement the approved hybrid navigation system:

- Per-floor baked NavMesh data.
- Explicit logical staircase and elevator connectors.
- Weighted navigation graph.
- Dijkstra shortest-path algorithm.
- NavMesh-derived horizontal traversal costs.
- Physical connector traversal costs.
- Floor-local route segments.
- Independent navigation and presentation coordinate spaces.

Separate responsibilities between:

- Navigation surface configuration.
- Floor coordinate conversion.
- Connector configuration.
- NavMesh query operations.
- Graph construction.
- Shortest-path calculation.
- Endpoint resolution.
- Navigation session management.
- Route visualization.
- Navigation UI.

These are responsibility boundaries, not a requirement to create a separate class or assembly for every listed responsibility.

Keep the implementation maintainable without unnecessary abstraction.

The application must remain fully offline.

## 6. Fixed navigation and movable presentation spaces

This is a critical architectural requirement.

The existing floor overview rearranges actual 3D floor models. Navigation data must remain independent of those presentation transforms.

Implement a reliable relationship between:

- Fixed navigation coordinate space.
- Floor-local coordinate space.
- Movable presentation coordinate space.

Requirements:

- NavMesh data remains fixed when floor models move.
- Moving, hiding or rearranging visual floors does not invalidate navigation data.
- World-space selection positions are converted into the correct navigation coordinate space.
- Calculated routes are stored as floor-local segments.
- Route renderers and markers follow their respective presentation roots.
- Returning from overview to individual floor mode does not require recalculating the route.
- Coordinate conversion supports manually aligned floor models and differing imported model origins.
- Navigation queries must never accidentally use another floor's NavMesh.

Inspect the existing M1 floor hierarchy before choosing the exact implementation.

Use explicit, reliable floor isolation for NavMesh queries. Do not assume that merely having separate NavMeshSurface components guarantees floor isolation.

Account for the behavior of Unity's global NavMesh query APIs.

Validate sampled positions and calculated paths against the intended floor. Use an appropriate isolation strategy compatible with arbitrary supported floor counts.

Do not rely solely on a small sampling radius as the guarantee of floor isolation.

Document the selected isolation and coordinate-conversion strategy.

## 7. NavMesh configuration and baking

Configure the prototype building with independently baked navigation data for each floor.

### Walkable areas

Include:

- Corridors.
- Lobbies.
- Public halls.
- Designated publicly traversable spaces.
- Accessible connector approach areas.

Exclude:

- Ordinary classroom interiors.
- Ordinary office interiors.
- Walls.
- Inaccessible areas.
- POI selection colliders.
- Decorative geometry that should not influence navigation.

Ordinary rooms must not become shortcuts between corridors.

Use dedicated invisible navigation geometry where appropriate.

Do not require the visible model to exactly match the navigation geometry.

Navigation geometry and configuration must be saved and editable in Unity.

One-time Editor setup and baking utilities are permitted.

Prefer saved baked NavMesh assets over unnecessary runtime baking.

### Agent configuration

Expose relevant settings through the Inspector or appropriate configuration assets.

Support configurable:

- Agent radius.
- Agent height.
- Step height.
- Slope limits.
- Endpoint snapping tolerance.
- Navigation geometry collection settings.

Choose sensible provisional values based on the actual placeholder geometry.

Corridor centering is not mandatory.

A larger agent radius may improve route placement toward corridor centers, but must not prevent access through valid narrow passages.

Document the initial settings and their relationship to model scale.

### Path validation

A valid navigation path must:

- Remain within the intended floor's walkable navigation area.
- Reach its intended endpoint.
- Avoid walls and excluded room interiors.
- Reject partial and invalid NavMesh paths.

Do not treat NavMesh.CalculatePath returning true as sufficient evidence that the path is complete. Validate the returned path status and relevant endpoints.

## 8. Staircase and elevator connectors

Configure the three-floor prototype building with:

- Two staircase systems.
- One elevator system.

Each connector system must support:

- Stable identifier.
- Connector type.
- Explicit endpoint references.
- Associated floor identifiers.
- Configurable traversal cost.
- Enabled or disabled configuration.

Each staircase connection links the appropriate approach points between floors.

Elevators must support multiple served floors.

Do not hardcode a three-floor building assumption.

Support connectors serving different subsets of floors.

### Staircase cost

Use approximate physical walking length along the staircase.

Allow the project owner to configure this length manually where necessary.

Do not calculate staircase cost using only vertical height.

### Elevator cost

Use vertical distance only.

Do not simulate elevator waiting time, doors, capacity or movement.

### Connector behavior

Connectors are logical navigation links.

Do not require a moving NavMeshAgent or simulated character.

Do not depend on visual floor separation to calculate connector traversal cost.

Do not create artificial NavMesh bridges between floors merely because their visual models appear adjacent.

Validate:

- Missing endpoint references.
- Invalid floor references.
- Endpoints outside walkable areas.
- Duplicate connector identifiers.
- Invalid traversal costs.
- Disconnected connector configurations.

The complete Building Manager validation interface is deferred to M4.

## 9. Shortest-path graph

Implement Dijkstra's algorithm using non-negative traversal costs.

The graph must represent relevant navigation endpoints, including:

- Staircase approach points.
- Elevator approach points.
- Candidate origin points.
- Candidate destination entrances.

Within each floor, valid graph connections must use actual complete NavMesh paths.

Horizontal edge cost is the sum of distances between consecutive NavMesh path corners.

Vertical edge cost is the configured physical connector traversal cost.

Do not use straight-line Euclidean distance as a substitute for actual corridor path length.

Do not assume the closest staircase produces the shortest complete route.

Evaluate the complete route across all valid connector combinations.

Support:

- Same-floor routes.
- Adjacent-floor routes.
- Routes spanning multiple floors.
- Multiple competing staircases.
- Elevators serving multiple floors.
- Multiple origin exits.
- Multiple destination entrances.
- Disconnected navigation regions.
- Unreachable destinations.

Do not unnecessarily prohibit a valid route from visiting an intermediate floor when that produces the shortest allowed complete route.

Cache fixed connector-to-connector NavMesh paths where appropriate.

Invalidate cached data when relevant navigation configuration changes.

Avoid recomputing every fixed graph edge on every frame or every endpoint selection.

Perform dynamic endpoint path calculations only when needed.

Use deterministic tie-breaking for equal-cost routes.

Do not implement alternative-route suggestions during M2.

## 10. Staircase and elevator preferences

Provide an editable UI control for choosing the preferred vertical connector type when applicable.

Support:

- Stairs.
- Elevator.

When stairs are selected, calculate a valid stairs-based route.

When elevators are selected:

1. Attempt to calculate a route using elevators without stairs.
2. If no such route exists, allow stairs as a fallback.
3. Clearly inform the user if the resulting route requires stairs.

Do not silently ignore the user's elevator preference.

Same-floor routes must not require unnecessary vertical connector selection.

Buildings without elevators must not present an unusable elevator preference.

Do not implement accessibility claims or accessibility certification.

Elevator preference is a routing preference, not a guarantee of wheelchair accessibility.

## 11. Prototype room and entrance configuration

Implement the minimum reusable physical room configuration required for navigation.

Populate the existing three placeholder floors with five selectable POIs per floor, for a total of fifteen.

Use diverse room categories, such as:

- Classroom.
- Office.
- Laboratory.
- Restroom.
- Public facility.

At least some rooms must have multiple entrances to verify entrance selection.

Include at least one publicly traversable space where appropriate.

Each temporary room configuration must support:

- Stable internal identifier.
- Display name.
- Associated floor.
- One or more entrance transforms.
- One or more selection colliders.
- Label anchor where appropriate.
- Publicly traversable configuration.

Keep this structure compatible with the approved building directory architecture.

Do not implement a competing permanent metadata system that M3 will need to replace.

Physical room components must be able to reference the future building directory using stable identifiers.

Use saved editable scene objects or prefabs.

Do not generate static room objects, colliders or labels at runtime.

### Room destinations

Ordinary room destinations are represented by valid entrance points.

When a room has multiple entrances, evaluate every valid entrance and select the one producing the shortest complete route.

Do not automatically choose the nearest entrance using straight-line distance.

Do not route through ordinary room interiors.

The destination route should terminate at the selected valid entrance.

### Known-room origins

When the user selects a known room as their starting location, evaluate its valid exits and choose the exit producing the shortest complete route.

Because ordinary room interiors are excluded from navigation data, do not invent a precise interior route.

Clearly distinguish a known-room origin from an arbitrary position selected on the walkable NavMesh.

## 12. Starting-position selection

Implement an explicit starting-position selection mode.

Users must be able to select their starting position by:

- Tapping a valid walkable location in individual floor mode.
- Selecting a known room.

For arbitrary walkable positions:

- Convert the selected visual position into navigation coordinates.
- Validate the intended floor.
- Snap small inaccuracies to a valid walkable position within a configurable tolerance.
- Reject invalid selections outside the allowed tolerance.
- Display a visible starting-position marker.
- Allow the marker to be dragged before confirmation.
- Validate the new position when dragging.
- Require explicit confirmation.

Do not allow starting-position placement directly in the floor overview.

Selecting a floor in overview mode should continue to enter individual floor mode.

Prevent conflicts between marker dragging, camera panning, UI interaction and room selection.

A drag of the starting-position marker must not simultaneously pan the camera.

Preserve the confirmed origin when switching floors.

Do not silently move a confirmed origin when selecting another floor.

Do not implement GPS, automatic indoor positioning or live tracking.

## 13. Destination selection

Allow users to select a destination by tapping a selectable room in individual floor mode.

Provide a minimal editable destination information panel containing:

- Room display name.
- Floor.
- Category where available.
- Confirmation control.

Preserve the existing origin when the destination changes.

Support selecting a destination on a different floor from the origin.

Display a destination highlight and an appropriate marker.

The final searchable building directory, professor information and campus-wide room search are deferred to M3.

Do not implement temporary fuzzy search or a separate disposable search architecture.

## 14. Navigation session management

Implement a building-specific navigation session.

The session must represent:

- Pending origin selection.
- Confirmed origin.
- Pending destination selection.
- Confirmed destination.
- Connector preference.
- Current calculated route.
- Calculation status.
- Navigation error state.

Use an appropriate explicit state model.

Avoid conflicting or ambiguous UI states.

Requirements:

- Origin and destination must be confirmed before navigation begins.
- Route calculation starts only when the user presses Navigate.
- Changing either endpoint immediately clears the outdated route.
- Changing the connector preference invalidates an outdated route.
- Wait for a new Navigate action before calculating a replacement route.
- Preserve the origin when changing the destination.
- Preserve confirmed endpoints when switching floors.
- Preserve the route when switching between overview and individual floor mode.
- Returning to campus clears the navigation session.
- Reentering the building starts a new session.
- Failed route calculations must not leave a previous route visible.

Handle invalid or unreachable destinations gracefully.

Display a clear user-facing message when a route cannot be calculated.

Do not display fabricated or incomplete routes as successful results.

## 15. Route visualization

Render calculated routes directly on the actual 3D floor models.

Store route data independently from the renderer.

Each route segment must identify its associated floor and contain floor-local path coordinates.

Requirements:

- Correct placement in individual floor mode.
- Correct placement across all relevant floors in overview mode.
- Route segments follow their respective floor presentation roots.
- Route geometry does not move the underlying navigation data.
- Configurable route width.
- Configurable vertical offset to prevent z-fighting.
- Clear origin and destination differentiation.
- Destination room highlighting.
- No route lines passing through walls.
- No unnecessary automatic camera framing.

Do not draw artificial lines across empty visual gaps between exploded floors.

The logical connection between floor segments remains part of the route data.

Separate floor segments should terminate at their appropriate connector endpoints.

### Route styles

Implement:

1. Solid line.
2. Dashed line.
3. Directional arrows.

Support optional directional animation for dashed and arrow-based styles.

Use efficient rendering techniques suitable for mobile devices.

Avoid creating a separate GameObject for every dash or arrow where a simpler efficient rendering solution is available.

Dynamic generation of calculated route geometry is explicitly permitted.

Use editable materials, prefabs and serialized configuration wherever appropriate.

Keep route colors independent of the application UI theme.

Provide a minimal temporary route-style control for verification.

Persist route-style and animation preferences using a lightweight implementation compatible with the future M5 settings system.

Do not implement the complete settings interface during M2.

### Path smoothing

Path smoothing is permitted only when the resulting route remains within valid walkable navigation space.

Do not use unconstrained spline smoothing that cuts through corners or walls.

If safe smoothing cannot be implemented reliably within the milestone, retain valid NavMesh corner paths and report the limitation.

Correct navigation takes priority over decorative smoothing.

## 16. Navigation UI

Extend the existing saved editable Canvas interfaces.

Provide the minimum functional controls necessary for the complete navigation workflow:

- Set starting location.
- Confirm starting location.
- Cancel pending selection.
- Select destination.
- Confirm destination.
- Stairs/elevator preference where applicable.
- Navigate.
- Change origin or destination.
- Navigation status.
- Unreachable-route message.
- Temporary route-style selector.
- Temporary route-animation control.

Maintain compatibility with existing:

- Campus and building scene transitions.
- Floor selector.
- Return-to-overview control.
- Return-to-campus control.
- UI input blocking.
- Safe-area-aware portrait layout.

Use the approved provisional visual palette.

Do not spend excessive time polishing temporary navigation UI.

All static UI must remain saved and editable.

Do not generate the static navigation interface at runtime.

Runtime instantiation of existing marker prefabs and calculated route geometry is permitted.

## 17. Inspector configuration and integration readiness

Ensure the project owner can configure the navigation system without editing source code.

Expose appropriate controls for:

- Floor navigation surfaces.
- Navigation geometry.
- Navigation and presentation roots.
- Room entrance points.
- Room selection colliders.
- Staircase endpoints.
- Elevator endpoints.
- Connector traversal costs.
- Endpoint snapping tolerance.
- Route appearance.
- Route width and height offset.
- Origin and destination markers.

Provide appropriate Scene view gizmos for navigation endpoints and connector relationships where straightforward.

Do not implement the full Building Manager window.

Document:

- How to replace a placeholder floor model.
- How to configure dedicated navigation geometry.
- How to bake a floor's NavMesh.
- How to create a room entrance.
- How to configure a multi-entrance room.
- How to configure a staircase.
- How to configure an elevator.
- How to add another floor.
- How to inspect and troubleshoot disconnected navigation regions.

The real building will have four floors and no elevator. The architecture must support this configuration without source-code changes.

## 18. Performance requirements

Maintain the approved mobile-first approach.

- Avoid unnecessary runtime NavMesh baking.
- Avoid repeated global object searches.
- Avoid per-frame route calculations.
- Cache appropriate fixed graph data.
- Reuse route renderers and markers where practical.
- Avoid excessive material instantiation.
- Avoid unnecessary memory allocations during ordinary camera interaction.
- Do not calculate routes continuously while dragging a pending origin marker.
- Keep expensive navigation operations bounded and observable.
- Preserve responsive UI during route calculation.
- Use Unity APIs only from supported execution contexts.

Do not introduce unsafe background-thread access to Unity objects or NavMesh APIs.

Do not implement automatic FPS adaptation during M2.

Actual mobile performance must be measured before making performance claims.

## 19. Explicitly excluded from M2

Do not implement:

- Complete building directory assets and metadata management.
- Professor search.
- Fuzzy search.
- Campus-wide room search.
- CSV import/export.
- Complete Building Manager Editor window.
- Final theme system.
- Final Inter typography integration.
- Complete localization.
- Complete settings interface.
- First-launch language selection.
- Automatic frame-rate adaptation.
- GPS or indoor positioning.
- Live navigation tracking.
- Turn-by-turn written instructions.
- Alternative route suggestions.
- Distance or travel-time displays.
- Reverse-route functionality.
- Final campus and building models.
- Release signing or APK distribution.

Minimal structural preparation for later milestones is permitted only where required for the navigation implementation.

## 20. Automated testing

Preserve and rerun all existing M0 and M1 tests.

Add appropriate EditMode and PlayMode tests for M2.

### EditMode tests

Cover relevant deterministic logic, including:

- Dijkstra shortest-path correctness.
- Graph construction.
- Non-negative traversal costs.
- Deterministic equal-cost route selection.
- Disconnected graph handling.
- Multiple staircase selection.
- Cases where the nearest staircase is not globally optimal.
- Multiple origin exits.
- Multiple destination entrances.
- Staircase and elevator preferences.
- Elevator-to-stairs fallback.
- Floor-local coordinate conversion.
- Navigation session state transitions.
- Route invalidation when endpoints change.
- Invalid connector configuration.

### PlayMode tests

Cover actual Unity navigation and integration behavior, including:

- Valid baked NavMesh data for each prototype floor.
- Complete same-floor NavMesh paths.
- Cross-floor routes using explicit connectors.
- Rejection of partial and invalid paths.
- Ordinary rooms cannot be used as shortcuts.
- Publicly traversable spaces remain usable.
- Correct floor isolation during sampling and path queries.
- Starting-position snapping and rejection.
- Known-room origin resolution.
- Destination entrance resolution.
- Marker placement and dragging where practical.
- Navigation starts only after explicit confirmation and Navigate.
- Correct route placement in individual floor mode.
- Correct route placement in overview mode.
- Route persistence during floor switching.
- Route persistence during presentation-transform changes.
- Route clearing after endpoint changes.
- Unreachable-route handling.
- Session cleanup when returning to campus.
- Existing camera, input and scene-transition behavior remains functional.

Test actual NavMesh behavior rather than relying exclusively on mocked graph edges.

Include a test that deliberately moves floor presentation transforms and verifies that the underlying navigation route remains valid.

Include a test demonstrating that queries for one floor cannot accidentally resolve to another floor.

Use deterministic test fixtures and clean up created test data.

Do not fabricate test results.

## 21. Visual and manual verification

Perform Unity-rendered verification where practical.

Provide evidence of:

- A same-floor route.
- A cross-floor route in overview mode.
- The same cross-floor route viewed on individual floors.
- A route terminating at a room entrance.
- Origin and destination markers.
- Solid, dashed and arrow-based route styles.
- Navigation UI in portrait mode.

Provide detailed manual verification instructions for the project owner.

Clearly distinguish automated verification, Unity-rendered captures, simulated touch input and physical Android testing.

## 22. Android smoke-test preparation

The project owner intends to test the first functional navigation prototype on an Honor X8a after M2.

Verify that the existing Android configuration remains intact.

Do not change user-owned Android build-profile settings without approval.

Provide instructions for producing a development APK and installing it on the physical test device.

Do not require release signing.

If an Android build is performed as part of verification, report the actual build result, warnings and artifact location.

Do not claim physical-device compatibility or measured frame rate unless verified on physical hardware.

Physical Android testing is not a mandatory M2 completion criterion, but any discovered Android-specific blocker must be reported.

## 23. Acceptance criteria

M2 is complete only when:

- The approved M0 and M1 functionality remains operational.
- All three prototype floors have valid navigation data.
- Ordinary classroom and office interiors are excluded from navigation shortcuts.
- Fifteen temporary selectable POIs are configured.
- Multiple room entrances are supported.
- Two staircase systems and one elevator system are configured.
- Navigation works within a floor and across multiple floors.
- Dijkstra evaluates complete route costs.
- The system does not rely on greedy nearest-staircase selection.
- Origin selection and confirmation work.
- Destination selection and confirmation work.
- Navigation begins through a separate Navigate button.
- Connector preferences and elevator fallback work.
- Invalid and unreachable routes are handled correctly.
- Route visualization follows floor presentation transforms.
- Routes remain valid when switching visualization modes.
- Solid, dashed and arrow-based styles work.
- Changing endpoints invalidates outdated routes.
- Returning to campus clears the navigation session.
- Static scene geometry and UI remain editable.
- Navigation configuration is accessible through the Inspector.
- Existing and new automated tests pass.
- No unapproved packages are introduced.
- No M3 or later functionality is prematurely implemented.
- Documentation accurately describes the implementation and limitations.

If critical requirements cannot be verified, report the milestone as Awaiting Verification or Blocked.

## 24. Documentation

Update the existing project documentation:

- AGENTS.md
- Architecture.md
- TechnicalDecisions.md
- DevelopmentRoadmap.md
- DevelopmentLog.md
- Testing.md
- IntegrationGuide.md

Document:

- Updated permanent Git authorization.
- Navigation architecture.
- NavMesh isolation strategy.
- Coordinate conversion.
- Graph construction.
- Dijkstra implementation.
- Connector cost calculations.
- Endpoint selection.
- Navigation session lifecycle.
- Route rendering.
- NavMesh baking instructions.
- Real-model integration workflow.
- Actual automated test results.
- Android smoke-test instructions.
- Known limitations.
- Decisions made without explicit project-owner guidance.

Do not overwrite approved requirements with undocumented implementation shortcuts.

## 25. Git commit and push

After successful implementation and verification, create a milestone commit using:

`feat: implement indoor navigation and multi-floor routing (M2)`

Write a concise commit body of approximately two to four sentences describing what was actually implemented.

Include significant verification results using the actual passing test counts.

The description should cover the important completed features, not simply repeat the commit summary.

Do not include unverified claims.

Review the staged changes before committing.

Exclude unrelated user changes, generated files, build artifacts and credentials.

Push the successfully verified commit to the configured main branch using the updated project-owner authorization.

Do not force-push.

If pushing fails, preserve the local commit and report the exact failure.

## 26. Required completion report

At the end, provide a structured report containing:

1. Initial inspection findings.
2. Implemented functionality.
3. Important files, scenes, prefabs and assets created or modified.
4. NavMesh configuration and floor isolation strategy.
5. Navigation and presentation coordinate architecture.
6. Connector graph and shortest-path implementation.
7. Origin and destination selection behavior.
8. Staircase and elevator preference behavior.
9. Route visualization implementation.
10. Inspector configuration and model integration instructions.
11. Compilation results.
12. EditMode and PlayMode test counts and results.
13. Visual verification evidence.
14. Manual verification instructions.
15. Android smoke-test instructions and actual build results, if attempted.
16. Performance considerations.
17. Known limitations, warnings and blockers.
18. Decisions made without explicit project-owner guidance.
19. Git commit hash, summary and complete description.
20. Git push result.
21. Final milestone status.

Stop after completing M2.

Do not begin M3 without explicit approval.

Begin by inspecting the approved M1 implementation and permanent documentation, then implement Milestone 2.