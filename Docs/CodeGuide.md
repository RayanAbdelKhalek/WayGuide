# WayGuide Code Guide

Current scope: M0–M4. Read this alongside ConfigurationGuide.md for exact Inspector settings.
All paths below are relative to the repository. See the M3 section for offline search.

## Architecture in plain language

WayGuide has a persistent Bootstrap scene and one active content scene. Campus lets the user
choose a building. A building shows the same floor models either individually or in an exploded
3D overview. Camera controls move the camera, never the navigation data. Each floor has its own
baked NavMesh; a small logical graph joins stair/elevator approaches. Dijkstra chooses the
lowest complete cost across all valid exits, connectors and destination entrances. The result
is data in floor-local coordinates, which renderers display under movable floor roots.

```mermaid
flowchart LR
    Bootstrap[ApplicationBootstrap] --> Flow[SceneFlow in Bootstrap]
    Flow --> Campus[CampusView]
    Flow --> Building[BuildingView]
    Pointer[PointerGestures] --> Campus
    Pointer --> Building
    Building --> Camera[MapCamera]
    Pointer --> Navigation[BuildingNavigation]
    Navigation --> Session[NavigationSession]
    Navigation --> Planner[RoutePlanner]
    Planner --> Queries[FloorNavigation + baked NavMeshes]
    Planner --> Graph[Dijkstra]
    Session --> Display[RouteDisplay]
    Building --> Floors[FloorPresentation]
    Display --> Floors
```

References are serialized fields or direct constructor arguments, not a global singleton or
service locator. Runtime, Editor and test assemblies are separate. Unity APIs stay on the main
thread; route calculations yield between batches of native queries.

## Folder and script inventory

All script paths in this table start at `Assets/WayGuide/Scripts/`.

| File | Responsibility and important dependencies |
| --- | --- |
| Core/ApplicationBootstrap.cs | Startup frame target and additive Campus load; attaches the view to SceneFlow. |
| Core/SceneFlow.cs | Persistent loading/fade/error Canvas, content transitions, source retention on failure, campus camera snapshot. |
| Core/ExplorationView.cs | Shared explicit camera, gestures, listener and Canvas references; interaction/visibility gates. |
| Campus/CampusView.cs | Building raycasts, pressed feedback, unsupported message and reset; uses SceneFlow. |
| Campus/SelectableBuilding.cs | Physical building colliders, label and property-block tint/outline, referencing BuildingDefinition. |
| Data/BuildingDefinition.cs | Stable building identity, supported flag and enabled scene path. |
| Camera/PointerGestures.cs | Input System polling, UI gates, pointer ownership, touch IDs, tap/pan/pinch/twist and right-button events. |
| Camera/GestureClassifier.cs | Pure travel/time/suppression rules deciding whether release can be a tap. |
| Camera/MapCamera.cs | CameraState (focus/distance/yaw), ray-plane pan, anchored logarithmic zoom, horizontal orbit, smoothing/inertia/bounds. |
| Buildings/BuildingView.cs | Floor order/selector, overview versus individual mode, permitted input routing and fixed overview camera. |
| Buildings/FloorPresentation.cs | Stable identity; fixed navigation, movable presentation and replaceable model references; cached framing bounds. |
| Buildings/OverviewLayout.cs | Projects conservative corners and separates floors at both scroll endpoints. |
| Navigation/FloorNavigation.cs | Floor-filtered sampling and complete native paths; fixed/visual coordinate conversion. |
| Navigation/NavigationConnector.cs | ConnectorKind, ConnectorStop, StairConnection and NavigationConnector configuration/validation. |
| Navigation/RoomLocation.cs | Physical stable-ID binding to floor, entrances, selection colliders, directory metadata and highlight. |
| Navigation/RouteGraph.cs | RouteNode, RouteEdge, NavigationRoute data and Dijkstra solver; no renderer ownership. |
| Navigation/RoutePlanner.cs | Configuration validation/signature, fixed graph cache, dynamic endpoint candidates and preference/fallback searches. |
| Navigation/NavigationSession.cs | NavigationEndpoint, selection/calculation enums and session state; revision-based invalidation. |
| Navigation/BuildingNavigation.cs | Saved button bindings, world/marker selection, calculation coroutine and prioritized status messages. |
| Navigation/RouteDisplay.cs | Reused lines and three marker types; local-space placement and persisted style/motion preferences. |
| UI/SafeArea.cs | Updates Canvas anchors only when screen/safe area changes. |
| UI/BillboardLabel.cs | Faces a label toward the assigned camera, including after orbiting. |
| UI/FloorSelectorEntry.cs | Binds a dynamic prefab button to a floor action and selected color. |
| Editor/FoundationPackages.cs | Historical batch-only approved package installer; do not rerun or add packages for refinements. |
| Editor/FoundationSetup.cs | One-time M0 scenes/settings authoring, refuses overwrite. |
| Editor/ExplorationSetup.cs | One-time M1 scene/UI/prefab authoring, TMP import and explicit reference/presentation passes. |
| Editor/NavigationSetup.cs | One-time M2 prototype authoring, plus reusable rebake and open-building validation menus. |
| Editor/CameraSetup.cs | One-time M2.1 camera serialization migration preserving existing pan values and references. |

