# Approved WayGuide requirements

These are the approved product requirements, not a list of implemented features. M0 implements foundation only. On 2026-12-09 the owner approved the required offline dependencies of Unity Localization (Addressables and Newtonsoft JSON); this narrowly overrides the Addressables prohibition below. No remote content or Addressables scene-loading framework is authorized.

## 4. Approved application requirements

Document the following requirements in the repository. Most of these are for future milestones and must not be implemented during Milestone 0.

### 4.1 Campus exploration

- The application launches into an interactive 3D campus view.
- Initially, the entire campus is visible.
- Use an angled bird's-eye perspective camera.
- The initial camera angle is approximately 60 degrees above the horizontal, configurable through the Inspector.
- Camera architecture must allow future changes to projection and viewing angle.
- Mobile controls use one-finger panning and two-finger pinch zoom.
- Pinch zoom focuses toward the midpoint between the fingers.
- Desktop controls use left-click dragging and mouse-wheel zoom toward the cursor.
- No keyboard panning or touch rotation is required.
- Panning and zooming must be resolution-independent and frame-rate-independent.
- Support configurable inertia, smoothing, sensitivity, zoom limits and rectangular movement boundaries.
- Campus and interior cameras have independent sensitivity configurations.
- Camera reset should be animated.
- Block interactions during camera transitions.
- Buildings have readable billboard labels.
- Building labels can be enabled or disabled.
- Supported buildings can be selected directly.
- Selection feedback includes an outline and pressed tint.
- Unsupported buildings remain selectable and display an indoor-map-unavailable message.
- Campus search includes buildings, rooms and professors across supported buildings.
- Campus terrain is visual only and does not participate in indoor pathfinding.

### 4.2 Scene transitions

Use the following scene architecture:

- Persistent Bootstrap scene.
- Separate Campus scene.
- Separate scene for each supported building.

The Bootstrap scene hosts shared application services and persistent loading UI.

When entering a supported building:

- Perform a camera zoom transition followed by a fade where practical.
- Load the building scene asynchronously.
- Unload the Campus scene.
- Display a persistent blocking loading screen.
- Do not allow cancellation during loading.

When returning to the campus:

- Reload the Campus scene.
- Restore its previous camera position and zoom.
- Clear the previous building navigation session.

### 4.3 Building floor visualization

Buildings contain any number of independently configured floors.

Entering a building initially displays a 3D floor overview.

The overview is not a Canvas ScrollRect, a list of cards, a collection of thumbnails or a RenderTexture-based interface.

Instead:

- Display the actual 3D floor models.
- Arrange floors vertically on screen, similarly to an exploded view.
- Highest floor appears at the top and ground floor at the bottom.
- Automatically calculate projected floor bounds and separation so floors do not visually overlap.
- Floor spacing must be configurable through the Inspector.
- Use free vertical scrolling without snapping.
- Disable pinch zoom in overview mode.
- Use firm scrolling boundaries without elastic overscroll.
- Display floor names and navigation routes only.
- Hide individual room labels in overview mode.
- Allow users to tap actual floor geometry or its name to enter individual floor mode.
- Prefer one main camera without additional preview cameras.
- Restoring the previous overview scroll position is not required.

Individual floor mode:

- Display the selected floor as an interactive 3D model.
- Hide other floors.
- Support panning and pinch zoom.
- Support room selection and starting-position placement.
- Display configurable room labels.
- Provide a vertical floor selector for direct switching between floors.
- Provide a control to return to the full 3D overview.
- Remembering individual floor camera positions is not required.
- Preserve origin, destination and route when switching floors or visualization modes.
- Smooth transitions are optional if straightforward and do not delay core functionality.

### 4.4 Navigation architecture

Use a hybrid navigation system consisting of:

- Per-floor baked NavMesh data.
- Explicit logical staircase and elevator connector graph.
- Dijkstra's algorithm for shortest-path selection across the graph.
- NavMesh path lengths as horizontal traversal costs.
- Configurable physical connector traversal costs.

Navigation and presentation coordinates must remain independent.

Moving floor models for visualization must not move or invalidate the underlying navigation data.

Store calculated route segments in floor-local coordinates and render them relative to the appropriate presentation transforms.

Convert visual selection coordinates into navigation coordinates before performing navigation queries.

Ensure that navigation queries cannot accidentally use another floor's NavMesh.

Do not rely on a nearest-staircase greedy algorithm. Evaluate complete route costs across all valid connectors.

### 4.5 Walkable areas and room entrances

