# Integrating Eğitim Sarayı into WayGuide

A hands-on guide for Near East University • Unity 6000.6.12f1 • Blender → Android • M5.1 tools

[Bench checklist](RealBuildingIntegrationChecklist.md) · [Manager reference](BuildingManagerGuide.md) · [Camera reference](ConfigurationGuide.md) · [Interface](UIDesignGuide.md)

**Start with one working floor.** Prove the scale, the campus handoff and a route between two doors before repeating the work. Next prove one flight of stairs. Only then import the full directory. The numbers and names marked example below are practice data. Evacuation diagrams can be schematic. Record uncertain distances, verify public access and walk the routes before publishing. Do not present these estimates as emergency guidance.

**Required** means the current application depends on it. **Start** means a suggested value to test. **Measure** means supply your own data. **Backup first** marks operations where Undo may be insufficient. All instructions describe work for you to perform. No integration or device verification has been performed for this guide.

## 1. Protect the current project

1. Close Play Mode. Save open scenes and assets. Back up Assets including .meta files, Packages, ProjectSettings and your Blender sources outside the project. Include untracked files. The reviewed M5.1 work is uncommitted. Do not reset the working tree. Keep an untouched copy of Campus.unity before editing its registrations.
2. In Project, inspect Assets/WayGuide/Scenes. Bootstrap owns persistent services, input and overlays. Campus loads additively. A supported definition supplies the path of a building scene loaded by that flow. **Start Play from Bootstrap alone**. Do not duplicate its EventSystem, localization or application services.
3. Inspect Building_Prototype.unity without saving changes. Under BuildingExploration inspect Building View and Building Navigation. Expand a floor, its Presentation and FixedNavigationSpace. Look at ReplaceableModel, FloorName, EditableNavigationGeometry and the separate Staircase1 and Staircase2 systems. This is the three-floor example with demo records and an elevator. Keep it as the source for the Manager shell.
4. **Preserve Building.unity separately.** Its serialized Building View and Building Navigation floor lists each contain a null reference. Rooms and connectors are empty. Its definition GUID did not resolve to a matching project .meta in this inspection. The current Map Content Area, Floor Rail, Bottom Sheet, Navigation Sheet and destination preview bindings are absent. A scene list entry alone cannot make this usable. Inspect any work there manually and transfer only wanted visual children later. Do not point the new definition at this scene or overwrite it.
5. The shared scene list currently enables Bootstrap, Campus, Building_Prototype and Building. The Android profile uses that shared list. Keep the two older files on disk. Use a new scene, definition and directory while working. At cutover keep only one live Eğitim Sarayı representation in Campus. The prototype definition already owns **egitim-sarayi**. Never reuse that ID for the new asset.
6. Verify the installed packages in Window → Package Manager if the tools fail to appear. Resolve Console compile errors first. Keep the installed URP, AI Navigation, TMP/uGUI, Input System and offline Localization setup. No new package, online backend, runtime bake or automatic model recognition is involved.

## 2. Establish the Blender coordinate contract

1. Set Scene Properties → Units to Metric, Unit Scale 1.0, Length Meters. Establish a campus reference independently from the indoor building reference. Choose an enduring indoor point such as the intersection of two structural grid lines beside a stair core. Keep the same plan orientation and XY datum on all four floors. Put that datum at Blender X=0, Y=0. Record a second distant point and an asymmetric landmark such as the left stairwell. These reveal rotation and mirroring that a single pivot cannot.
2. Keep a master model at measured elevations if useful. For **each export** make a working copy or export collection. Move the entire level together vertically by minus its finished floor elevation so the walking surface is at Blender Z=0. Keep all horizontal offsets. Ground, first, second and third exports thus share a horizontal origin and each has a local zero walking plane. Do not center each mesh on its own bounding box. Keep the campus exterior in its own common campus frame.
3. Unity uses metres with Y up and X/Z in plan. WayGuide requires corresponding **local** X,Y,Z under both roots. It does not impose geographical north. Check the converted direction of both plan axes with your landmarks before accepting the exporter convention. Record which Unity direction is north. Apply the same conversion to all exports.
4. Example only, a first-floor corridor point at Unity local (6,0,-2) belongs at (6,0,-2) under Presentation and at (6,0,-2) under FixedNavigationSpace. If the fixed root is at (0,3.6,0) with identity ancestors its world position is (6,3.6,-2). Do not add 3.6 to the FBX, its entrances or the approach coordinates. The visual overview can shift the model again without changing the route.
5. **Measure** at least one corridor length, a perpendicular width, the narrowest usable opening and each floor-to-floor rise. Calibrate reference images against these checks. Record confidence and discrepancies. Do not scale one axis just to force a misdrawn map to line up.

Suggested Blender collections and objects, not required names

    Campus
      Terrain / Paths / ES_Exterior / OtherExteriors
    ES_L00  (repeat L01, L02, L03)
      ES_L00_Slab
      ES_L00_Walls_West / ES_L00_Walls_East
      ES_L00_Doors / ES_L00_StairA / ES_L00_StairB
      ES_L00_PublicHall / ES_L00_Details

6. Keep floor slabs, walls, stairs and doors separately editable. Join only static pieces sharing material and visibility within one floor when useful. Preserve separate building shells for campus tinting and separate room surfaces if you want to fit selection boxes to renderers. No required mesh names. Never join all levels or the entire campus into one selectable renderer.
7. In Object Mode select export meshes. Use Ctrl+A → Rotation & Scale after checking modifiers and parent transforms. Aim for unit scale and no negative mirrored scale. Leave Location intact so objects retain plan offsets. Individual object origins can remain useful for editing. Use a common export origin, not Origin to Geometry followed by moving each object to zero.
8. Work on duplicates for destructive modifiers. Check Boolean cuts, Mirror seams and Solidify thickness. In Edit Mode select all, use Mesh → Clean Up → Merge by Distance conservatively on accidental duplicates, then Shift+N for outside normals. Inspect Face Orientation, paper-thin walls, internal faces, overlapping slabs and open doorways. Keep public doors visibly open. Simplify stairs to recognizable flights and landings. Split their visuals between levels without duplicating flights. Omit opaque ceilings and roofs from indoor exports so the overhead view remains readable.
9. Reuse a few named material slots. Limit bevel segments, repeated tiny props, transparent overdraw and large texture sets. Keep UVs for textured faces. Prefer separate simple Unity navigation boxes after import. A Blender proxy can help complex shapes but must be placed separately under the fixed root with actual eligible colliders. A visual material does not define walkability.

## 3. Export and import one test floor

