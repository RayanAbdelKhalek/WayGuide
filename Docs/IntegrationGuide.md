# Model integration guide — intended workflow

**M2 status:** editable exploration, baked floor navigation, physical room bindings, connectors and navigation UI are implemented. Use the M2 navigation authoring section below for concrete baking and integration instructions. Full directory/import tools remain deferred; the opening list records the longer-term workflow.

1. Keep source Blender files and exported FBX under `Assets/WayGuide/Art/Models` with Git LFS.
   Preserve .meta files when replacing assets; do not delete/reimport references unnecessarily.
2. The owner supplies campus terrain/exteriors and separate FBX floor models. Campus terrain
   is visual-only and must not enter indoor pathfinding. Eğitim Sarayı has ground through third floors.
3. Use a building content scene and one independently configurable registration root per floor.
   Manually align models; do not assume common origins or precise architectural measurements.
   Check scale, axes and alignment in Unity before binding POIs.
4. Keep replaceable visual models beneath presentation transforms. Keep fixed navigation
   geometry/data separate; invisible simplified navigation geometry is allowed. Visual and
   navigation geometry need not match exactly. Exploded overview must not move baked data.
5. Create or reuse one building directory asset. Preserve stable POI IDs, metadata and aliases
   when replacing a model. Bind scene POIs to IDs, entrance transforms, manual selection colliders
   (including multiple/mesh colliders when appropriate) and label anchors. Tools are pending M4.
6. Designate corridors, lobbies, public halls and explicit public traversal spaces for baking.
   Exclude ordinary classroom/office interiors and selection colliders. Add one or more room
   entrances on valid walkable space. Review narrow corridors before choosing agent radius.
7. Bake per-floor NavMesh data after the M2 isolation strategy is implemented. Verify queries
   cannot hit a different floor, including stacked overlapping presentation floors. Retest
   visual-to-navigation conversion after alignment changes.
8. Link stairs/elevators explicitly by stable connector IDs and floor endpoints. Author physical
   traversal costs; evaluate complete multi-floor routes and all room exits/entrances.
9. Render routes using floor-local segments under presentation transforms. Check individual
   and overview modes, z-fighting offsets, destination highlight and route persistence.
10. Run authoring validation, automated tests, disconnected Android tests and Honor X8a profiling.
    Confirm bilingual labels/glyphs, selection colliders, unreachable paths, elevator fallback,
    floor alignment and data preservation. Document measured results before integration sign-off.

Do not recreate the directory merely to replace visual geometry. Exact asset schemas,
Editor window commands, CSV headers, bake settings and validation menus will be documented
when implemented. Inter's license must accompany its future import; the final logo is owner-supplied.

## Replace a placeholder model (implemented M1)

1. Open Campus or Building_Prototype outside Play Mode. Save a version-control checkpoint.
2. Keep the BuildingExploration/FloorPresentation components and each floor's Presentation
   and FixedNavigationSpace roots. Replace children of ReplaceableModel with your imported
   geometry. Align it locally; unit-scale floor roots are the simplest supported authoring convention.
3. Keep fixed navigation registration separate from movable presentation. Do not parent
   FixedNavigationSpace beneath Presentation. It can be manually aligned independently.
4. Assign Model Root and Presentation Root. Calculated bounds use model renderers once at
   startup; disable Calculate Model Bounds and set Framing Bounds for invisible/helper geometry
   or unusual renderer bounds. Do not include decorative outliers in the model bounds accidentally.
5. Configure colliders manually and set their layer to WayGuideSelection. Include all geometry
   selection colliders and the floor-name collider in Selection Colliders. Assign Label Anchor.
   POI selection/baking distinctions will be implemented in later milestones.
6. Adjust the label position/width so it stays within the overview clearance envelope. Validate
   long names at each supported aspect ratio; no room labels should appear in overview.
7. Test both views and all scroll positions. Do not save Play Mode presentation offsets back
   into the authored scene. The fixed navigation roots must remain stationary.

## Add a floor (implemented M1)

Duplicate a floor hierarchy in the Editor, assign a new stable ID and display name, set its
Level, adjust fixed navigation registration, replace/align model children and update collider
references. Add its FloorPresentation component to BuildingView.Floors. Array order does not
matter; levels are sorted. Use unique IDs and unique level indices within the building.
The selector instantiates saved FloorSelectorEntry prefabs dynamically and needs no new code
or hardcoded button. Test unequal model bounds and the intended floor count/aspect ratios.

## Add a supported building (implemented M1)