- Bake corridors, lobbies, public halls and designated walkable spaces.
- Exclude ordinary classroom and office interiors from the NavMesh.
- Represent ordinary room destinations using one or more entrance points.
- Evaluate all valid destination entrances and choose the entrance producing the shortest complete route.
- When the user starts from a known room, automatically evaluate available exits and choose the best one.
- Rooms can have a configurable publicly-traversable property.
- Publicly traversable rooms may be included in the NavMesh.
- Prevent routes from using ordinary rooms as shortcuts.
- Corridor centering is not mandatory.
- NavMesh agent radius may be adjusted to improve corridor route placement, provided narrow valid passages remain accessible.
- Path smoothing is permitted only when it preserves valid walkable paths.

### 4.6 Vertical connectors

- Support multiple staircases per building.
- Support elevators for future buildings.
- Each connector contains explicitly linked endpoints on relevant floors.
- Connectors must have stable identifiers and configurable traversal costs.
- Staircase cost represents approximate physical walking length.
- Elevator cost represents vertical distance only.
- Allow users to choose between stairs and elevators when both are available.
- When elevators are preferred, stairs remain available as a fallback if an elevator-only route is impossible.
- Clearly communicate when a route requires stairs despite an elevator preference.
- Do not implement live elevator movement or waiting-time simulation.

### 4.7 Origin, destination and navigation session

- No GPS, live tracking or automatic indoor positioning.
- Users manually select their current position or choose a known room.
- Arbitrary starting positions must be restricted to valid walkable areas.
- Allow configurable snapping for small selection inaccuracies.
- Reject invalid selections outside the allowed snapping range.
- Provide an explicit starting-position selection mode.
- Support confirmation and draggable starting-position markers.
- Origin and destination may be on different floors.
- Selecting a room from campus search enters the relevant building, preserves the destination and requests the starting position.
- Calculate routes only after the user presses a separate Navigate button.
- Changing either endpoint immediately clears the outdated route.
- Wait for confirmation and a new Navigate action before calculating a replacement route.
- Changing the destination preserves the existing origin.
- Returning to campus clears the navigation session.
- Display an explicit error for unreachable destinations.
- Alternative routes are deferred.
- Distance estimates, travel-time estimates, turn-by-turn instructions and reverse-route functionality are not required.

### 4.8 Route visualization

- Render route segments directly on the actual 3D floor models.
- Route segments must follow their floor presentation transforms.
- Display the appropriate segments in individual floor mode.
- Display relevant segments across floors in overview mode.
- Provide configurable vertical offsets to prevent z-fighting.
- Support solid, dashed and arrow-based route styles.
- Support optional directional animation for dashed and arrow-based routes.
- Persist route appearance preferences.
- Highlight the destination room.
- Keep navigation colors independent of the UI theme.
- Do not automatically frame the entire route.
- Routes are static visual references, not live navigation instructions.

### 4.9 Building directories and POIs

Use one ScriptableObject directory asset per building.

Separate searchable room metadata from physical scene components.

Each POI should support:

- Stable unique internal ID.
- Building and floor references.
- Display name.
- Room code where applicable.
- English and Turkish names.
- Editable category.
- Multiple aliases.
- Multiple professor or occupant names.
- Optional description and metadata.
- Searchability and selectability configuration.
- Publicly-traversable configuration.

Duplicate display names are allowed when internal IDs differ.

Physical scene components support:

- One or more entrance transforms.
- One or more selection colliders.
- A label anchor.
- A stable reference to the directory entry.
- Multiple colliders for irregular room shapes.
- Manual collider configuration, including appropriate mesh colliders where necessary.

POI selection colliders must not unintentionally participate in NavMesh baking.

Replacing floor models must not require recreating the entire POI directory.

### 4.10 Building Manager Editor tools

Implement in a later milestone a custom Unity Editor window with multiple tabs for:

- Building configuration.
- Floor management.
- POI management.
- Staircase and elevator connector management.
- Category management.
- CSV import and export.
- Configuration validation.

The tools should support:

- Creating POIs directly through Scene view placement.
- Automatic stable ID assignment.
- Creating preconfigured POI objects, selection colliders and entrances.
- Manual configuration alongside automated utilities.
- CSV creation and updates using stable IDs.
- Creating placeholder scene objects during CSV import.
- CSV export.
- Visual gizmos for entrances, colliders, label anchors and connector relationships.
- Distinguishing critical errors from non-critical warnings.
- Optional category colors and icons.

### 4.11 Search

Implement a custom ranked search system without external fuzzy-search dependencies.

Support:

1. Exact matching.
2. Normalized matching.
3. Exact alias matching.
4. Prefix matching.
5. Partial and token matching.
6. Common character-confusion matching.
7. Fuzzy matching, including insertion, deletion, substitution and transposition.

Normalization includes:

- Case differences.
- Spaces and separators.
- Turkish character variations.
- Common O/0 and I/1 confusion.
- Ignoring professor titles when matching names.

Additional requirements:

