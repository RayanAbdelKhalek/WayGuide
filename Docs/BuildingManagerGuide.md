# Building Manager manual

Open **Tools → WayGuide → Building Manager** in Unity 6000.6.12f1 outside Play Mode.
Choose Prototype (Eğitim Sarayı) under Building. Open building additively and, for registration
checks, open Campus additively. Unity may require saving an untitled scene first. Save your
work explicitly. Refresh after external hierarchy or asset edits. The Guide button opens this file.
The window stores the current definition, floor, room ID and tab. A scene must match both
the definition and Scene Path. Close extra content scenes before playing from Bootstrap.

## Building

Use the definition list or object picker. Inspect Display Name, English, Turkish, Aliases,
Supported, Scene Path and Directory. Library is intentionally unsupported. It needs no directory.
Use Locate definition or Locate directory to inspect assets. To set up another supported building:

1. Create definition under Assets/WayGuide/Data/Buildings, supply display names and aliases.
   Create associated directory at a new path. Keep Scene Path empty for the next step.
2. **Create empty scene from approved shell** copies the saved Building_Prototype scene to a
   new path, strips only the copied floor and connector subtrees after confirmation, clears
   their arrays, assigns the selected definition and saves the new scene. This assumes the
   approved direct-child hierarchy. Inspect the new scene if creation stops. Never overwrite
   an existing scene. The camera, listener, BuildingExploration, interface and navigation
   controls are reused. Do not copy Bootstrap, its EventSystem or its services. Finish floor
   configuration before playing. Add the new scene to the enabled shared Build Profiles list.
3. Alternatively prepare a dedicated copy in Unity, change Building View → Definition,
   clear Building View → Floors and Building Navigation → Floors, Rooms and Connectors on the
   copy, and archive the copied visual and navigation hierarchies. Disable their surfaces.
   Set the full scene path on the definition. Never edit a shared template bake in place.
4. Open Campus. Duplicate an existing campus representation, replace its model as needed,
   clear the copied Selectable Building → Definition and configure Selection Colliders, Label
   Anchor, Label, Tinted Renderers and Outline. Confirm references belong to the copy.
   Choose it under Campus binding, then Register binding. This assigns Definition and adds it
   to Campus View → Buildings. Existing bindings cannot be silently reassigned.
5. Check Validate building. Save Campus, the building scene and modified assets explicitly.
   Close unused scenes. Test from Bootstrap so only one content camera and listener are active.

## Floors and models

Select a floor by row or Current floor. New floor name and New level → Add floor produces a
registered Floor Presentation and Floor Navigation, label, Presentation, FixedNavigationSpace,
NavMesh Surface and an empty EditableNavigationGeometry child. It creates no walkable surface.
Level is an integer. Higher levels appear first in the overview. Use unique levels. Floor
Presentation → Display Name is authoritative. **Sync floor captions and labels** updates
saved labels and the campus directory caption cache by Floor Id. The current floor component
has one display caption. It does not have independent English and Turkish fields.

Import separate FBX files into Assets. Verify metre scale, pivot, axes and orientation.
Choose New visual asset → Assign FBX / prefab. This instantiates a linked visual under Presentation
and updates Model Root. The old model stays available. Compare alignment against existing
entrances and stops, transfer any required selection colliders, then disable the obsolete
visual after inspecting its children. Keep Room Location bindings, labels and entrances outside
replaceable model hierarchies. Leave both registration roots at unit scale with matching axes.
Set floor-local origin consistently. FixedNavigationSpace carries real elevation. Presentation
is the movable visual coordinate system. Never parent navigation below it.

Recheck Calculate Model Bounds or Framing Bounds, Floor Gap, floor Selection Colliders, label
position, Local Query Bounds and camera range. Add model selection colliders on WayGuideSelection
to Floor Presentation for overview taps. A new floor starts with a label collider. Reposition
the label outside the model. Unregister floor refuses dependent entries, rooms and stops.
It disables and retains the hierarchy and removes both registrations. Review any external links.

## Navigation geometry and baking

Use fixed-root child colliders on Ignore Raycast for public corridor, doorway and public-space
surfaces. Keep ordinary rooms excluded. A Publicly Traversable flag alone never changes a bake.
Never include visual geometry or WayGuideSelection colliders in these sources. The manager
requires Children, Physics Colliders and only Ignore Raycast. Place stops below the fixed root.

Open **Window → AI → Navigation → Agents**. Inspect global settings and deliberately create
one unique type per floor if necessary. Do not remove or change types used by other buildings.
The prototype uses radius 0.25 m, height 1.8 m, step 0.2 m and max slope 40 degrees. Confirm
these against actual dimensions. Choose Floor agent in Floors. Inspect fixed root and surface
for layers, voxel resolution and included geometry. Negative generated IDs can be legitimate.

