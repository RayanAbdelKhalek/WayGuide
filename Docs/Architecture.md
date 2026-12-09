# WayGuide architecture

## Implemented in M1

The M0 assembly boundaries remain. `ApplicationBootstrap` still owns startup and the 60 FPS
target; after loading Campus it attaches the content view to the saved `SceneFlow` component.
SceneFlow, one Input System EventSystem, loading overlay and error message live in Bootstrap.
No singleton, service locator or independent Addressables architecture is introduced.

### Input and camera

`PointerGestures` polls the installed Input System, checks blocking uGUI using cached
EventSystem raycast data, and emits pointer drag, logarithmic zoom, press/release and tap
events. `GestureClassifier` uses travel normalized by the smaller screen dimension and
unscaled duration. Pinch participation, finger-count changes, cancelled input and UI starts
suppress selection. Mode changes require all pointers to release before input resumes.
There are no keyboard movement bindings or twist rotation. Existing template actions are preserved.

`MapCamera` maps pointer rays to a horizontal focus plane for panning and cursor/midpoint
zoom anchoring. It uses exponential smoothing and analytically integrated exponential inertia,
rectangular focus limits, configurable angle/distance limits and bounds-based framing.
Campus and interior instances have independent serialized settings. CameraState captures
focus and distance; reset and entry approach are short unscaled-time animations.

### Content lifecycle

`ExplorationView` holds explicit camera, listener, gesture and Canvas references. CampusView
owns building raycasts and unavailable messaging; BuildingView owns floor presentation modes.
SceneFlow captures campus state before approach, blocks input, fades to a saved overlay,
disables source camera/listener/Canvas, loads the destination additively, binds it, sets it
active and unloads the source. It then fades out and unblocks interaction. Only Bootstrap
has an EventSystem. Busy rejects duplicate requests, and view subscriptions are balanced.

Invalid/missing scene paths are rejected with a dismissible persistent message. If a load
throws or produces no ExplorationView, the partial destination is unloaded and the retained
source is made visible and interactive again, with its pre-entry camera restored. Loading
cannot be cancelled. The coordinator awaits Unity's asynchronous operation; there is no
artificial timeout that would pretend to cancel an engine load still in progress.
Successful return restores Campus camera state and emits ReturnedToCampus, an integration
point for M2 session cleanup; no navigation-session implementation exists yet.

### Building and floor identity

`BuildingDefinition` is the single source of building ID, display name, support flag and
scene path, shared by campus selection and the interior view. `SelectableBuilding` adds
scene-specific colliders, label anchor, renderers and a saved perimeter outline. Tint uses
MaterialPropertyBlock, leaving shared materials intact. The outline is a lightweight ground
perimeter, not an expensive postprocessing silhouette. Label visibility has a future settings hook.

`FloorPresentation` keeps stable ID/name/order, model/presentation/navigation roots, colliders,
label anchor and optional manual bounds. Bounds are cached once from model renderers.
FixedNavigationSpace is a sibling of Presentation, never its child. Visual hits convert with
`navigationRoot.TransformPoint(presentationRoot.InverseTransformPoint(hit))`. This prepares
coordinate registration only; per-floor NavMesh query isolation remains an M2 requirement.

### Perspective overview layout

Floors are sorted by level, ascending in data and descending in the selector. Their model
centers share camera-space depth while their presentation roots are offset along camera up.
`OverviewLayout` projects all eight conservative bounds corners, reserves label clearance,
and iteratively spaces neighboring floors until the configured viewport gap holds at both
scroll endpoints. Each corner's projected Y is affine in vertical camera displacement; pairwise
corner separation therefore cannot have a smaller interior minimum than its endpoint minima.
This accounts for perspective depth, unequal geometry, floor count and aspect ratio.

The camera scrolls parallel to its up vector with fixed perspective/angle/distance. There are
no floor thumbnails, RenderTextures, extra preview cameras or 3D-overview ScrollRects.
Scroll limits frame the bottommost and topmost bounds with UI clearance. Initial position
shows the highest floor. Bounds/layout rebuild only on entering overview or aspect change;
scrolling updates one camera transform. Pinch is ignored; wheel and vertical drag scroll freely
with configurable decay and hard clamping. Very large floor counts prioritize separation over
model size; validate the intended count/aspect during content authoring.

Individual mode restores the chosen presentation root, hides the others, frames its bounds
and reuses MapCamera. A saved entry prefab is instantiated once per configured floor; only
the compact selector uses a clamped UI ScrollRect for long lists. It is not the 3D overview.
Returning to overview rebuilds the same models' layout and starts at the top again.

All geometry, labels and static UI are saved editable objects. uGUI uses a 720×1280 reference
Canvas, safe-area anchors and temporary bundled TMP Liberation Sans resources. Full theme,
Inter, localization and settings remain M5.