`Scenes/`, `Data/Buildings/`, `Data/Navigation/`, `Prefabs/UI/`, `Prefabs/Navigation/` and
`Art/Materials/` contain the saved assets. `Art/Materials/Route.shader` implements route patterns.
Runtime never reconstructs static Canvas/model hierarchies. Dynamic floor buttons and markers
instantiate saved prefabs; calculated lines are dynamic geometry.

Tests under `Assets/WayGuide/Tests/`: FoundationConfigurationTests and BootstrapLifecycleTests
cover M0; ExplorationMathTests and ExplorationLifecycleTests cover M1; NavigationLogicTests and
NavigationIntegrationTests cover M2; CameraRefinementTests covers M2.1. All earlier tests are retained.

## Execution flows

### Startup and content transitions

ApplicationBootstrap.Start applies the FPS target, loads Campus additively and attaches its
ExplorationView to SceneFlow. Bootstrap remains loaded with the sole EventSystem and loading UI.
CampusView selects a BuildingDefinition. SceneFlow.Enter validates its scene, captures the campus
CameraState and blocks input. Transition approaches the building, fades in, hides the source,
loads the destination additively and checks for a usable ExplorationView. Only then does it
unload the source. Failure restores the retained source and camera. ReturnToCampus reloads
Campus and restores its snapshot. Unloading the building clears its navigation session.

### Input and camera

PointerGestures.Update reads touches by stable touch ID before falling back to mouse input.
A gesture starting over UI stays blocked. GestureClassifier measures travel relative to the
smaller screen dimension and unscaled duration. Drag, pinch, pointer changes and cancellation
suppress taps. A release/cancel notification ends marker ownership; M1's Released notification
also clears pressed visual feedback during ordinary drags.

Right-button gestures are a separate ownership path: they emit only horizontal rotation,
never primary Pressed/Tapped/Dragged. Mixed left/right input is blocked until release. Touch
pairs use a logarithmic span ratio for pinch and SignedAngle for the shortest angular delta.
IDs are sorted; changed IDs/counts rebase instead of emitting a jump. Twist accumulates until
Twist Threshold is crossed, then consumes the dead zone. Too-small spans rebase as well.
Cancel/focus loss/mode changes require every held pointer to release before input resumes.

CampusView subscribes to pan, pinch and wheel only. BuildingView subscribes to rotation but
MapCamera permits it only in individual mode. Overview disables movement/rotation and retains
its own fixed orientation and scroll calculation. SetInteraction also gates MapCamera itself,
so loading/reset locks block direct camera commands, not only input polling.

MapCamera converts screen rays to its horizontal focus plane for panning. This automatically
accounts for yaw. Zoom changes distance exponentially and translates focus by the before/after
ray-plane difference to keep the cursor/midpoint anchored, subject to boundaries. Wheel and
pinch use separate sensitivities: normalized wheel units must not be divided by 120 again.
Only explicit native Windows scroll mode receives that conversion. No zoom delta-time factor.

CameraState includes yaw. Apply uses rotation (inclination, yaw, zero roll), then positions the
camera at focus minus forward times distance. Orbit changes yaw only, preserving focus/distance.
Pan and yaw smoothing use exponential response independent of frame rate. Pan inertia decays
analytically; there is no rotational inertia. World X/Z focus limits remain fixed under rotation.
M1 never retained per-floor camera states, so selecting a floor still frames it at Default Yaw.
Campus capture/restore and reset/approach animation now carry yaw too. Overview remains yaw zero.

### Floor presentation