Use Bake selected floor or Bake all building floors. Each creates a new asset under
Assets/WayGuide/Data/Navigation, preserving previous bakes. Save the scene to retain new
references. Check validation after each change. An enabled registered surface must sample
walkable geometry with its own filter. The source-centre probe can miss irregular meshes.
For a reported failure inspect bounds, layer, clearance and sample positions. Confirm real
paths between entrances and stops too. Floor filters reject another loaded surface sharing
the same type. Close unused buildings before checking or baking.

Rebake after modifying source geometry, clearance, agent, voxel settings or walkable layout.
Moving visual geometry alone requires alignment review. Caption, code, professor, alias and
category edits need no bake. Moving an entrance or approach on the same mesh needs validation.

### Local Query Bounds

Open **Tools → WayGuide → Building Manager → Floors** and choose **Current floor**.
Below **Local Query Bounds**, enable **Show Query Bounds** to see a cyan box, floor name
and dimensions in Scene View. The box follows the fixed navigation root. Edit Center or Size
to adjust it manually. A valid baked entrance outside this box can still fail validation.

Set **Padding per side (m)** in local X/Y/Z (defaults 0.5, 2, 0.5). Click **Recalculate
Query Bounds** for this floor or **Recalculate All Floors** for the selected building.
Review each proposed Center and Size and any skipped floors. **Cancel** leaves values alone.
**Apply** replaces only eligible bounds, including any previous manual margins. Undo or Redo
the batch as one edit. Save the scene yourself after review. Neither command bakes.

**Validate floor** flags outlying source colliders without editing them. Locate the collider
and check whether it belongs in the bake before expanding the box. Mesh envelopes can include
empty space. Check entrances and stair approaches separately.

## Rooms & POIs

Filter by floor, category, searchable status, validation flags or text including professor,
room code and name. Clear Category to show all. Refresh validation flags after changes.
Rows show the floor, code and name. Hover for the stable ID. A POI row selects its floor.

1. Select the floor. Set New POI name and optionally Category. Choose Create POI and click
   a model collider in Scene View. Only colliders below that Presentation can be hit. Orbit
   with Alt. Escape cancels. Selecting another object, changing tab or closing cancels.
   For an FBX without suitable colliders enter Floor-local position and create manually.
2. Edit the new entry fields. IDs use a kind prefix and random GUID and survive ordinary edits.
   A room and metadata entry are created together. Pending entries stay out of search.
   Use Frame physical binding to adjust its transform. Move binding to current floor explicitly
   reparents it and marks it pending. Review referenced geometry outside the moved subtree.
3. Create box, edit Center and Size or select an existing collider and Assign collider.
   Repeat for irregular shapes. Fit box to renderer bounds is a conservative envelope for a
   single room renderer. A combined FBX cannot reveal room boundaries. Create mesh collider
   uses a supplied mesh in the new child's local frame. Align it manually. Keep all selection
   geometry enabled, below Presentation, on WayGuideSelection and out of the bake.
4. Place entrance in Scene or enter floor-local coordinates and Add entrance. Use the displayed
   local transform fields or frame and move with Unity's tools. Entrance name is for authoring.
   Put each doorway approach on the public side. Green markers sample successfully and red ones
   fail the floor filter and Snapping Tolerance. No automatic relocation takes place. Keep all
   valid alternatives for shortest-path routing. Detach removes a reference and keeps the object.
5. Validate POI. Fix errors, then Activate after validation and confirm physical placement.
   Searchable false keeps a completed room map-only. Pending records preserve the requested
   Searchable flag. Save scene and directory, then restart from Bootstrap to rebuild the index.
   Assign an optional existing Highlight object for destination highlighting.
6. Delete POI removes the directory entry including assignments and unregisters and disables
   its binding after confirmation. External objects are retained. Review their layer and other
   references. Undo restores ordinary changes. Never delete a shared mesh as cleanup.

For ID repair on a unique record, enter Replacement ID, inspect the preview, then confirm.
Floor repair updates affected directory floor IDs. Room repair updates both halves. Building
and connector references are object references. Re-export CSV after identity changes.
When duplicates are ambiguous, compare physical ownership in the Inspector and directory
before correcting the specific pair manually. Never pick an arbitrary duplicate.

## Connectors

Create New staircase or New elevator. Name the object, set Kind and Available. Pick each served
floor and place a stop in Scene or Add current floor stop from local coordinates. The visual
hit is converted into fixed floor-local coordinates. Inspect and frame each approach. Stop
indices are zero-based. Add stair link, choose From Stop and To Stop, and enter measured positive
Walking Length in metres along the stair path. Links work in both directions. Zero is unfinished.
Connect only real connections. Removing a stop removes incident links and renumbers remaining
indices after confirmation. Approach objects stay in the scene. Elevator links automatically
use absolute vertical distance between all served stops. Distinct elevations are essential.
Validate network. A connected staircase-only building needs no elevator.

## Categories & Professors

Pick a Poi Category or Create category. Edit Stable Id, Display Name, English, Turkish, Aliases,
Color and Icon. Review listed uses and choose Reassign to before confirming replacement in this
directory. The manager does not delete category assets. Check other directories before retiring
any asset. Stable category ID changes require updated CSV keys.

