# Model integration guide — intended workflow

**M1 status:** editable campus/building scenes, building definitions, floor configuration,
camera/gesture components, transitions and minimal UI exist. POI schemas, import utilities,
connector tools and navigation baking remain pending. The initial workflow below records the
approved long-term contract; the concrete M1 authoring instructions follow it.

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
