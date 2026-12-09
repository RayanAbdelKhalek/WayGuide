# WayGuide architecture

## Implemented in M0

`WayGuide.Runtime` uses the `WayGuide` root namespace and feature namespaces.
Currently its only component is `WayGuide.Core.ApplicationBootstrap`. A saved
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

## Planned scene lifecycle (M1 onward)

Bootstrap will host shared application services and saved persistent blocking loading UI.
Campus will own exterior presentation, building selection and campus camera state.
Each supported building will have a content scene. Entering a building blocks interaction,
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