- Search English and Turkish names regardless of the active interface language.
- Support editable aliases and synonyms.
- Display live results as the user types.
- Do not display all rooms when the search field is empty.
- Display results in a scrollable list.
- Display building, floor and category information.
- Support category filtering.
- Require explicit selection or confirmation.
- Do not silently autocorrect ambiguous room codes.
- Campus search covers all supported buildings.
- Interior search covers the current building.
- No favorites or search history are required.

### 4.12 UI and visual identity

Use editable Unity Canvas interfaces with responsive layouts and rounded floating panels inspired by modern map applications.

The approved provisional theme is:

- Primary burgundy: #861F41
- Dark burgundy: #60152E
- Background: #F4F5F7
- Surface: #FFFFFF
- Primary text: #202124
- Secondary text: #70757A
- Border: #DADCE0

These are approved NEU-inspired colors, not verified official university brand values.

Use a centralized, Inspector-editable theme asset.

The approved font is Inter, including Turkish character support. Preserve its license when importing it.

Use WayGuide as text branding until the project owner supplies a logo.

UI requirements include:

- Expandable search interface.
- Building and room information panels.
- Vertical floor selector.
- Origin and destination selection controls.
- Navigate button.
- Full-screen settings page.
- Persistent loading screen.
- Appropriate Android Back behavior.
- Exit confirmation when pressing Back from campus.
- Safe-area support.
- Responsive portrait phone and tablet layouts.
- Respect device-specific Android system navigation behavior.
- Display the Android status bar where practical.
- Optional UI animations and haptic feedback.

### 4.13 Localization and settings

- Support English and Turkish.
- English is the default language.
- Use Unity Localization.
- Add a one-time first-launch language selection screen toward the end of development.
- Persist user preferences locally.

Settings include:

- Language.
- Haptic feedback enabled or disabled.
- Room label visibility.
- Building label visibility.
- Camera sensitivity.
- Route appearance.
- Route animation preferences.

### 4.14 Performance

- Target 60 FPS on capable Android devices.
- Automatically fall back to 30 FPS when sustained performance indicates the device cannot maintain the higher target.
- Avoid frequent oscillation between frame-rate targets.
- Keep performance thresholds configurable.
- Optimize for low-end mobile devices.
- Avoid unnecessary cameras, render textures, runtime allocations and expensive rendering features.
- Use appropriate culling and efficient scene loading.
- Verify performance on physical Android hardware during integration.
- Minimum supported Android version remains undecided.

### 4.15 Model integration

The project owner will provide:

- Campus terrain and building exterior models.
- Separate Blender-exported FBX floor models.
- Real room and floor information.
- Final application logo.

The real supported building contains four floors: ground, first, second and third.

Models are based on available emergency floor plans and approximate relative dimensions.

- Exact architectural measurements are not required.
- Support manually aligned floor models.
- Do not assume every imported model shares the same origin.
- Support invisible navigation geometry where necessary.
- Do not require visible geometry to exactly match the navigation geometry.
- Preserve POI data when replacing visual models.
- Provide documentation for model replacement and navigation baking.

## 5. Approved packages

Inspect existing packages and install missing approved packages using versions compatible with the installed Unity Editor:

- Universal Render Pipeline
- Unity UI (uGUI)
- Input System
- AI Navigation
- TextMeshPro functionality
- Localization
- Test Framework

TextMeshPro may already be supplied through the installed Unity UI package. Do not install a redundant or obsolete package merely because it appears in this list.

Do not install Cinemachine, Addressables or third-party dependencies.

Use the new Input System as the active input backend.

Report the resolved package versions and any compatibility issues.

## Current approved refinement

The owner-approved M2.1 brief is preserved in [Milestone21Brief.md](Milestone21Brief.md).
It adds individual-floor camera rotation, fixes wheel units, improves code/configuration
readability and establishes permanent CodeGuide/ConfigurationGuide maintenance. M3 remains
unapproved. The offline Localization dependency exception in AGENTS.md continues to supersede
the original blanket Addressables prohibition; M2.1 adds no packages.

## Approved M3 scope

[Milestone3Brief.md](Milestone3Brief.md) records approval of M2.1 and the offline building
directory, bilingual search and confirmed endpoint workflows. M4 remains outside scope.

## Approved M4 scope

[Milestone4Brief.md](Milestone4Brief.md) authorizes the Editor Building Manager, placement,
validation, CSV and four-floor rehearsal. M5 and real-building integration await approval.

## Approved M5 scope

See Milestone5Brief.md for the authorized bilingual mobile interface, persistent settings, automatic frame-rate fallback and Android smoke-build attempt. No real-building integration, later milestone work or release signing is authorized.

## Approved M5.1 scope

[Milestone51Brief.md](Milestone51Brief.md) authorizes visual and interaction refinement only. The owner must explicitly accept the rendered design before committing or pushing. No M6 work is authorized.