BuildingView sorts floors by Level, creates selector entries highest-first and initializes cached
model bounds. OverviewLayout transforms all eight corners into camera coordinates, determines
shared depth and adds camera-up offsets until adjacent projected envelopes meet Floor Gap at
both scroll extremes. Because projected Y is affine in scroll, the endpoint checks cover the
intermediate range. Overview scrolls the camera, not a thumbnail UI. Individual mode restores
that floor's presentation position and hides the others. Fixed navigation roots never move.

### Endpoint selection and complete route calculation

BuildingNavigation starts explicit origin/destination selection. Room raycasts resolve physical
bindings; arbitrary origins convert a selected visual hit to floor-local coordinates and sample
only that floor's mesh. Marker dragging owns the gesture and uses the presentation plane,
preventing simultaneous camera pan. Confirm copies Pending into a confirmed endpoint. Navigate
is a separate action. Any endpoint/preference edit invalidates the previous route immediately.

RoutePlanner validates floor/connector identity and approaches. Each floor has a unique agent
type and all global NavMesh calls use its filter. Ordinary rooms have entrances rather than
walkable interiors. A valid horizontal edge must have PathComplete status, matching endpoints
and filtered corners in local bounds; length is the sum of native world-space corner distances.

The fixed graph contains connector stops, native same-floor paths and explicit vertical links.
Stairs cost configured walking length; elevator cost is fixed-world Y distance only. A signature
invalidates cached edges when relevant fixed configuration changes. Visual transforms are not
part of that signature. Dynamic exits/entrances are added to a copied graph only on Navigate.

Dijkstra starts every valid origin exit at zero. FindNearestUnvisited settles the nearest known
node; edge relaxation replaces a predecessor only for a strictly smaller cost. Stable index
order resolves exact ties, including zero-cost edges without parent cycles. The first settled
destination entrance wins globally. Reconstruct walks predecessor edges backward and reverses
them. This evaluates whole routes, not the closest stair. Intermediate floors are permitted.
Elevator preference first excludes stairs, then retries all connectors with a visible fallback
flag if needed. The coroutine yields every eight native queries and never uses Unity on workers.

### Session, routes and rendering

NavigationSession owns pending/confirmed endpoints, preference, status/error and Route. Its
Revision increases when an edit invalidates work. BuildingNavigation ignores a result with an
obsolete revision; a failed calculation cannot leave the old line visible. View/camera changes
do not call the planner. Building unload clears the session and destroys its scene-owned visuals.

RouteDisplay resolves each edge's floor from its source node and renders floor-local corners
under Presentation. TransformZ aligns the ribbon with the floor; inverse rotation preserves the
stored point frame. Logical vertical edges get connector markers, not lines across empty gaps.
Markers distinguish origin/destination and the selected room's saved highlight is toggled.
Route.shader clips tiled UVs into solid/dash/arrow patterns; shader time moves the pattern without
per-dash objects or Update allocations. Appearance persists in namespaced PlayerPrefs keys.

## Maintainability review and tradeoffs

Reviewed all project-owned runtime, Editor and test scripts, excluding package/generated code.
Feature folders, namespaces and assembly separation are appropriate; no architecture replacement
was justified. Concrete problems were dense gesture ownership logic, hidden wheel units, combined
mouse/touch settings, compressed Dijkstra traversal and missing Inspector/class explanations.
M2.1 splits pointer reading/right-button processing/primary gesture processing, names Dijkstra's
frontier/reconstruction steps, separates navigation status formatting, groups Inspector fields
and documents coordinate/cache/lifecycle restrictions. Existing APIs and GUIDs remain stable;
FormerlySerializedAs migrates renamed camera fields.

Historical Editor authoring scripts are large and repeat small construction/serialization helpers.
They are explicit one-time tools; extracting a generic framework would add coupling without
helping runtime maintenance. They remain documented, with the old camera field references updated.
Some compact low-risk helper methods remain; future changes should improve the touched logic
rather than mechanically reformat the whole repository. No unused service/interface layer was added.
Stored RoomLocation label anchors and public-space flags are intentional authoring/future-directory
bindings, not reason to delete serialized data. Runtime searches occur at scene attachment, not
in ordinary camera movement. Model scale, query bounds and navigation roots remain content-author
responsibilities. The native corner paths are deliberately unsmoothed for correctness.

## Common modifications and investigation map