**Start** with this Blender FBX recipe. Exporter labels vary by Blender version. The mandatory result is metre scale, correct facing, shared plan registration and a local zero floor. WayGuide does not read exporter switches.

1. Hide other collections, explicitly select only the intended export meshes in Object Mode. File → Export → FBX (.fbx). Enable Selected Objects. Object Types → Mesh only for this flattened export. If relying on an Empty parent, first test an export copy with parents cleared using Keep Transform. Exclude lights, cameras, reference images and armatures.
2. Transform → Scale 1.00, Apply Scalings → FBX Units Scale, Apply Unit on, Forward -Z Forward, Up Y Up, Use Space Transform on where offered, Apply Transform off. Save a preset after testing. Avoid adding another manual 90° rotation during import.
3. Geometry → Apply Modifiers on, Smoothing → Face. Preserve authored split/custom normals, verify hard corners in Unity. Tangent Space optional for normal maps with good UVs. Bake Animation off. Path Mode Auto with Embed Textures off. Copy needed texture files separately. Rebuild materials with URP shaders instead of expecting Blender procedural nodes to transfer.
4. Export to a staging folder outside Assets first. Use ES_L00.fbx through ES_L03.fbx and Campus.fbx. Select the complete campus set only for Campus.fbx. Reimport one FBX into an empty Blender scene and measure two landmarks, slab Z, a doorway and orientation. Repeat for each level with the identical preset.
5. In Unity Project inspect **Assets/WayGuide/Art/Models/Egitim Sarayi/Ground Floor/Floor 0.fbx** first. This was the only FBX located. Its .meta has scale 1, file units enabled, Read/Write off, no generated colliders and axis baking off. These flags do not prove physical dimensions. Try it before producing a duplicate. Preserve its .meta. For new assets use sibling First Floor, Second Floor, Third Floor folders and Assets/WayGuide/Art/Models/Campus. Use separate Materials and Textures subfolders. Keep working .blend files outside Assets to avoid automatic conversion. Check repository LFS handling before versioning large sources.
6. Select the FBX → Inspector → Model. Start Scale Factor 1, Convert Units on, Bake Axis Conversion off, Mesh Compression Off, Read/Write off, Generate Colliders off, Import Cameras/Lights off if present. Normals Import, Tangents Calculate Mikktspace for normal maps or None when unused. Keep mesh optimization enabled if available. Rig → Animation Type None and Animation → Import Animation off for static architecture. Apply. Keep Read/Write off unless a specific mesh-cooking error requires it. Prefer boxes. Test low compression only after measuring seams.
7. Materials → extract materials if available or remap slots to shared project materials. For a new material use Create → Material, Universal Render Pipeline/Lit or Simple Lit. Assign Base Map and color, use Normal map texture type for normal maps. Start at 1024 max texture size with mipmaps for 3D surfaces, lower for small props. Check Android compression on device. Pink means inspect shader compatibility. Pure white often means missing texture assignments.
8. Drag the model into a temporary unsaved empty scene at zero with unit scale. Create a 1 m cube via GameObject → 3D Object → Cube. Use a second cube sized to a measured doorway or corridor and compare at both ends in orthographic views. Check normals from above. Superimpose another level temporarily and check stair cores. A 100× error calls for correcting unit conversion and re-exporting consistently. Leave movable Presentation geometry free of Static flags, especially Batching Static. Do not auto-generate a Mesh Collider on every child. Close the scratch scene without saving.

**Checkpoint 1** — The first floor has the expected footprint, top face at Y=0 and correct handedness. If it only fits with a scaled registration root, stop and correct the import.