Select the intended room under Rooms first. Use New professor for that room. Choose an existing
person by ID to assign additional rooms. Edit the first assignment's Display Name, Title and
Aliases, then Synchronize assigned rooms. Matching uses Person Id within one directory.
Identical names can represent different people. Removing the last assignment removes the inline
record after confirmation. The two fictional M3 assignments for Çağla Şahin share demo-person-1.
No name-based automatic merging occurs.

## Import / Export

Export CSV first and keep a backup. Import text columns as plain text in spreadsheet software
to preserve leading zeros and avoid interpreting formulas. Use UTF-8 comma-separated CSV,
one header, standard double quoting and doubled embedded quotes. BOM, CR/LF variants and
quoted line breaks are supported. See [DirectoryExample.csv](DirectoryExample.csv) for
fictional training rows targeting the prototype. Do not save practice changes to the original.

| Column in order | Meaning |
|---|---|
| buildingId | Exact selected definition ID |
| poiId | Existing ID to update, unused explicit ID to create, or uppercase NEW to generate |
| floorId | Exact registered floor ID, never a caption |
| code | Optional display code |
| displayName | Required room name |
| english | Optional English name |
| turkish | Optional Turkish name |
| categoryId | Existing unique category ID |
| aliases | Pipe-separated values |
| professors | Semicolon-separated records, each id~name~title~alias1\|alias2 |
| description | Optional free text |
| searchable | true or false, preserved independently of activation |
| publiclyTraversable | true or false, requires separate geometry review |

In nested values encode literal percent, pipe, tilde and semicolon as %25, %7C, %7E and %3B.
A professor without title or aliases still has four parts, for example guest1~Gül Şen~~.
Empty optional cells clear that metadata on update. Missing rows never delete entries.
Move an existing physical room in Rooms before importing a changed floor. CSV carries no
scene paths, coordinates, instance IDs or bake data.

Preview CSV lists creates, updates, unchanged records, pending work, warnings and errors.
Correct errors and preview again. Apply preview rechecks the plan and groups changes under Undo.
Inspect warnings about professor replacement. NEW is a creation request every time. Export after
applying to obtain permanent keys. New imports are pending at local zero. Move each binding to
the correct location, add colliders and entrances, check the label, validate and activate.
If you close the window or refresh, preview again. Text-only edits never start baking.

## Validation and Scene overlays

Use Validation for POI, floor, building or all definitions. Open Campus and each relevant
building additively for complete physical checks. Closed scenes receive a warning and asset
checks only. Filter by severity and text. Locate selects the affected object. Errors include
ambiguous IDs, bad floor registrations, missing models, invalid categories, duplicate agents,
unsampled entrances, conflicting selection ownership and disconnected stop networks. Warnings
include pending rooms, stale captions and inconsistent person records. Informational totals
summarize the inspected data. Validation never writes repairs. Optional metadata and identical
names are permitted. Test routes separately because logical connectivity alone cannot prove
walkability between every pair of doors.

Enable Scene overlays below the active tab and select building, floor or POI scope. Toggle IDs,
names and category discs, label anchors, entrance validity, selection bounds, approaches, root
labels and floor bounds. Repaint draws Editor handles only. Floor bounds use serialized framing
bounds until runtime initialization. Disable unused groups for large models.

## Four-floor Eğitim Sarayı rehearsal

1. Import the four owner-supplied FBXs separately. Prepare a supported definition and an empty
   building scene as above, or work on a controlled copy of the existing building.
2. Register Ground floor, First floor, Second floor and Third floor at levels 0 through 3.
   Assign models, align pivots and Presentation roots and measure fixed-root elevations.
3. Author separate public walkable colliders. Assign four distinct agent types, bake each and
   check filtered sampling. Recheck selection layers and framing bounds.
4. Create rooms manually or import metadata. Position bindings, assign category and staff,
   configure selection geometry, place every doorway and activate after validation.
5. Create only the actual stairs. Assign served stops and measured links between levels.
   Remove prototype elevator registration on the working copy if starting from a copy.
6. Validate Campus registration, all floors, entries and network. Save intentionally.
   Run from Bootstrap. Search by bilingual name, professor and code. Confirm a known origin,
   calculate a same-floor route, then a ground-to-third-floor route. Check intermediate
   landings, shortest entrances, overview, floor switching and absence of elevator preference.

## Persistence and limitations

Use Undo/Redo for serialized changes, paired imports and ordinary hierarchy edits. Save scene
and asset changes deliberately. Asset creation, scene copies, CSV writes, global settings and
bakes are outside reliable Undo. Use version control and backups. No automatic FBX segmentation,
real university records, floor measurements or device verification are supplied.

## M5 display language

Fill the English and Turkish fields of each building, POI and category. The UI prefers the selected language, then the original display name, then the remaining translation. Codes, professor names, person IDs, stable POI IDs and physical bindings are shared. The original floor caption remains authoritative. Synchronize directory captions after floor edits. Category color and optional sprite appear in search. Missing icons use a color chip. The authoring window remains in English.