Create a BuildingDefinition via Assets > Create > WayGuide > Building. Set unique ID,
display name, Supported and the full enabled scene path. Create/copy a building content scene,
configure its BuildingView with that same definition and floor references, and add the scene
to the shared Build Profiles scene list (Bootstrap remains first). Do not duplicate Bootstrap
services or EventSystem into a content scene. Assign its camera/listener, MapCamera,
PointerGestures, Canvas and title/selector references.

On Campus, duplicate a SelectableBuilding hierarchy, replace its exterior model, assign the
same definition, selection colliders, label anchor, tinted renderers and perimeter outline.
Add the component to CampusView.Buildings. Unsupported definitions need no target scene.
Selection/load algorithms do not require changes. Keep selection colliders on WayGuideSelection.

## Inspector tuning

- MapCamera: angle, min/max distance, pan/zoom sensitivity, smoothing, inertia, movement
  rectangle and content bounds. Campus and building cameras are independent instances.
- PointerGestures: normalized drag threshold and maximum tap duration.
- BuildingView: viewport floor gap, scroll sensitivity/decay, floor references and selector prefab.
- SceneFlow in Bootstrap: approach/fade durations and saved overlay/error references.
- CampusView: selection mask, building list, unavailable message duration.
- FloorPresentation: stable identity/order, roots, colliders, label and bounds policy.

The one-time ExplorationSetup script is a reproducible authoring record, not a regeneration
workflow for user-edited scenes. It refuses to overwrite an existing prototype definition.

## M2 navigation authoring and replacement workflow

The M2 section supersedes earlier statements that navigation/physical POI configuration is
pending. Work outside Play Mode and save the scene after edits. Do not rerun Author M2
prototype once on an existing M2 scene; it intentionally refuses destructive re-authoring.

### Replace and align a floor

Keep FloorPresentation, FloorNavigation, FixedNavigationSpace and Presentation. Replace only
ReplaceableModel children. Apply imported origin/axis/scale corrections on the model child.
The canonical floor-local frame is Presentation; navigation geometry is authored in the same
local frame beneath FixedNavigationSpace. Fixed roots use real floor elevations (prototype:
0, 4, 8 metres), unit scale and no animated transforms. Rotation/translation registration is
supported; do not scale a NavMeshSurface root because Unity does not scale loaded baked data.
Keep room bindings/entrances outside ReplaceableModel so replacing meshes preserves IDs.
Rebind room/floor selection colliders, use WayGuideSelection, and update framing bounds.
A selection collider should cover the visible room surface; walls can use separate colliders.

### Dedicated walkable geometry and baking

1. Select FixedNavigationSpace/NavMeshSurface. Collect Objects = Current Object Hierarchy;
   Use Geometry = Physics Colliders; Include Layers = Ignore Raycast. Only dedicated navigation
   colliders are on that layer under this root; visible geometry and POI colliders are elsewhere.
2. Edit the saved boxes under EditableNavigationGeometry to cover corridors/public spaces and
   their connecting doorways. Leave ordinary room interiors empty. Add blocking wall geometry
   or split walkable slabs around obstacles. PubliclyTraversable is explicit room metadata;
   it does not silently generate geometry or change a bake. Author both deliberately.
3. Window > AI > Navigation contains one named agent type per floor. Keep the floor's unique
   type on its surface. Initial settings: radius .25, height 1.8, climb .2, slope 40; surface voxel
   .05. These use provisional metre-scale geometry, with 3 m corridors and ~1.1–1.25 m doors.
   Increasing radius can close doors. Check narrow passages after any change.
4. Use the surface's Bake button, or WayGuide > Navigation > Rebake configured floors in open
   scene. The latter preserves existing NavMesh asset identities while updating data. Save scene.
   Baked assets are in Assets/WayGuide/Data/Navigation; runtime never bakes.
5. Set FloorNavigation Local Query Bounds to contain that floor's local navigation geometry.
   Set Snapping Tolerance (initial .45) for small errors, not for bridging inaccessible areas.
   Run WayGuide > Navigation > Validate open building, then the PlayMode suite.

### Rooms and entrances

Create a RoomLocation on a saved object below Presentation. Set a unique stable directory ID,
FloorNavigation reference, selection collider array and label
anchor. Create entrance transforms below Presentation on the corridor side of each doorway;
assign every entrance to the array. Ordinary room interiors remain outside the NavMesh. For a
multi-entrance room, create actual door openings and distinct valid approach transforms; all
valid choices are evaluated globally. Assign a saved highlight object, normally a thin surface
or outline with its collider removed. Public hall geometry is separately baked as above.

### Stairs and elevators