- Adjust camera feel: Main Camera > Map Camera, then ConfigurationGuide. Start with device-specific
  sensitivities. Do not edit PointerGestures wheel-unit conversion to change user preference.
- Change a gesture: PointerGestures emits device semantics; CampusView/BuildingView restrict mode;
  MapCamera applies math. Add input-transition tests before changing ownership rules.
- Fix a selection problem: UI gate -> screen ray -> collider array -> floor-local conversion ->
  FloorNavigation.TrySample. Do not increase snap radius to hide wrong floor registration.
- Add a floor/building/room: follow IntegrationGuide; extend serialized arrays and assign unique
  IDs/agent type/bake. No hardcoded runtime floor count is needed.
- Investigate a bad route: validate baked paths, connector costs and entrances before Dijkstra.
  RoutePlanner.PathQueries helps distinguish calculation from presentation-only changes.
- Change route appearance: RouteDisplay fields/material and Route.shader; do not change graph costs.
- Edit directory metadata using the M3 workflow below.
- Change transitions: SceneFlow retains ownership; don't introduce DontDestroyOnLoad duplicates.

## Presentation rehearsal

Explain the project in this order: (1) Bootstrap survives scene changes, (2) input is translated
into mode-appropriate camera/selection actions, (3) the same visual floors can move independently
of fixed navigation, (4) NavMeshes supply real corridor costs while logical connectors join
floors, (5) Dijkstra chooses the cheapest complete route, and (6) floor-local renderers display it.
Demonstrate confirmed endpoints and explicit Navigate, rotate to see behind a wall, switch to
overview without recalculation, then return to campus to clear the session. Explain that elevator
preference is a routing choice, not accessibility certification or live positioning.

## M3 offline directory and search

For a presentation, trace **Çağla Şahin → D102 → D301 → Navigate**. Campus can answer
“where does this professor teach?” from saved assets alone. A name can refer to several
rooms, so the user chooses the room. Only after confirmation does Unity load the building,
find its physical doorways and ask for a starting point. The map and search share one session.

All paths here start at Assets/WayGuide/Scripts. Data/BuildingDefinition.cs links a supported
building to Data/BuildingDirectory.cs. Its Poi records hold searchable text, the stable floor ID,
a campus-readable floor caption, optional Professor entries and reusable Data/PoiCategory.cs
assets. Navigation/RoomLocation.cs owns colliders, label anchor, highlight, public-space flag
and entrances. BuildingNavigation.Awake binds display text by stable ID. ModeChanged toggles
the text component so hidden labels still have usable anchor transforms. A building ID plus
a building-local POI ID survives name, code, professor and hierarchy changes.

### Matching and ordering

Data/DestinationSearch.cs builds one Row per destination at panel startup. Campus uses
CampusView.Buildings and includes building rows, even Library. BuildingView supplies a single
definition and excludes building rows. Hidden rooms are skipped. A specific category excludes
building rows. Category options come from searchable entries. Each row caches normalized names,
aliases, category terms, codes and professor names. Descriptions appear during inspection only.
The best field score wins once per room. Multiple professors remain visible in the caption.

Normalize maps uppercase dotted İ and lowercase dotless ı to i before invariant lowercase,
decomposes Unicode accents and drops combining marks. Non-alphanumeric runs become a single
space, with outer spaces removed. Thus ÇĞÖŞÜ becomes cgosu. Original strings stay intact.
Only person fields and corresponding queries skip leading whole title words such as Prof,
Professor, Dr, Doç, Doktor, Öğr and Üyesi. Internal substrings survive. Code comparisons
also remove spaces. Only codes get O/0 and I/l/1 equivalence, after ordinary exact and prefix
checks, with a minimum three-character confusion query. D101 never becomes D102 by edit distance.

Rank assigns tiers 0 through 6 for exact, exact alias, prefix, substring, unordered word
prefixes within a field, code confusion, then one edit. Within a tier, codes precede names,
people and categories. Ordinal building and POI IDs settle ties. Short or numeric text skips
fuzzy matching. OneEdit scans the common prefix, then checks the remaining suffix after one
insertion, deletion, substitution or adjacent swap. With distance limited to one, these exhaust
the possible repairs in linear time and constant extra space per pair. This avoids a full
distance matrix. Candidate words and whole fields are checked. Queries over 64 normalized
characters skip fuzzy matching. Find scans cached fields on changes and sorts matching rows
in O(R log R) for R results. Token splitting and sorting still allocate per query.