Importer reference for version-dependent controls is the [Unity Model tab](https://docs.unity3d.com/6000.0/Documentation/Manual/FBXImporter-Model.html).

## 4. Register the building without replacing the prototype

1. Outside Play Mode open **Tools → WayGuide → Building Manager**. Drag the window wide enough to see Building, Floors, Rooms & POIs, Connectors, Categories & Professors, Import / Export and Validation. **Refresh** rereads external changes. **Guide** opens the earlier manual. Save any untitled scene first.
2. **Building → Create definition**. Save Assets/WayGuide/Data/Buildings/EgitimSarayiReal.asset. Check the Building picker now points to that asset. Use **Locate definition**. The generated building-prefixed ID is the permanent buildingId. Copy it into your notes. Display Name = Eğitim Sarayı, English = Education Palace (existing translation, verify the official English name), Turkish = Eğitim Sarayı. Add approved spelling alternatives to Aliases, for example Egitim Sarayi. Leave Scene Path empty.
3. **Create associated directory** → save EgitimSarayiRealDirectory.asset beside it. Check Directory and **Locate directory**. Keep Entries empty until the shell exists. Do not select PrototypeDirectory.
4. **Backup first. Create empty scene from approved shell** → save **Assets/WayGuide/Scenes/EgitimSarayiReal.unity** and confirm. This copies the saved Building_Prototype, checks that copied floors and connectors are direct children, strips those copies, clears both floor lists and rooms/connectors, assigns Definition, saves the new scene and sets Supported and Scene Path. If interrupted inspect the partial file before trying another unused path. If the button is absent check Directory and blank Scene Path. **Scene asset** can set a path for a prepared scene but does not migrate or repair it.
5. Check BuildingExploration → Building View → Definition and the exact Scene Path including Assets/ and .unity. Check the camera, BuildingUI/SafeArea, Directory Panel, Map Content Area, Bottom Sheet, Navigation Sheet, Settings and Route Display references against the prototype. Never run the one-time prototype generators. Use **Open building additively** when reopening. Keep other building scenes closed while baking.
6. File → Build Profiles → Scene List. Add the new saved scene by dragging it from Project into the shared list and enable it. Keep Bootstrap enabled first and Campus enabled next. Avoid adding every open scene accidentally. Do not play a zero-floor shell.
7. **Open Campus additively**. In the Campus scene find Eğitim Sarayı with Selectable Building. For the pilot duplicate this hierarchy with Ctrl+D, rename the copy ES Real and clear **only the copy's** Definition. Retain its own Selection Colliders, Label Anchor, Label, Tinted Renderers and Outline. Verify none point back to the original. In CampusExploration → Campus View → Buildings remove only the old prototype array element and disable the original hierarchy. Do not leave a null slot. Keep Library intact. This switch changes the test campus, so preserve the original scene backup.
8. In Building Manager select the real Building again → Building → Campus binding. Drag ES Real's Selectable Building into the field, click **Register binding** once. It assigns Definition and appends the representation to Buildings. It rejects duplicates and an already differently assigned definition. Check **Frame campus representation**. Save both scenes and File → Save Project. The model can remain a temporary exterior until §11.

**Checkpoint 2** — Verify the new enabled path, shared definition object, single Campus View entry and unique ID. Validate building may still report missing floors or navigation. Resolve registration failures now. Defer entry testing until a floor exists. Replacing the demo registration also changes assumptions in prototype-specific automated tests.

## 5. Add the ground floor, then repeat by level

| New level | New floor name, exact spelling | Turkish output to check | Fixed root local Y |
|---|---|---|---|
| 0 | Ground floor | Zemin kat | 0 |
| 1 | First floor | 1. kat | measured rise 0→1 |
| 2 | Second floor | 2. kat | sum of first two rises |
| 3 | Third floor | 3. kat | sum of all three rises |

1. Select the real Building. **Floors → New floor name → New level → Add floor**. Start with only level 0. Select its numbered row or drag the Floor Navigation component into **Current floor**. Record its generated stable ID beside its level. Do not use the level as floorId. Display Name is a single string. AppSettings.Floor maps precisely the four English captions above to localization keys. There are no separate translated floor fields. Use **Sync floor captions and labels** after changes, confirm, save scene and directory.
2. Check the following structure. Brackets describe components. The Manager uses your floor name and generates the Label and Selection children. The model and room examples appear only after you add them.

       BuildingExploration [Building View, Building Navigation, Route Display]
         Ground floor [Floor Presentation, Floor Navigation]
           Presentation
             Label [TextMeshPro, Billboard Label]
               Selection [Box Collider]
             ES_L00 [linked model, Model Root]
             FloorHit [your overview collider]
             Pending … [Room Location]
               Label
               Selection
               Entrance
           FixedNavigationSpace [NavMesh Surface]
             EditableNavigationGeometry
               Corridor_A [Box Collider]
             Stairs Approach
         Stairs [Navigation Connector]
       BuildingUI
         SafeArea
       Main Camera

3. Both registration arrays should now contain one matching component. Keep the floor parent at identity. Keep Presentation local position zero, rotation identity and scale one. On **FixedNavigationSpace** set Transform → Position Y from the table, X and Z zero. Keep rotation identical and scale one. Newly generated fixed roots start at zero even for upstairs floors. Never parent one registration root under the other. Avoid scaling their ancestors. Use the model child for import corrections. Do not save runtime overview offsets.
4. **New visual asset** → drag the imported FBX root from Project → **Assign FBX / prefab** → confirm → **Frame model**. Verify Model Root, Presentation Root, Navigation Root and Label Anchor. The old model stays present on reassignment. Transfer references and disable obsolete renderers and colliders. Keep Room Location, labels and entrances outside replaceable model children.
5. Create an empty FloorHit under Presentation, reset its Transform and add Box Collider. Set that object's Layer to **WayGuideSelection**. Fit a thin box over the footprint with its top near the walking plane. Add more boxes for separated wings. Append these colliders to Floor Presentation → Selection Colliders **alongside** the generated Label/Selection collider. Avoid spanning empty courtyards or covering room hits with a tall enclosing box. In individual mode the nearest hit matters. Place room selection tops slightly above the floor hit. Use different collider instances for different owners.
6. Move Label just beyond the plan's near edge in local space. Keep the Selection child aligned. Manager labels start with TMP size 5 and a 5 × 1 rect. Check the actual font, Turkish glyphs, wrapping and collider size against the prototype's FloorName. Match the prototype's font asset if needed. Keep Billboard Label linked to the content camera. A label collider alone cannot make model taps work.
7. Enable **Calculate Model Bounds** for ordinary meshes. Remove remote helper renderers. Otherwise disable it and type a positive **Framing Bounds** center and size in presentation-local metres covering the model. Check the serialized bounds even when automatic sizing is on. Keep floor labels close enough for their clearance. Save.
8. Close additive scenes, open Bootstrap and press Play. Choose a language and enter via the campus model. Test model and label separately, return to all floors between taps. Exit Play before editing. If the unfinished surface causes errors, perform §6 before repeating this check. Do not add dummy routing data.

**Checkpoint 3** — The overview shows the floor and caption. Individual mode hides the overview label and highlights only 0. After adding levels, the selector orders by Level with the highest first. Buttons are generated from FloorSelectorEntry and highlight by stable ID. A wrong caption calls for synchronization. A wrong model calls for checking roots, array references and hit ownership. A blank selector warrants comparing the copied M5.1 controls and prefab with the prototype.

## 6. Build a walkable network and bake it

1. **Floors → Inspect fixed root and surface**. Under FixedNavigationSpace/EditableNavigationGeometry create empty children. Reset transforms, add Box Collider, turn Is Trigger off and set each collider object's layer to **Ignore Raycast**. A Mesh Renderer is unnecessary. Use the Scene view in top and side orthographic views. Hide overlapping visuals with the Hierarchy eye while editing. Restore visibility afterwards.
2. **Example** for a straight corridor running along local X, 12 m long and 3 m wide, centered at X=6, Z=2. Put the empty at local zero. Box Collider Center (6,-0.05,2), Size (12,0.10,3). Top Y is zero. Alternatively move the object and leave Center zero. Do not offset both. Join branches with overlapping coplanar tops. Add slabs for public halls, open door throats and safe stair landing approaches.
3. Leave ordinary classrooms, staff offices, walls, locked spaces, lift shafts and stair flights empty. Split slabs around pillars and partitions. A continuous slab under a visual wall permits a shortcut. Keep sufficient separation across thin walls and inspect the bake. A NavMesh Modifier overriding an eligible blocker to Not Walkable is optional. Check affected agents. A modifier on an excluded visual alone cannot carve this bake. Avoid automatic links or ramps joining levels.
4. For a public through-hall add continuous geometry through both openings **and** mark its room Publicly Traversable. For an ordinary room keep only corridor-side approaches. Its visual selection box is independent. A full exported floor slab is almost always unsuitable. An accurately cut walkable-only mesh with a Mesh Collider under the fixed hierarchy can substitute for boxes if its layer and geometry match. The regular imported Presentation renderer is excluded.
5. **Backup first**. Open **Window → AI → Navigation → Agents**, or **Open global agent settings** from Floors then choose Agents. Use + to add one type per actual level, for example ES Real L00 through ES Real L03. Keep Humanoid and WayGuide prototype-floor-0 through -2 unmodified. Agent names are for humans. Filters use distinct numeric IDs. Generated negative IDs can be valid. The new surface starts at invalid -1.
6. Start with prototype Radius 0.25 m, Height 1.8 m, Step Height 0.20 m and Max Slope 40°. Measure clearance for the intended use. A 0.9 m gap with radius 0.25 leaves about 0.4 m of centerline width before voxel rounding. A width at or below twice the radius is unlikely to survive. Choose height for real headroom, step below unintended ledges and slope for real ramps. Simplified boxes cannot model missing overhead obstacles. Do not shrink radius solely to pass an inaccessible doorway. Document uncertainty and recheck the narrowest passage.
7. Select that floor in **Floors → Floor agent** and confirm the corresponding type. Check NavMesh Surface on FixedNavigationSpace. Collect Objects = Current Object Hierarchy (Children), Use Geometry = Physics Colliders, Include Layers or Layer Mask = **only Ignore Raycast**, Default Area = Walkable. The runtime filter accepts area 0 only. Override Voxel Size on and Voxel Size 0.05 m is the prototype starting point. Smaller voxels increase bake cost. Avoid sharing an agent with any active surface even at a different elevation.
8. Floor Navigation → Surface must reference that exact root component. Set **Local Query Bounds** to enclose all approaches and corridors in fixed-local coordinates including height margin. Default size 30 × 3 × 25 may be too small. For X from -10 to 50 and Z from -20 to 20, start Center (20,0,0), Size (62,4,42). **Snapping Tolerance** starts at 0.45 m. It handles small errors within bounds. It cannot safely cross walls or isolate floors.
9. **Backup first**. Save. Click **Bake selected floor** and confirm. Inspect the new NavMesh Data reference. The Manager creates a unique FloorBake asset under Assets/WayGuide/Data/Navigation and retains previous assets. Save the scene again. **Bake all building floors** is for fully configured levels. Recheck each reference after a failure. The separate legacy WayGuide → Navigation → Rebake configured floors in open scene has different asset reuse behavior. Avoid that command for this workflow.
10. Select the fixed surface, enable the Scene view AI Navigation overlay via Overlays and show its NavMesh. Inspect the blue area from above, hide the visual model if needed. Check junctions, doorway clearance, stair endpoints and holes at walls. **Validate floor** checks configuration and tries the top center of enabled source colliders with the runtime filter. For irregular geometry check an actual broad walkable box center inside bounds. A positive sample is not proof of connectivity.

**Checkpoint 4** — Surface data persists after reopening, the intended corridor is blue and the floor check passes before adding doors. If nothing bakes, inspect active non-trigger child colliders, exact mask, unique agent and bounds. If accidental shortcuts appear split the slab and rebake. Geometry, agent and resolution changes require rebaking. Renaming a room or moving an entrance on a valid mesh does not.

## 7. Make two rooms work before scaling up

1. **Rooms & POIs** → Current floor → ground. Clear Name, code or professor and set Search status to All. Pick Category from Assets/WayGuide/Data/Categories. Set New POI name. Begin with a real, verified destination or a clearly marked disposable training row. The filter and creation category share the Category field.
2. Click **Create POI · click in Scene** then click the room center on a visual collider. Alt orbits and Esc cancels. The tool tests enabled colliders under the selected Presentation, even when other levels overlap. It cannot hit a bare renderer or a fixed navigation box. Use a temporary flat visual collider or type **Floor-local position** and click **Create POI at local position**. Check Y, especially after hitting a roof or wall.
3. Select the new row. The Manager creates a directory entry, a pending Room Location under Presentation and a reference in Building Navigation → Rooms. Its generated stable ID joins those records. The scene object's Pending name alone is not activation status. Fill **Display Name, English, Turkish, Code, Category, Aliases, Description, Searchable**. Use Display Name as fallback. Maintain distinct IDs even if captions repeat. Do not copy component IDs from the prototype.
4. **Frame physical binding**. Place its Label child above its room and below competing sightlines. Set Label Anchor to that transform with TMP. Runtime refreshes its text from metadata. Adjust font asset, size and rect for both languages. Optional Highlight can reference a saved thin overlay aligned with the visible room. Remove its collider, keep it under Presentation and separate from the room root. Never assign the entire room as Highlight.
5. Click **Create box** and edit Center and Size. A room 6 × 4 m centered at the binding might start with Size (5.8,0.12,3.8) and Center (0,0.06,0). Adjust to the measured shape. Use two non-overlapping rectangles for an L, leaving the cutout free. Keep each Selection child active on WayGuideSelection and in the binding's Selection Colliders array. No shared ownership. Do not place these below the surface.
6. Alternatively drag an existing Collider into **Existing collider → Assign collider**. **Room renderer → Fit box to renderer bounds** fits one renderer, not a room hidden in a combined mesh. **Selection mesh → Create mesh collider** needs a correctly aligned local mesh. Inspect actual bounds. Detach collider removes a reference, so also disable unused hits after checking ownership.
7. For **Categories & Professors**, select the room first in Rooms & POIs. Click **New professor for [room name]**, enter Display Name, Title and Aliases. Repeat for another person. Select an existing name · ID and **Assign to [room]** for shared appointments. Edit the first assignment then **Synchronize assigned rooms** after reviewing the scope. Identity follows Person Id, not spelling. Removing the last assignment loses that inline record. To add a category use **Create category**, choose a new asset path and set Display Name, English, Turkish, Aliases, Color and Icon. Preserve Stable Id. **Reassign listed rooms** changes this directory. Check other directories before retiring shared assets.

Training examples only, not a university directory

| Purpose | Example code and English / Turkish | Category ID | Physical treatment |
|---|---|---|---|
| Classroom | TEST-C · Sample classroom / Örnek derslik | classroom | One box and a corridor door, traversal off |
| Office | TEST-O · Sample office / Örnek ofis | office | Two fictional staff assignments, traversal off |
| Lab | TEST-L · Sample lab / Örnek laboratuvar | laboratory | Boxes excluding equipment alcoves, public approach only |
| Restroom | TEST-W · Sample restroom / Örnek tuvalet | restroom | Entrance outside, interior excluded |
| Hall | TEST-H · Sample hall / Örnek salon | public-facility | Publicly Traversable on only if open, separate baked hall and approaches |

### Doors, activation and the first route

1. Select the room and verify Current floor. Click **Place entrance in Scene** on the public side of a real door. Or set **Floor-local position** and click **Add entrance at floor-local position**. Place the point on the center of the accessible approach, typically a little farther from a wall than the agent radius. Keep it inside blue walkable space. Never put a target deep inside a closed office.
2. **Frame entrance 1**. The resulting Entrance is a child of the room. Its Transform Position is relative to that parent. Example with identity rotations, binding at (8,0,6) and floor-local doorway (8,0,3.5) gives child (0,0,-2.5). Do not type the floor coordinates twice. Moving the binding moves its children. Review every entrance afterwards.
3. Enable Scene overlays at POI scope and inspect the entrance markers. Green means a valid filtered sample. Red calls for checking floor, query bounds, tolerance, agent, surface, height and position. Snapping resolves a nearby navigation point during the query. It does not relocate the authored transform. Move the point onto the correct side, rebake only if geometry changed. Use **Remove entrance reference** carefully because it keeps the child object.
4. Repeat for each valid door. Example with doors A and B on one room, a nearby A may require a 30 m detour while B has a 12 m corridor path. Given otherwise identical costs B wins. A known-room origin also supplies every valid entrance. The planner considers complete candidate routes including connectors, not just straight-line distances. A manually placed location supplies one sampled origin.
5. **Validate POI**. Fix errors, reselect the row if Validation opened, click **Activate after validation** and confirm the physical check. Leave Searchable checked for directory discovery. An activated non-searchable room remains map-selectable. Save the scene and directory. Restart from Bootstrap to refresh the cached search index.
6. **Checkpoint 5** — Enter ground floor and tap the room. Confirm its label, inspection sheet, code and category. Tap outside it. A wrong result suggests a neighboring or tall floor collider. Missing search despite a correct tap suggests Searchable, pending status or stale index.
7. Repeat for a second room down the corridor. **Checkpoint 6** — Use search to choose the destination, confirm the preview, edit the starting point in the sheet, search for the other room and confirm, then press Navigate. Repeat with a manually tapped and adjusted start and confirm it. Check the line stops at a public door and avoids closed interiors. Reverse the trip. To test each entrance, start close to each side. If only one works, check the missing approach's connected island, wall separation and query bounds. A green marker does not establish a complete path.

## 8. Connect two levels, then extend to four

1. Repeat §§5–7 for First floor. Use a distinct agent, fixed elevation, model, bake and a verified upstairs test destination. A disconnected-floor error is expected between creating that level and linking it. Resolve it before relying on cross-floor routes.
2. **Connectors → New staircase**. Rename the object Stair A, retain its generated connector ID, Kind = Stairs and Available checked. Keep it on the building side outside Presentation. **One connector supports multiple stops.** Create one per independent stair system.
3. Set Current floor to Ground floor. Enter **Floor-local approach** and click **Add current floor stop** or click **Place stop in Scene** on a landing's visual collider. Verify **Frame stop 0**. Its Approach is under that floor's FixedNavigationSpace, so floor-local Y is near zero even upstairs. The Floor field refers to Floor Navigation. Put the point on the public walkable landing, not on a decorative step. Repeat on First floor for stop 1.
4. Click **Add stair link · enter measured length**. Expand the link, set **From Stop** 0, **To Stop** 1 and **Walking Length** in metres. Indices refer to the displayed stop list, not levels. Enter a positive measured value. The link already works both ways. Sum sloped flight distances and horizontal landings between approaches. Example only, two flights with 3 m horizontal run and 1.6 m rise each give 2 × √(3² + 1.6²) = 6.8 m. Add a 2 m landing for 8.8 m. Avoid counting a corridor segment twice.
5. **Validate network**. Inspect stop references, the active agent on each floor and the walking surface beneath each point. **Checkpoint 7** — The two floors are logically connected with two valid stops and one link. Reversed duplicate edges, zero cost or missing approaches require correction.
6. **Checkpoint 8** — From Bootstrap route between your two levels in both directions. Inspect both floor segments and connector markers in individual and overview modes. A failed route with a sound graph usually indicates a detached landing on one floor. Try a nearby manual start to isolate that side.
7. Repeat for levels 2 and 3. For an example stair serving all levels in ascending insertion order use the following. Record actual measured distances separately.

       Stop 0 Ground ── link 0↔1 ── Stop 1 First
       Stop 1 First  ── link 1↔2 ── Stop 2 Second
       Stop 2 Second ── link 2↔3 ── Stop 3 Third

8. Do not add a direct 0↔3 shortcut. If Stair B exists create a separate connector with its actual stops. Compare routes from rooms near opposite ends. Estimate the totals from corridor travel plus all stair links. Temporarily clear Available on one system and rerun the same trip, then reverse the test and restore the intended availability. Disconnecting the only stair should produce no usable cross-floor route. Removing a stop also removes its links and renumbers later indices. Check before confirming. **Unregister connector** keeps its scene objects.
9. **No elevator**. Never create an elevator in the new shell. Check Building Navigation → Connectors contains only real stair systems. If a copy contains a demo elevator, unregister it and disable obsolete visuals and hits. Leave shared UI assets intact. The preference control depends on the planner having an elevator and different endpoint floors. Check a cross-floor trip specifically.
10. **Checkpoint 9** — Test 0↔1, 1↔2, 2↔3, 0↔2, 1↔3 and 0↔3. Include each stair system and test closed routes. Verify all levels, directions, captions, one selected button, unobstructed overview endpoints and no elevator offer. Save a working backup before bulk metadata entry.

## 9. Populate the directory using Google Sheets

**Recommended** — Finish the two pilot rooms physically, then export them. For the remaining rooms import metadata in floor-sized batches and finish the generated physical placeholders. This avoids manually typing staff and bilingual text twice. If all rooms already exist physically, export and update those IDs instead. Google Sheets is optional external authoring only. Use approved public data, restrict sharing and never let the app depend on the spreadsheet.

1. Save a backup. **Import / Export → Export CSV** for the selected real building. Keep the original unchanged. In Sheets use File → Import → Upload. Choose comma and disable automatic number/date/formula conversion where offered. Format identifiers and codes as Plain text before typing. Preserve leading zeros. Do not sort one column independently.
2. Keep the first row exactly as below with no title, extra columns or trailing comma. All columns must exist. Replace BUILDING_ID and FLOOR_ID with actual copied stable IDs before importing. These are deliberately fictional training examples.

~~~csv
buildingId,poiId,floorId,code,displayName,english,turkish,categoryId,aliases,professors,description,searchable,publiclyTraversable
BUILDING_ID,NEW,FLOOR_ID,TEST-C,Örnek derslik,Sample classroom,Örnek derslik,classroom,example|derslik,,"Training, only",true,false
BUILDING_ID,NEW,FLOOR_ID,TEST-O,Örnek ofis,Sample office,Örnek ofis,office,staff|ofis,test-a~Örnek A~Dr.~Ornek A|A;test-b~Örnek B~Prof.~,Training,true,false
BUILDING_ID,NEW,FLOOR_ID,TEST-H,Örnek salon,Sample hall,Örnek salon,public-facility,,,,true,true
~~~

| Column | Value |
|---|---|
| buildingId | Required exact Building Definition ID, same on every row |
| poiId | Required existing ID for update, unused explicit unique ID for creation or uppercase NEW |
| floorId | Required registered Floor Presentation ID, never the translated caption |
| code | Optional visible code, keep as text |
| displayName | Required nonblank fallback |
| english, turkish | Optional in parser, fill both for delivery |
| categoryId | Required unique existing category Stable Id, see §7 |
| aliases | Optional, separate alternatives with a vertical bar |
| professors | Optional, one or more records described below |
| description | Optional text, CSV quote commas, line breaks and double quotes correctly |
| searchable | Required true or false, separate from activation |
| publiclyTraversable | Required true or false, review physical bake separately |

3. Each professor has four parts **id~name~title~aliases**. Use **test-c~Örnek C~~** for no title or aliases. Separate records with a semicolon and aliases with a vertical bar. Reuse an ID only for the same person. Do not assign one ID twice to a room. In nested values escape literal %, |, ~ and ; as %25, %7C, %7E and %3B respectively. CSV quoting alone does not escape these nested separators. Use two double quotes for a literal double quote inside a quoted CSV cell.
4. File → Download → Comma Separated Values (.csv) for the current sheet. Keep UTF-8. Reopen in a text editor, check comma delimiters, Ö, İ, ı, ğ, Ş, ç, ü and 13 columns. The parser accepts a BOM. Never use the prototype identifiers in DirectoryExample.csv for the real scene.
5. **Preview CSV** → select the file. Compare creates, updates, unchanged and pending counts. Fix all errors and inspect replacement warnings. Blank optional fields clear values during updates. Omitted rows do not delete rooms. A typo in an ID can create a new room. Repeated identical NEW rows are rejected. Move existing rooms to another floor through **Move binding to current floor** before importing changed floor IDs. Recheck external geometry and entrances.
6. **Apply preview** and confirm only after checking the plan. Re-preview after any source edits or refresh. Immediately **Export CSV** again and make the generated IDs your master sheet. Reimporting NEW later requests more creations. Keep backups before staff replacement.
7. For each new pending row use Rooms & POIs → Search status → Hidden or pending, select the row, type Floor-local position → **Move binding to floor-local position**. Imported bindings start at local zero. Do not create another POI. Add selection geometry, label, public approaches and optional highlight, validate and activate as in §7. Save both halves. Clear filters and **Refresh validation flags**.
8. **Checkpoint 10** — Restart from Bootstrap. Search campus and indoor directories by code, both names, an alias, category and a professor shared by two rooms. Confirm the right building, floor and room. Cancel a preview and ensure the previous route survives. Check a pending row stays hidden. If an entire index fails, inspect duplicate building identities and directory metadata before changing search settings.

## 10. Tune cameras and the M5.1 interface

Use Inspector on the objects below. Start with the copied settings. The numbers are tuning references, not dimensions of the real building.

| Location | Controls and decision |
|---|---|
| Campus → Main Camera → Map Camera | Content Bounds is the initial world-space center and size. Enclose campus geometry without distant construction helpers. Movement Bounds is a Rect with X/Y representing world minimum X/Z and Width/Height representing travel spans. Center the bounds on the usable campus, then reset and pan to every edge. |
| Real scene → Main Camera → Map Camera | Individual Floor Fill 0.95 targets usable width beside the rail. Floor Presentation supplies calculated or manual bounds. Increase Maximum Distance first if large floors clip. Adjust Movement Bounds for the real footprint. No physical rescaling for framing. |
| Both Main Cameras | Viewing Angle 60° above horizontal, Default Yaw for initial heading. Minimum Distance / Maximum Distance currently 8/100 campus and 6/120 building. Check near-wall readability and far clipping. Avoid editing runtime projection to compensate for bad bounds. |
| Map Camera input | Mouse Pan Sensitivity and Touch Pan Sensitivity 0.85 on building, Mouse Wheel Zoom Sensitivity 0.18, Touch Pinch Sensitivity 1, Mouse Rotation Sensitivity 180° per screen width and Touch Rotation Sensitivity 1. Test at Settings → Controls 1×. Right drag and two-finger twist apply in individual mode. |
| BuildingExploration → Building View or Manager → Floors | Floor Gap 0.09 is a minimum projected height fraction, range 0.02–0.25. Bounds and depth can yield larger gaps. Scroll Sensitivity 1, Scroll Inertia 7. These affect overview interaction independently of pan. |
| Presentation → Label and Room Location → Label child | TextMeshPro font asset, Font Size, Rect Transform and anchor position. Preserve Billboard Label. Move floor hit boxes with their labels. Adjust room label children rather than the binding if entrances should stay still. |
| BuildingExploration → Route Display | Width 0.28 m, Height Offset 0.16 m. Adjust only enough to avoid clipping or floating. Check Route Material, Route Color, Pattern Length, Animation Speed and all three marker prefabs. Keep markers free of colliders. |
| BuildingUI → SafeArea | Bottom Sheet → Collapsed 152, Placement Actions 112, Maximum Fraction 0.42, Snap Fraction 0.5. Navigation Sheet → Room Height 250, Placement Height 222, Endpoints Height 272. Map Content Area → Clearance 16. Keep the Safe, Header, Rail, Browse and Sheet references. |
| IndividualFloorControls → Floor Rail | Gap 16. Keep the existing scrolling rail and selector prefab. Do not hand-author four static buttons. |

Test at 720×1280, 1080×1920, 1080×2340, 1080×2400 and 1200×1600 in Game view, then with real cutouts. Select the corresponding resolution or add a fixed resolution from the Game view size dropdown. Switch languages. Open a cross-floor route and expand the sheet. Scroll fully down to the ground model and caption, then up to the highest floor. Repeat collapsed and while browsing. Check floor entry by label, model, selector and search. If clipped, inspect bounds, label position, referenced safe area and sheet dimensions before tuning Floor Gap. Never move fixed roots to compensate for the overview. The projected scroll limits are computed at runtime.

## 11. Replace campus artwork and verify the handoff

1. Back up Campus. Keep CampusExploration, CampusUI, Main Camera, listener and interaction components. Import Campus.fbx per §3. Place common terrain and paths under a new visual root at agreed campus scale. Align with the survey landmarks. Indoor scene coordinates need no campus-world offset.
2. Keep each exterior independently addressable. Position the ES Real Selectable Building root near the footprint center because its transform is the camera approach focus. Align the exterior child by preserving its campus-world position. For a combined campus FBX you can leave the mesh in place and use a separate selection root, but tinting one combined renderer colors unrelated buildings. Split renderers in Blender if necessary.
3. Fit WayGuideSelection Box Colliders over the footprint, with several for irregular wings. Register every intended hit in Selection Colliders including the label hit where applicable. Set Label Anchor and Label to the copied BuildingLabel transform and TMP component. Assign Tinted Renderers to this exterior only. Resize and reposition SelectionOutline/OutlineEdge children around the perimeter and assign Outline. Start with the outline inactive. No automatic perimeter generation exists.
4. Disable obsolete CampusGround and replaced block visuals only once replacements are aligned. Inspect descendants first. Remove or disable obsolete hit colliders even when renderers are hidden. Keep just one enabled and registered representation per definition. Update the old Library representation if retaining it. For each additional unsupported building create a separate definition, enter names and aliases, leave Supported off, Scene Path blank and no directory. Duplicate a prepared representation, clear the copy's Definition, fit and register it using §4. Do not give multiple buildings the Library ID.
5. Refit campus Content Bounds and Movement Bounds. Save Campus and assets. **Checkpoint 11** — Start Bootstrap, pan and zoom. Tap the model and label. Verify outline or tint feedback, arrival in the real overview, correct room search and return through Back. Tap an unsupported building and expect the unavailable message. A wrong building indicates duplicate hits or wrong definition ownership. A failed room transition calls for checking enabled path, Definition, room ID and activated binding.

## 12. Validate before packaging

1. Open real scene and Campus additively in Edit Mode. Select Building → Refresh. **Validation → Validate POI**, **Validate floor**, **Validate building**, then **Validate all definitions and open scenes**. Select Current floor and the room row first to expose scoped buttons. **Connectors → Validate network** runs building checks. A separate legacy command is **WayGuide → Navigation → Validate open building**. Use the Manager as the primary tool.
2. Choose Severity → Error, Warning, Info or All. Use Filter issues, then **Locate [object name]**. Enable Scene overlays, choose Scope Building, Floor or POI and inspect IDs, labels, Collider bounds, entrances, roots and approaches. Overlays are Editor aids. They do not appear in the APK.
3. Resolve missing references, duplicate IDs, wrong building paths, absent models, floor-list mismatches, bad agents, failed sampling, disconnected stairs and physical ownership errors before signing off. Closed scenes can receive only asset checks. Inspect archived definitions separately. An intentionally unregistered prototype may generate a campus finding. Identify that exact definition before accepting it as an archive issue. Never ignore a real building registration failure.
4. Pending placement and inconsistent staff are acceptable only while authoring. Sync stale captions. Check every assigned person ID and spelling. Use **Replacement ID → Repair stable ID** only for an unambiguous record after a backup. Read the proposed changes, then re-export. If duplicate ownership is ambiguous, compare the directory and scene objects manually first. Do not automatically regenerate every ID.
5. Reopen saved scenes and repeat checks. Review Console. Test a route across every public connection. Passing validation cannot verify physical measurements, every path, correct professor attribution or whether a model matches the university.

## 13. Build and test on Honor X8a

1. Confirm Unity Hub → Installs → 6000.6.12f1 has Android Build Support, Android SDK & NDK Tools and OpenJDK. Prefer the installed matching tools in Edit → Preferences → External Tools. Close unused scenes. Save the project.
2. **File → Build Profiles**. Select the existing Android™ profile in Assets/Settings/Build Profiles and switch profile if necessary. Let compilation finish. It currently inherits the shared scene list and Development is off. Preserve the owner's compression setting. Record original settings before changing test options.
3. For the dedicated real-building test ensure enabled order Bootstrap, Campus, EgitimSarayiReal. Include any other intentionally supported destination scenes. Once the demo is no longer referenced, uncheck Building_Prototype and the incomplete Building in the test list to avoid shipping unused content. Do not delete files. Shared list edits affect other builds. Restore your recorded list when returning to the baseline. The original automated configuration test expects the original three specific scenes, so a real scene substitution changes that assumption.
4. **Edit → Project Settings → Player → Android → Other Settings**. Verify Scripting Backend IL2CPP, Target Architectures ARM64, package com.wayguide.app, Minimum API Level 26 and automatic target API as configured. Check portrait under Resolution and Presentation. Keep existing input, rendering and offline localization settings. Verify device ABI if installation fails. Do not switch scripting backend simply to bypass build errors.
5. In Build Profiles disable Build App Bundle for an APK, leave Export Project off, enable Development Build. For a profiling pass also enable Autoconnect Profiler. Leave Deep Profiling and Script Debugging off for a representative first measurement. Click Build and choose **Builds/Android/WayGuide-ES-pilot.apk** at the project root, creating folders if necessary. Keep generated builds outside Assets. Inspect Console and the build summary. Do not mistake an earlier M5.1 APK for this build.
6. **USB option** — Enable developer options on the phone by tapping Build number repeatedly in About phone until confirmed. Locate USB debugging in Developer options, connect a data cable, unlock and authorize only your own PC. Menu wording may vary with MagicOS. Select the phone under Run Device and use Build And Run, or open PowerShell in the project root and use Unity's SDK platform-tools.

~~~powershell
$adb = 'C:\Program Files\Unity\Hub\Editor\6000.6.12f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
& $adb devices
& $adb install -r '.\Builds\Android\WayGuide-ES-pilot.apk'
& $adb shell dumpsys meminfo com.wayguide.app
~~~

7. Expect one authorized device and Success. If the SDK path differs, read it from External Tools. An existing app with the same package name may be updated. **Backup first** if a signature mismatch requires uninstalling an older build, since uninstalling clears its local settings. Do not replace signing keys. Disable debugging after testing.
8. **Transfer option** — Copy the APK to Downloads via USB file transfer. Open it in the device file manager, permit installation from that source only if needed and permitted, install, then revoke the temporary permission. No Play Store deployment is needed.
9. **Checkpoint 12** — Launch disconnected with airplane mode and Wi-Fi off, ideally on first run. Verify language selection, both language tables after restart, labels with Turkish glyphs, campus entry, floor taps, drag, pinch, twist, marker dragging, sheet expansion, back through keyboard/search/settings/overview/campus, vibration with haptics enabled and disabled, safe-area cutouts and search scrolling above the keyboard. Check a known origin and manual origin, remote stairs and route persistence. Compare paths with a real walk. Record mismatches rather than treating the bake as survey evidence.
10. Run a second connected profiling pass. **Window → Analysis → Profiler** → select the Android player in the target dropdown. Record a cold launch, campus-to-building time, search, a long route and several entry/return cycles. Inspect CPU Usage, Rendering and Memory. Compare baseline and repeated cycles after settling. Look for increasing retained memory, GC spikes, long main-thread frames or high draw counts. Use the adb memory command above for an additional process snapshot. Time launch to usable campus and entry to interactive floors separately. Capture a run without profiling for comparison.
11. Bootstrap → Application → Application Bootstrap targets 60 fps, with a session fallback to 30 after three qualifying slow windows below 45 fps (2 seconds each, 5-second grace). Compare about 16.7 ms and 33.3 ms per frame. Record whether fallback occurred, device temperature, build settings and actual timings. Relaunch before retesting. No phone measurements have been made for this tutorial.

Reference links for host-tool differences include [Blender Apply](https://docs.blender.org/manual/en/latest/scene_layout/object/editing/apply.html), [Android Debug Bridge](https://developer.android.com/tools/adb) and [Unity player profiling](https://docs.unity3d.com/6000.0/Documentation/Manual/profiling-target-device.html).

## 14. Troubleshooting at the workbench

| Symptom | First check and correction |
|---|---|
| Tiny or huge FBX | Compare a measured span to the Unity cube. Correct Blender units and FBX conversion once, then re-export all affected floors. |
| Sideways or mirrored | Check the asymmetric landmark, -Z Forward and Y Up. Remove duplicate axis correction and negative parent scale. |
| Stair cores drift between levels | Overlay scratch imports. Restore shared XY datum and bearing. Remove per-floor recentering. |
| Floor or route floats by one storey | Remove elevation baked into visual vertices or approach coordinates. Keep actual rise on FixedNavigationSpace alone. |
| Missing materials or invisible walls | Check active parents, renderer, camera clipping and normals. Remap URP materials and verify texture slots. |
| Prototype still visible or intercepts taps | Inspect old model children after Assign FBX / prefab. Disable obsolete geometry and colliders, check Campus View → Buildings and actual Scene Path. |
| Only the floor label selects | Add enabled model hits on WayGuideSelection and append them to Floor Presentation → Selection Colliders. |
| Click in Scene misses | Choose the correct Current floor. Add an enabled visual collider beneath Presentation, restart placement or enter coordinates. |
| Wrong or missing room selection | Check active Room Location, unique ID, pending flag, collider ownership and the nearest foreground hit. Lower an oversized floor box. |
| Incorrect room label | Check Label Anchor TMP, both translated names, font glyphs and local position. Restart Play after edits. |
| No matching selector highlight | Verify stable IDs, Level and both registered lists. Compare current Building View, FloorSelectorEntry and theme references against the approved shell. Do not add a click handler or static buttons. |
| Bake disabled or empty | Assign an agent, an enabled surface on the fixed root and non-trigger child boxes exclusively on Ignore Raycast. Check voxel clearance. |
| Blue crosses a wall or fills rooms | Cut back the source slab. A visual wall or unchecked Publicly Traversable flag does not exclude it. Rebake. |
| Door is red or outside the mesh | Check floor-local versus child coordinates, local bounds, approach height, layer mask and unique agent. Move to a real connected public sample. |
| Corridor looks connected but navigation fails | Inspect narrow gaps after radius erosion, joins, step heights, Walkable area and floor filter. Test each side with a manual start. |
| Upstairs route missing | Verify Available, approach parent and landing samples, stop order and positive links. Test each adjacent pair before the whole trip. |
| No route although endpoints are green | Check isolated islands and complete endpoint-to-landing paths. Partial paths are rejected. Close other active scenes sharing agent types. |
| Search empty | Clear filters, type a nonempty query, confirm Searchable, activation, directory identity and current campus registration. Restart from Bootstrap. |
| Pending will not activate | Validate POI, fix missing metadata, labels, enabled hit ownership and every entrance. Check that the ID resolves to exactly this binding. |
| Scene fails to load | Compare enabled path and case with Scene Path, same Definition, saved arrays and Bootstrap-only startup. Never enter an empty shell. |
| Ground floor obscured | Check Map Content Area links, safe anchors, actual sheet height, framing bounds and label extent. Test both scroll extremes before adjusting spacing. |
| Android build fails | Read the first Console error, check modules, bundled tool paths, storage, output folder, enabled scenes, missing references and local localization assets. Resolve compiler errors before Gradle retries. |
| Device missing or installation rejected | Verify cable and authorization with adb devices. Check ABI, free storage, signature and Android version. Preserve existing app data before uninstall decisions. |

## 15. What the current project does and does not automate

- [IntegrationGuide](IntegrationGuide.md) begins with historical M1/M2 instructions. Directory tools are implemented. Prefer Add floor over duplicating registered objects and manager bakes over the older in-place rebake command. The manager assigns an FBX directly beneath Presentation. ReplaceableModel is a prototype convention.
- [BuildingManagerGuide](BuildingManagerGuide.md) abbreviates several button names. Use the exact labels above. A shell copies the saved prototype, requires a blank path and empty directory and does not register build scenes. It cannot upgrade Building.unity. Both new roots initially coincide. No automatic elevation, plan segmentation, door inference, actual stair distances, category assignment by mesh or automatic campus outlines exist.
- The earlier [ConfigurationGuide](ConfigurationGuide.md) still mentions Directory Panel Results Offset and Preview Offset. The corrected interface uses saved Directory children including DestinationPreview and Results. Preserve [M5.1 design settings](UIDesignGuide.md). The historical NavigationPanel instructions alone do not describe the current responsive sheet.
- Use [CodeGuide](CodeGuide.md) with the actual scripts under Assets/WayGuide/Scripts. Editor/BuildingManager, BuildingAuthoring, ManagerRooms, ManagerMetadata, ManagerScene, DirectoryCsv and BuildingChecks define authoring behavior. Buildings/FloorPresentation and BuildingView, Navigation/FloorNavigation, RoomLocation, NavigationConnector, RoutePlanner and BuildingNavigation define the runtime contract. Camera/MapCamera, UI/MapContentArea, UI/NavigationSheet and Campus/SelectableBuilding explain the display and hit behavior.
- Treat old test totals and renders as prototype evidence only. No Editor screenshots were available for the Manager in the inspected M4 logs. The hierarchy diagrams and exact controls above describe the source. Verify external Blender and phone menu wording against your installed versions. No project configuration, scene migration, new APK or physical-device result is supplied here.