Create a NavigationConnector outside movable presentation. Assign unique ID, enabled state,
type and Stops. Each stop references its FloorNavigation and an approach Transform below that
floor's FixedNavigationSpace; place it on baked walkable space. For stairs, add explicit
StairConnections using zero-based stop indices and actual approximate walking lengths, including
flights/landings rather than vertical height only. Connections are bidirectional. The prototype
uses 8 m per flight for A and 10 m for B. Every configured stair stop must be connected within
that system; split disconnected independent systems into separate components.

For an elevator, list any served floors; no stair pairs are needed. Every served pair connects
using absolute fixed approach Y difference only. No waiting time or accessibility guarantee.
Add connectors to BuildingNavigation.Connectors. Disabled connectors are excluded. Fallback
from an unavailable elevator-only route is explicitly reported when stairs are required.

### Add a fourth floor / remove the elevator

Duplicate a floor hierarchy, replace model, assign new floor ID/name/Level, and adjust fixed
physical elevation. Create a NEW agent type in Navigation window and assign it to the copied
surface. Clear its copied NavMesh reference and bake to a NEW floor asset; never share another
floor's agent type or overwrite its bake. Rebind FloorNavigation's Floor/Surface references,
room floor references and unique room IDs. Add the floor to BuildingView.Floors and
BuildingNavigation.Floors; add physical bindings to BuildingNavigation.Rooms. Extend each
stair system with explicit stops/pairs as appropriate. Array sizes are not hardcoded.
Remove/disable the elevator connector for the real four-floor/no-elevator building; its UI
preference disappears automatically. No source changes are necessary.

### Diagnose disconnected routes

Enable the NavMesh visualization and inspect each floor with its named agent type. Check
that door slabs actually meet the corridor/public hall after radius erosion; check floor
bounds, entrance positions, collection layers, agent type and enabled surfaces. Validate the
building via the menu above. A complete graph route also needs reachable approaches and
explicit connector pairs; no bridge is inferred from exploded visual proximity. Partial paths
are rejected. Try both same-floor and cross-floor endpoints before replacing more geometry.
Rebake after geometry/settings changes. Any code performing an in-place runtime data rebuild
must explicitly call RoutePlanner.Invalidate; such runtime baking is not part of M2.

### Route appearance and controls

On RouteDisplay edit shared route material, color, width, vertical offset, pattern length,
optional speed and the three marker prefabs. Keep markers' colliders removed. Dynamic lines
and markers are pooled within the building session beneath their floor presentation roots.
UI lives in BuildingUI/SafeArea/NavigationPanel; all buttons/status/legend are saved editable
Canvas objects. Temporary style and motion controls persist only appearance, never endpoints.

## M3 physical binding and directory checks

Follow ConfigurationGuide.md → M3 directory authoring quick reference. Keep the existing
RoomLocation IDs and entrance/collider arrays. Edit all names, professor assignments, codes,
aliases and category references on PrototypeDirectory.asset. Keep floor captions synchronized
with Floor Presentation. Use WayGuide → Navigation → Validate open building after editing.
It checks both directions of the directory mapping, floor IDs, valid category references,
selection bindings and sampled approaches, followed by existing navigation checks. A failed
campus confirmation restores the previous map. Fix the data before retrying. Do not rerun
historical prototype generation. Searchable false still requires a selectable physical room.

## M4 · Real-building preparation

Start with [BuildingManagerGuide.md](BuildingManagerGuide.md), especially Four-floor Eğitim Sarayı
rehearsal. Use the existing supported definition for the final building or a separate practice
copy with its own directory and IDs. Import individual FBXs in metres. Align Presentation
and FixedNavigationSpace independently, add explicit child bake colliders, assign one agent
per level, bake and validate each. Register physical selections and all entrance alternatives.
Connect actual stair stops, measure walking lengths and remove prototype-only elevator registration
from the working copy. Verify same-floor and ground-to-third routes through Bootstrap. M4 supplies
authoring tools only. No real building geometry, elevations, measured costs or university directory
data are included.

## M5 UI integration

When authoring supported buildings, retain the approved BuildingUI hierarchy and the Building View, Building Navigation, Directory Panel and Route Display references. Assign the settings button to ExplorationView.Settings. Use the existing saved floor entry and result prefabs, including the Badge image. Test new names in both languages on the narrowest target. Keep the search dataset bilingual. Ground through third floor captions use the existing English captions as lookup inputs. Custom captions pass through unchanged until a corresponding mapping and translation are added. See ConfigurationGuide.md for exact overrides and Testing.md for smoke checks.