### UI and endpoint lifecycle

UI/DirectoryPanel.cs owns the saved modal, input events, cycling category filter, reusable
button pool and preview. Map gestures and direct camera movement are suspended while open.
Android adjusts the list bottom using reported keyboard overlap. Inspect dismisses keyboard
input. Closing a preview leaves existing endpoints intact. The heading identifies origin mode
only after Set start or the post-campus start prompt. Otherwise building search sets a destination.

CampusView.EnterRoom passes the two IDs to Core/SceneFlow.cs. They live only in that transition
coroutine. The source survives until the new view has started and ConfirmSearch succeeds.
A missing binding or mismatched building unloads the destination and restores campus. Success
begins origin selection. Building-only choices use CampusView.Select, including unavailable
feedback. BuildingNavigation.Resolve checks unique binding, floor membership, collider and
a sampled entrance before selecting the existing floor and calling Begin, SelectRoom and
Confirm. This invalidates an old route, preserves the other endpoint and leaves calculation
to Navigate. RoutePlanner still evaluates all entrances. No directory search calls Dijkstra.

Tests live in Assets/WayGuide/Tests/EditMode/DirectoryTests.cs and
Tests/PlayMode/DirectoryIntegrationTests.cs. Investigate empty results by checking Searchable,
category, aliases and scope first. For a failed confirmation run Validate open building and
compare the two stable IDs, floor, selection colliders and entrances.

## M4 · Unity authoring

All manager files live in Assets/WayGuide/Scripts/Editor, compiled only into WayGuide.Editor.
The player receives the saved assets and scene data. Its only M4 responsibilities are retaining
person IDs and respecting the pending flag in search, map room selection and label display.

| File | Role |
|---|---|
| BuildingManager.cs | Tools menu, context refresh, building registration UI, scene shell, floor binding, explicit bakes |
| ManagerRooms.cs | Rooms, colliders, entrances, connector stops and measured links |
| ManagerScene.cs | Scoped Scene View callbacks, placement, cancellation and overlay drawing |
| ManagerMetadata.cs | Categories, ID-based staff synchronization, import preview, validation UI and identity repair |
| BuildingAuthoring.cs | Shared typed scene edits, creation Undo, serialized arrays, floor caption synchronization |
| BuildingChecks.cs | Read-only checks with target objects and severity, filtered sampling and network connectivity |
| DirectoryCsv.cs | CSV state machine, nested fields, preview, stale data checks and grouped Undo |

The four window files are partial declarations of one EditorWindow, sharing a selection without
static global state. Opening it reads existing definitions. Expensive validation runs on request.
Scene View placement listens only while the window is enabled. During a placement the tool
raycasts directly against colliders from the selected visual subtree. A world-space hit becomes
a local point via Presentation.InverseTransformPoint. An entrance is converted into the room
parent frame. A connector stop uses the same floor-local coordinates below the fixed root.
This is why matching axes and scale matter. Ordinary drawing uses Handles and makes no scene objects.

CSV parsing tracks quoted and closed fields, keeping delimiters and newlines inside quotes.
Doubled quotes decode to one. Preview maps IDs, checks duplicates and resolves categories and
floors before any writes. Apply checks the current snapshot again, records the directory and
uses a single Undo group for paired scene operations. Failures revert that group. A generated
ID is stored once on both halves. Imported rooms start at local zero with awaitingPlacement.
The requested searchable flag survives. Activation requires an explicit confirmation after
physical checks. Omission does not delete records.

Validation reuses FloorNavigation.TrySample and NavigationConnector.Validate. A set of reachable
floors expands through validated connector stop groups until no new level is needed. This tests
logical reachability. Dijkstra and actual same-floor paths remain the final route test. Four
temporary isolated surfaces and three stair links exercise that distinction in ManagerTests.
No global agent type is created by the tests. See BuildingManagerGuide.md for the full workflow.

## M5 walkthrough

Start in Assets/WayGuide/Scripts/Core/ApplicationBootstrap.cs. After Bootstrap attaches the campus, UI/MobileMenu.Begin checks whether the person confirmed a language. Picking an option only changes the pending choice. Continue commits it and unlocks the map. The same menu opens over either scene. It disables gestures and map controls while preserving the map, floor, camera and session.

