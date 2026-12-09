# Model integration guide — intended workflow

**M0 status:** structure and minimal scenes exist. Building definitions, directory schemas,
physical POI components, import utilities, connector tools and navigation baking workflows
are pending M1–M6. This is a design contract, not instructions for tools already implemented.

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