## M0 foundation (historical implementation)

`WayGuide.Runtime` uses the `WayGuide` root namespace and feature namespaces.
At M0 its only component was `WayGuide.Core.ApplicationBootstrap`. A saved
`Application` GameObject in Bootstrap owns startup: apply the serialized frame-rate
target (60 by default), load the configured content scene additively if needed, and
make that content scene active. Bootstrap remains loaded as a scene, rather than
moving objects into DontDestroyOnLoad. There is no global singleton or service locator.
Invalid initial scene configuration emits an explicit error and does not attempt a load.

Campus and Building_Prototype are separate saved scenes, each with a camera and light.
No static geometry or UI is created at runtime. The cameras start at a provisional
60-degree angle and are editable; interactive camera architecture belongs to M1.
The build scene order is Bootstrap, Campus, Building_Prototype.

`WayGuide.Editor` references Runtime and URP for explicit one-time scene authoring.
Runtime has no Editor dependency. `WayGuide.Tests.EditMode` and
`WayGuide.Tests.PlayMode` test configuration and actual startup/lifecycle behavior.
Feature subfolders share Runtime for now; split assemblies only when real dependency
boundaries justify it. No empty feature classes, generic framework or future services exist.

## Approved scene lifecycle contract

Bootstrap hosts shared application infrastructure and saved persistent blocking loading UI.
Campus owns exterior presentation, building selection and campus camera state.
Each supported building has a content scene. Entering a building blocks interaction,
zooms/fades where practical, loads asynchronously and unloads Campus. Loading cannot
be cancelled. Returning reloads Campus, restores its camera, and clears the previous
building navigation session. Bootstrap must never be unloaded during those transitions.
The startup-only M0 component is not a general transition controller.

## Planned responsibilities and data relationships

| Area | Responsibility and dependencies |
| --- | --- |
| Core | Shared lifecycle and scene coordination; no building-specific hardcoding |
| Campus | Exterior models, supported/unsupported selection, billboard labels |
| Camera | Configurable independent campus/interior input, boundaries, zoom and transitions |
| Buildings | Building/floor configuration and 3D overview/individual-floor presentation |
| Data | Building ScriptableObject directories, stable POI/floor/connector/category IDs |
| Search | Ranked normalized bilingual matching across directory metadata |
| Navigation | Per-floor NavMesh queries, logical connector graph, complete-route Dijkstra |
| UI | Editable uGUI/TMP hierarchies, dynamic prefab instances, safe area and portrait layout |
| Settings/Localization | Local preferences, English/Turkish Unity Localization, theme binding |
| Editor | Authoring, stable-ID management, CSV, placement, validation (M4) |

Each building directory refers to its floors and searchable POIs. A POI has a stable
internal ID, names/codes/aliases/occupants/categories and flags. Physical scene components
bind that ID to entrance transforms, selection colliders and a label anchor. The metadata
outlives replaceable geometry. Duplicate display names do not imply duplicate IDs.
Connectors explicitly link floor endpoints with stable IDs and physical traversal costs.
Navigation session state owns confirmed origin/destination and the current route;
endpoint changes invalidate that route immediately. Navigate is an explicit action.

## Planned navigation/presentation separation (M2)

Navigation geometry and baked per-floor data stay in stable navigation space. Overview
presentation can separate/reposition actual floor models without moving navigation data.
Visual hits must be converted through the selected floor's presentation-to-local mapping,
then to that floor's navigation space before queries. Results are stored in floor-local
coordinates and transformed through the relevant presentation transform when rendered.
Imported models need not share origins; explicit floor registration transforms will align them.

Per-floor query isolation is a required invariant, not yet an implemented mechanism.
Choose and test a strategy before M2 (for example spatially isolated registered NavMeshes
with explicit per-floor query constraints); a nearest sample on arbitrary overlapping
NavMeshes is unacceptable. Floor identity must remain unambiguous in every query.

NavMesh horizontal path lengths and explicit stair/elevator costs feed Dijkstra's algorithm.
Evaluate all valid origin exits, destination entrances and full connector alternatives.
Ordinary rooms are excluded from baking; publicly traversable spaces are explicit exceptions.
An elevator preference may fall back to stairs with a clear message. No greedy nearest-stair
selection, live positioning, waiting simulation or automatic route recalculation is planned.

## Planned presentation and extensibility

Overview uses actual floor models separated vertically in projected camera space, with
calculated bounds and free bounded scrolling. It is not a ScrollRect or thumbnail interface.
One main camera is preferred. Routes follow floor transforms in either view mode.
Building definitions, model references, floor counts and POI data must be authored without
code changes when replacing models or adding supported buildings. Navigation colors remain
independent from the Inspector-editable UI theme. Full behavior is in Requirements.md.