Core/AppSettings.cs is the single reader and writer of preferences. Save raises Changed. UI/ThemeBinding.cs reads the shared palette and font by role. Its text key can use a Unity Localization table entry. Scene-specific data uses the same service to choose metadata. For example, UI/DirectoryPanel.cs asks the existing index for both languages, then formats just the visible rows in the selected language. Selection still requires confirmation. No translated name is used as an ID.

Buildings/BuildingView.Translate relabels the floor selector and world labels without entering a different floor. Campus/SelectableBuilding and Navigation/RoomLocation toggle only TMP text. Navigation/BuildingNavigation updates prompts and endpoint summaries. Navigation/RouteDisplay changes the shader property block on pooled lines. The planner is never called for a language or style change.

Core/FramePolicy.cs counts frames over unscaled time windows. An interruption clears incomplete evidence. A single slow window cannot lower the target. ApplicationBootstrap applies the decision and MobileMenu displays the target, which can differ from measured FPS.

Back uses the Input System Escape key, including Android Back when delivered by Unity. Loading, camera animation and unconfirmed first launch guard the action. Priority is confirmation, settings, transition error, filter list, search, campus message or pending selection, floor to overview, overview to campus, then exit prompt. Only explicit Exit quits a player. The Editor stays open. Android may consume Back first to dismiss its keyboard.

## M5.1 presentation walkthrough

Open Assets/WayGuide/Scripts/UI. Start at NavigationSheet.Present. It reads the navigation session, determines whether this is browsing, room inspection, endpoint placement or route review, and exposes the corresponding saved actions. A room tap is a local preview. Only UseRoom changes the destination. A change to the session revision, calculation status or mode can change the default sheet state. A preference refresh leaves a user's expansion choice intact. The UI never calls the planner during a drag.

SheetHandle sends uGUI drag events to BottomSheet. Begin captures one pointer, cancels map gestures and converts the press into SafeArea units. Move changes the bottom-anchored panel height. Release snaps to the nearer state. The body scrolls separately. PointerGestures ignores input owned by the handle, then waits for release. FloorRail uses whatever vertical room remains above the sheet. OverlayFade uses unscaled time. SwitchIndicator communicates state by knob position.

In Buildings/OverviewLayout, each corner has camera-space height y, depth z and floor offset h. With distance d, scroll s and tangent t of half the vertical field of view, its normalized height is 0.5 + (y + h - s) / (2t(d + z)). Solve for s at the measured lower and upper boundaries to obtain the two limits. The lower limit uses the smallest allowable scroll across corners, the upper limit the largest. The separation pass checks a conservative interval. BuildingView.FitOverview only updates the limits when the visible rectangle changes. Cached corners avoid repeated mesh work. Individual views use the area when framing and preserve manual controls afterward. This leaves touch coordinates and navigation coordinates independent of the UI.

### M5.1 confirmation and framing

DirectoryPanel.ShowPreview binds the selected row to separate plain TMP fields and refreshes them on language changes. The view still owns the pending selection until Confirm. Editing the query switches back to pooled results.

MapCamera.Frame offsets the initial aim horizontally for the active individual-floor rail. For a corner at local depth z, perspective uses distance + z. Subtracting the target center slope times z before fitting accounts for the different projection of near and far corners. The lateral offset leaves focus height and pointer projection intact. No continuous camera correction runs during gestures.

### Floor selector synchronization

BuildingView.SelectedFloor owns selection. RebuildSelector binds each generated button to FloorPresentation.Id and reapplies selection after binding. SelectFloor activates the controls before RefreshSelection so the first ThemeBinding.Awake cannot overwrite the highlight. Overview clears selection. The label, model, directory and button paths converge on SelectFloor. Settings and Search preserve the underlying controls. No extra Inspector settings are required.

### Same-floor routing while adding levels

RoutePlanner.Validate() still checks the entire building. Calculate first checks that both endpoints belong to the registered floors. For two endpoints on one ready floor, an unfinished sibling selects a request-local graph without connector nodes. The same Resolve, Horizontal, FloorNavigation.TryPath and Dijkstra steps still choose among all entrances. Cached connector edges stay out of this request. A fully ready building keeps the complete graph, including possible detours. Cross-floor requests still require full validation.

Missing or duplicate floor IDs and conflicts with active query agents remain errors. A failed request reports its internal reason once in the Editor or a Development Build. The sheet keeps its localized message. For an unfinished building, use Validate floor for each pilot floor and Validate building before testing across levels.
