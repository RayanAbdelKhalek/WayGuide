# Configuration Guide

Current implementation: M0–M4, Unity 6000.6.12f1. Edit saved scenes outside Play Mode;
Play Mode changes normally disappear on exit. Paths below are relative to the project.
No camera or appearance adjustment requires a NavMesh rebake. Save modified scenes/assets.

## Quick reference

| Change | Open and select | Component → section → Inspector field |
|---|---|---|
| **Mouse-wheel zoom** | **Assets/WayGuide/Scenes/Building_Prototype.unity → Main Camera** (or Campus.unity → Main Camera) | **Map Camera → Zoom → Mouse Wheel Zoom Sensitivity**, default **0.18** |
| Right-drag rotation | Building_Prototype → Main Camera | Map Camera → Rotation — individual floors only → Mouse Rotation Sensitivity, 180 |
| Two-finger rotation | Same Main Camera | Map Camera → Rotation — individual floors only → Touch Rotation Sensitivity, 1 |
| Accidental touch rotation | Building_Prototype → BuildingExploration | Pointer Gestures → Touch twist → Twist Threshold, 3 degrees |
| Pan speed | Either scene → Main Camera | Map Camera → Panning → Mouse Pan Sensitivity / Touch Pan Sensitivity |
| Overview spacing/scroll | Building_Prototype → BuildingExploration | Building View → Overview spacing and scrolling → Floor Gap / Scroll Sensitivity |
| Route width/color | Building_Prototype → BuildingExploration | Route Display → Route appearance → Width / Route Color |
| Snap tolerance | Building_Prototype → BuildingExploration → Ground floor / First floor / Second floor | Floor Navigation → Query validation → Snapping Tolerance |

Inspector labels are Unity's human-readable rendering of the serialized names in parentheses
below. Campus and building cameras are independent saved components. There is no separate
camera-settings asset. Individual floors share the building camera configuration; M1/M2 did
not retain individual per-floor camera states, so selecting a floor frames it afresh.

## Camera settings

Both scenes have a root **Main Camera** with **MapCamera**. Sections and labels are exact.
Rotation fields are only used in individual building-floor mode, never campus or overview.

| Section / field (serialized name) | Current value, units/range | Effect and follow-up |
|---|---|---|
| General / View Camera (`viewCamera`) | Saved Camera reference | Keep bound to this camera. Not a sensitivity setting. |
| General / Viewing Angle (`viewingAngle`) | 60 degrees; 20–85 | Higher looks more downward; lower exposes more wall height. Re-enter view to reframe. Applies to overview inclination too. |
| General / Default Yaw (`defaultYaw`) | 0 degrees; 0–360 | Initial horizontal orientation when framing a floor/campus. Overview explicitly uses yaw 0. No automatic per-floor memory. |
| Panning / Mouse Pan Sensitivity (`mousePanSensitivity`) | Campus 1, building 0.85; minimum .01 | Multiplies ray-plane displacement; higher moves focus farther for a drag. |
| Panning / Touch Pan Sensitivity (`touchPanSensitivity`) | Campus 1, building 0.85; minimum .01 | Same multiplier, independently for one finger. |
| Zoom / Minimum Distance (`minimumDistance`) | Campus 8, building 6 model units; minimum .1 | Higher prevents close inspection; lower permits closer zoom. Keep below Maximum Distance. |
| Zoom / Maximum Distance (`maximumDistance`) | Campus 100, building 120; minimum 1 | Higher permits farther zoom-out; lower limits it. Keep above Minimum Distance. |
| Zoom / Mouse Wheel Zoom Sensitivity (`mouseWheelZoomSensitivity`) | .18 log-distance per normalized step; .01–1 | Higher makes wheel zoom faster. Distance multiplies by exp(-step × setting). |
| Zoom / Touch Pinch Sensitivity (`touchPinchSensitivity`) | 1; minimum .01 | Multiplies log(new span / old span). Higher makes pinch zoom faster; 1 follows span ratio. |
| Rotation — individual floors only / Mouse Rotation Sensitivity (`mouseRotationSensitivity`) | 180 degrees per screen-width drag; minimum 0 | Higher turns farther for the same horizontal right-drag; 0 disables that input's rotation. |
| Same / Touch Rotation Sensitivity (`touchRotationSensitivity`) | 1 camera degree per twist degree; minimum 0 | Higher amplifies twist; 0 disables twist rotation without disabling pinch. |
| Same / Rotation Smoothing (`rotationSmoothing`) | 18 per second; minimum 0 | Higher positive values converge faster; lower positive values feel softer. **0 is immediate**, not frozen. |
| Smoothing and inertia / Pan Smoothing (`panSmoothing`) | 16 per second; minimum 0 | Same exponential response convention; 0 immediate. Does not soften wheel zoom. |
| Same / Inertia Decay (`inertiaDecay`) | 7 per second; minimum 0 | Higher positive values stop coasting sooner; lower positive values coast longer. **0 disables inertia**. |
| Movement boundaries / Movement Bounds (`movementBounds`) | X/Z Rect; inspect scene values | X/Y in this Rect represent world X/Z focus limits. Width/height enlarge allowable travel; yaw does not rotate limits. |
| Same / Content Bounds (`contentBounds`) | World Bounds | Initial Awake framing; a selected floor supplies its own bounds afterwards. Larger envelopes require more distance. |
| Same / Reset Duration (`resetDuration`) | .35 seconds; minimum .1 | Higher makes Reset view slower. Campus Reset uses the stored home state. |

All rows: save scene; restart/re-enter view to assess initialization settings; **no rebake**.
Boundary clamping can prevent exact cursor anchoring when the requested focus lies outside
Movement Bounds. Limits constrain focus, not the complete camera frustum.

### Why wheel zoom changed

Input System's default UniformAcrossAllPlatforms behavior already supplies normalized wheel
steps. The old code divided that value by 120 and multiplied .12: one step yielded .001,
only about 0.1% distance change. The new .18 setting gives about 16.5% zoom-in per step
(exp(-.18) = .8353). Native Windows input explicitly configured to KeepPlatformSpecificInputRange
still uses /120. No delta-time multiplier or zoom smoothing was responsible. Pinch remains 1.
These are provisional defaults verified with synthetic input, not a physical mouse feel study.
Overview wheel scrolling deliberately keeps its old calculation and independent setting.

## Gesture thresholds and input ownership

Select **CampusExploration** in Campus or **BuildingExploration** in Building_Prototype;
component **Pointer Gestures**:

| Section / field | Value / units | Increase/decrease and follow-up |
|---|---|---|
| Selection thresholds / Drag Threshold (`dragThreshold`) | .012; .001–.05 of smaller screen dimension | Higher needs more travel before pan; lower can classify taps as drags. |
| Selection thresholds / Tap Duration (`tapDuration`) | .45 seconds; .1–1 | Higher accepts longer stationary taps. |
| Touch twist / Twist Threshold (`twistThreshold`) | 3 degrees; 0–15 | Higher ignores more initial twist; lower starts rotation sooner. Consumed dead zone resets with a changed pair. |
| Touch twist / Minimum Touch Span (`minimumTouchSpan`) | 20 screen pixels; minimum 1 | Higher rejects near-overlapping fingers more conservatively; lower accepts noisier angles. |

Save scene; no rebake. Right-drag is exclusive, horizontal only. A gesture that starts on UI
is blocked. Stable touch IDs determine pair order. Changing count/IDs rebases without applying
a delta; cancellation/focus loss waits for all pointers to release. Views control rotation
permission; do not enable it globally to work around an input problem.

## Floor layout and scene timing

**Building_Prototype → BuildingExploration → Building View**:

| Section / field | Meaning | Effect / steps |
|---|---|---|
| Overview spacing and scrolling / Floor Gap (`floorGap`) | .09 viewport-height fraction; .02–.25 | Higher increases minimum projected gap. Width/depth and labels also contribute. Re-enter overview; no rebake. |
| Same / Scroll Sensitivity (`scrollSensitivity`) | 1; minimum .1 | Higher increases overview vertical drag/wheel movement. Independent of MapCamera zoom. No rebake. |
| Same / Scroll Inertia (`scrollInertia`) | 7 per second; minimum 0 | Higher stops sooner; lower coasts longer; 0 disables coasting. No rebake. |
| Building and floor references / Definition, Floors (`definition`, `floors`) | Saved asset and FloorPresentation array | Add configured floors to the array. Sorted by Level at runtime. Validate all bindings. |

**Bootstrap → Application → Scene Flow → Transition timing (seconds)**:
Fade Duration (`fadeDuration`) .2 and Approach Duration (`approachDuration`) .3 are seconds,
minimum 0. Increasing slows fades/campus approach; decreasing shortens them. No rebake.
The Persistent Bootstrap Canvas section contains required loading/error bindings, not speed.

## Building and floor definitions

**Assets/WayGuide/Data/Buildings/Prototype.asset** and **Library.asset** use
**BuildingDefinition** (ordinary Inspector fields, no custom header): Stable Id (`stableId`),
Display Name (`displayName`), Supported (`supported`), Scene Path (`scenePath`). IDs must be
unique/nonempty. Supported enables entering a correctly configured scene; the full .unity
path must also be included in Build Profiles. Names change displayed titles. No numeric
increase/decrease applies. Save asset and validate scene references; no rebake for metadata.
Campus SelectableBuilding bindings point to these assets. Adding a supported building needs
saved geometry, colliders, labels, a configured BuildingView and navigation, not a code branch.

**Building_Prototype → BuildingExploration → Ground floor / First floor / Second floor → Floor Presentation**:

- Floor identity: Stable Id (`stableId`), Display Name (`displayName`), Level (`level`, integer).
  Higher Level sorts higher in overview. Never reuse IDs. Metadata changes need no rebake.
- Coordinate registration: Navigation Root (`navigationRoot`) references FixedNavigationSpace;
  Presentation Root (`presentationRoot`) references Presentation; Model Root (`modelRoot`)
  references Presentation/ReplaceableModel. Selection Colliders (`selectionColliders`) must
  contain selectable saved colliders; Label Anchor (`labelAnchor`) is the overview label.
  Preserve separate fixed and movable roots. Transform/model edits require corresponding
  navigation geometry review and possibly rebake, not merely a label change.
- Framing bounds: Calculate Model Bounds (`calculateModelBounds`) true computes cached renderer
  bounds on initialization. When false, Framing Bounds (`framingBounds`) is the manual local
  envelope. Larger bounds zoom farther out and reserve more overview space. No rebake for
  framing-only changes. Test widest/deepest floors and portrait layout.

## NavMesh and endpoint configuration

At each floor's **FixedNavigationSpace → NavMesh Surface**, keep Collect Objects = Children,
Use Geometry = Physics Colliders and Include Layers = Ignore Raycast for the authored invisible
EditableNavigationGeometry. **Agent Type must be unique per floor** (WayGuide prototype-floor-0,
-1, -2). This isolates queries even if floors overlap; snapping distance is not isolation.

In Unity's **Window → AI → Navigation → Agents**, select the matching agent: radius .25 m,
height 1.8 m, step height .2 m, max slope 40 degrees. Larger radius requires wider corridors;
larger height requires more clearance; larger step/slope permits more climbs. Keep realistic
positive dimensions. Surface Override Voxel Size is enabled at .05 m: smaller voxels improve
resolution at a memory/bake cost. **Agent, collider, voxel and navigation-geometry changes require
rebaking**. Use **WayGuide → Navigation → Rebake configured floors in open scene**, save scene,
then **Validate open building**. The rebake tool preserves baked-asset GUIDs. Bakes reside at
Assets/WayGuide/Data/Navigation/prototype-floor-N.asset. Do not rerun prototype authoring tools.

At **Ground floor / First floor / Second floor → Floor Navigation → Query validation**:

- Snapping Tolerance (`snappingTolerance`) .45 world metres, minimum .01: larger accepts points
  farther from walkable polygons; smaller rejects borderline points. Does not cross agent filters.
- Local Query Bounds (`localQueryBounds`) bounds in the fixed floor-local frame: enlarge only
  for valid expanded geometry; smaller bounds reject more endpoints/corners.

These validation fields need no rebake by themselves; revalidate entrances/approaches and
recalculate routes. Restart Play Mode after authoring edits to avoid stale session results.

## Rooms and connectors

Room bindings live under each **Presentation**, e.g. **ClassroomBinding → Room Location**.
Ordinary Inspector fields: Stable Id, Floor, Entrances, Selection
Colliders, Label Anchor, Publicly Traversable, Highlight (serialized camelCase equivalents).
Entrances is a Transform array; Entrance1/Entrance2 children identify physical door candidates
in the presentation-local frame. Move them to real walkable door approaches. More valid
entrances give the planner more candidates; they are not arbitrary path shortcuts. Moving
an entrance on existing walkable geometry needs validation, not rebake; changing walls or
walkable corridors requires matching navigation geometry and rebake. Publicly Traversable is
metadata; toggling it alone does **not** make a room walkable. Highlight and colliders must
reference saved scene objects. Labels resolve from the M3 directory.

**BuildingExploration → Staircase1 / Staircase2 / Elevator → Navigation Connector**:

| Section / field | Units / meaning | Effect and follow-up |
|---|---|---|
| Identity and availability / Stable Id, Kind, Available | Unique string; Stairs/Elevator; bool | Available false removes this connector from routing. No rebake. Recalculate. |
| Fixed approach points and physical costs / Stops (`stops`) | Each entry: Floor and Approach | Approach must be below that floor's FixedNavigationSpace and reachable. More stops serve more floors. Validate after editing. |
| Same / Stair Connections (`stairConnections`) | From Stop / To Stop are zero-based indices; Walking Length >0 model metres | Larger Walking Length makes that physical stair link more expensive; smaller favors it. Explicit links are bidirectional. No rebake for cost alone. |

Elevators join all configured stops using the absolute fixed-world vertical separation as cost;
there is **no editable elevator wait-time/cost multiplier**. Do not move fixed roots merely to
change preference. Approach changes on existing mesh need validation; changed walkable geometry
needs rebaking. Stairs preference excludes elevators. Elevator preference uses elevator links
without stairs first, then reports stairs fallback only if that graph cannot reach a destination.

## Route appearance and markers

**Building_Prototype → BuildingExploration → Route Display**:

| Section / field | Current value / units | Effect and follow-up |
|---|---|---|
| Shared material and marker prefabs / Route Material (`routeMaterial`) | Assets/WayGuide/Art/Materials/Route.mat | Uses WayGuide/Route shader. Preserve shader compatibility. |
| Same / Origin Marker Prefab, Destination Marker Prefab, Connector Marker Prefab | Assets/WayGuide/Prefabs/Navigation/*.prefab | Editable dynamic marker visuals; change mesh/scale/material in prefab. |
| Route appearance / Width (`width`) | .28 model metres; minimum .01 | Higher is thicker; lower thinner. |
| Same / Height Offset (`heightOffset`) | .16 model metres; minimum 0 | Higher lifts route/markers above floor; too low risks z-fighting. |
| Same / Route Color (`routeColor`) | Blue | RGB chooses route color independently from theme; this cutout shader does not use alpha blending. |
| Directional pattern / Pattern Length (`patternLength`) | 1.3 model metres; minimum .1 | Higher spaces dashes/arrows farther apart. |
| Same / Animation Speed (`animationSpeed`) | .6 shader UV-distance units/second | Higher moves pattern faster; 0 stationary; negative reverses direction, so retain positive for destination direction. |

No rebake. Restart/recalculate to refresh all geometry settings. Runtime Route style and Motion
buttons call SetStyle and save local PlayerPrefs; style is Solid, Dashed or Arrows. Animation
is shader-based. Marker colors come from prefab materials: Origin.mat green,
Destination.mat orange, Connector.mat blue in Art/Materials. DestinationHighlight.mat colors
the saved room highlight. Edit materials for color; edit prefabs for shape/scale.
**Building Navigation → World selection → Marker Grab Pixels (`markerGrabPixels`)** defaults
32 screen pixels (minimum 1): higher makes the pending arbitrary-origin marker easier to grab,
lower makes grabbing more precise. Selection Layers (`selectionLayers`) restricts world hits
to the authored selection layer. No rebake for these interaction/visual settings.

## Safe editing sequence

Change one related group, save, run from Bootstrap, inspect campus/overview/individual floor,
then run relevant tests (Docs/Testing.md). For navigation edits rebake when required and run
Validate open building. Review scene/asset diffs and preserve unrelated owner settings.
Keep this guide and CodeGuide.md synchronized whenever systems or important fields change.

## M3 directory authoring quick reference

All paths below start at Assets/WayGuide. Edit outside Play Mode and save, then restart from
Bootstrap to rebuild cached search rows. The sample staff and assignments are fictional.

| Asset or hierarchy | Inspector fields and effects |
|---|---|
| Data/Buildings/Prototype.asset and Library.asset → Building Definition → Offline search | English, Turkish, Aliases, Directory. Set Supported and Scene Path for a usable indoor scene. Library deliberately has no directory. |
| Data/Buildings/PrototypeDirectory.asset → Building Directory → Entries | Stable Id, Floor Id, Floor Name, Display Name, English, Turkish, Code, Category, Aliases, Professors, Description, Searchable. Keep Floor Name synchronized with the floor caption. |
| Each Professors element | Display Name, Title, Aliases. Add several elements or repeat a person on several rooms. Update each assignment when renaming. |
| Data/Categories/*.asset → Poi Category | Stable Id, Display Name, English, Turkish, Aliases, Color, Icon. Use Create → WayGuide → POI Category and assign the asset on entries. Color and optional sprite are independent metadata reserved for styling. The provisional list displays category text. |
| Scenes/Campus.unity → CampusUI/SafeArea and Scenes/Building_Prototype.unity → BuildingUI/SafeArea → Directory Panel → Matching | Fuzzy Minimum defaults to 5 normalized characters, range 4–12. Raising it reduces short typo suggestions. Configure each scope separately. |
| Both SafeArea/Directory hierarchies | Query (TMP Input Field, Character Limit 80), Category, Clear, Close, Results/Rows, Information, ConfirmSearch. Edit Prefabs/UI/SearchResult.prefab for pooled row appearance. |

To add a room, expand Entries and assign a unique stable ID matching Room Location → Stable Id
on the selected floor's Presentation binding. Copy Floor Presentation → Stable Id to Floor Id.
Assign Category and a nonempty display name. Add aliases in either language, optionally a code,
description and staff. Clear Searchable for map-only selection. Register the binding in
BuildingExploration → Building Navigation → Rooms, set its Floor, Entrances, Selection Colliders,
Label Anchor and Highlight. Names and categories now come exclusively from the directory.
Do not put scene objects in assets. Run WayGuide → Navigation → Validate open building.
Fix duplicate IDs, missing metadata, invalid category, incorrect floors or unsampled entrances
before shipping. Text edits require no rebake. Geometry changes follow the earlier rebake steps.

For another supported building create a Building Definition and Create → WayGuide → Building
Directory, assign a unique building ID, directory and enabled scene path, register its campus
Selectable Building in Campus View → Buildings and use the same definition in Building View.
Reuse the saved search hierarchy and rebind Directory Panel → View to the local view.
The directory has one owner. Category All includes buildings on campus. Cycling to a specific
category shows only rooms. No list is shown for an empty query.

## M4 · Tools → WayGuide → Building Manager

Use [BuildingManagerGuide.md](BuildingManagerGuide.md) for all seven tabs and [DirectoryExample.csv](DirectoryExample.csv)
for practice. The scene and asset paths in the M3 section remain current. Building → Create definition
and Create associated directory use new asset paths. Campus binding uses CampusExploration → Campus View →
Buildings. Floors controls Floor Presentation → Level, Model Root and fixed and visual roots.
Sync floor captions and labels copies Display Name into cached Floor Name. Floors → Floor agent
changes only the selected NavMesh Surface. Open Window → AI → Navigation → Agents for deliberate
global clearance edits. New bakes go to Assets/WayGuide/Data/Navigation/FloorBake*.asset.
Rooms & POIs → Floor-local position uses metres in the visual root frame. Activate after validation
clears the pending flag. Connectors → Walking Length uses metres. Categories & Professors →
Synchronize assigned rooms copies the first assignment by Person Id. Use Import / Export → Preview CSV
before Apply preview. Validation → Validate all definitions and open scenes flags unavailable checks.
All manager configuration lives in existing asset/component fields except transient window selection,
filters and drawing controls. There is no separate runtime manager.

## M5 configuration

- Open Assets/WayGuide/Mobile/Theme.asset (MobileTheme). Primary #861F41, Dark #60152E, Background #F4F5F7, Surface #FFFFFF, Ink #202124, Secondary #70757A, Border #DADCE0. Success #00684B, Error #A6201C, Selected #FFDEE6. Disabled is a multiplicative RGBA tint (0.65, 0.65, 0.65, 0.55). Regular and Semibold reference Inter. Heading 40, Body 28, Control 27 and Small 24 are TMP sizes in reference Canvas units. Padding 16 controls action margins, Gap 8 separates directory rows. Rounded is the shared sliced sprite. Use Theme Binding > Preview theme on a component or enter Play Mode. To keep a custom static style and literal caption, disable that binding. Keep bindings on translated controls.
- Bootstrap.unity > Application > App Settings holds English, Turkish, English Text, Turkish Text and Theme. Assets/WayGuide/Mobile contains en.asset, tr.asset, Interface.asset (shared keys), Interface_en.asset and Interface_tr.asset. Use WayGuide > Interface translations, search by key, edit both languages, preserve numbered placeholders and save. For a new key, use StringTable.AddEntry with the same key on both tables in an Editor authoring pass and save both tables and shared data. Assign Key on Theme Binding or call AppSettings.Text with matching arguments. Missing entries log a warning and fall back to English then WayGuide.
- Bootstrap > PersistentUI > SafeArea contains Welcome, Settings, Confirmation and TransitionError. LoadingScreen is a full-canvas fade with centered content. Its Indeterminate > Loading Indicator rotates at 180 degrees per second when visible. CampusUI and BuildingUI use SafeArea, Directory and settings. The Expand scalers use 720 × 1120, fitting both dimensions. Safe Area normalizes Screen.safeArea on changes. Search accounts for the keyboard height above the bottom inset. SearchResult and FloorSelectorEntry live under Assets/WayGuide/Prefabs/UI.
- PlayerPrefs prefix WayGuide. Keys Language (en or tr, default en), LanguageChosen (0), Haptics (1), BuildingLabels (1), RoomLabels (1), Sensitivity (float 1), RouteStyle (0 solid, 1 dashed, 2 arrows) and RouteAnimation (0). Flags are integers. The last two retain their original keys and valid values. Invalid flags and styles use defaults. An invalid language requires confirmation again. Confirmed reset writes English and defaults with LanguageChosen set to 1. Directory assets are untouched.
- Settings > Controls advances sensitivity by 0.25× from 0.5× to 2× and wraps. Map Camera fields Mouse Pan Sensitivity, Touch Pan Sensitivity, Mouse Wheel Zoom Sensitivity, Touch Pinch Sensitivity, Mouse Rotation Sensitivity and Touch Rotation Sensitivity are multiplied by this value. Wheel normalization precedes multiplication. Zoom uses logarithmic distance. Building View > Scroll Sensitivity remains independent. BuildingUI > SafeArea > Bottom Sheet and Navigation Sheet control the contextual panel as detailed below. Route Display retains Width, Height Offset, Route Color, Pattern Length and Animation Speed.
- Bootstrap > Application > Application Bootstrap > Target Frame Rate 60. Policy > Fallback 30, Window Seconds 2, Minimum Fps 45, Slow Windows 3, Grace Seconds 5. Below 45 average FPS for three consecutive complete windows triggers the session latch. A healthy window clears the streak. Samples are capped at 100 ms. Startup, transitions, pause and lost focus clear evidence and restart grace. No automatic recovery until relaunch. Keep the threshold below the normal target.
- Haptics use Unity Handheld.Vibrate only on supported Android players after endpoint confirmation and successful routing. Editor and desktop do nothing. Device strength and duration are system-controlled. Check the merged VIBRATE permission and actual feedback on hardware.

## M5.1 visual controls

See [UIDesignGuide.md](UIDesignGuide.md) for all theme roles, dimensions and review criteria. In Assets/WayGuide/Mobile/Theme.asset configure Small Radius 18, Card Radius 36, Sheet Radius 48, Pill Radius 56, Elevation, Shadow, Rounded, Tint, Icon Size 42, Touch Size 88, List Inset 24, Feedback Seconds 0.10, Overlay Seconds 0.20 and Sheet Seconds 0.24. Theme Binding > Standard Icon or Standard Target opts a graphic into uniform sizing. Other graphics retain their Rect Transform sizes.

Building_Prototype.unity > BuildingUI > SafeArea hosts Bottom Sheet (Collapsed 152, Placement Actions 112, Maximum Fraction 0.42, Snap Fraction 0.5), Navigation Sheet (Room Height 250, Placement Height 222, Endpoints Height 272), Map Content Area (Clearance 16) and Directory Panel (Results Offset 267, Preview Offset 366). Keep height changes consistent with the matching Body offset and action positions in NavigationPanel. IndividualFloorControls > Floor Rail > Gap is 16. Campus.unity > CampusUI > SafeArea uses the same Directory Panel and Map Content Area components. In Bootstrap.unity use PersistentUI > SafeArea > Settings for setting rows and their Switch Indicator fields, Welcome for language choice and Confirmation for reset and exit. All measurements except seconds and fractions are Canvas units.

### M5.1 visual corrections

In Building_Prototype → Main Camera → Map Camera, Individual Floor Fill defaults to 0.95 (0.70–1.00). It targets a fraction of the available width after the right rail and Map Content Area clearance. Vertical fit and zoom limits still apply. Re-enter a floor to see changes. Leave BuildingExploration → Building View → Floor Gap at 0.09 unless replacement model bounds or labels need more room. Check both scroll limits with the sheet expanded.

Under both content scenes’ SafeArea → Directory, edit DestinationPreview for the icon, heading, code/category, location and professor lines. ConfirmSearch remains the sibling action. Information handles empty, no-match and error states. Results begins just below Rule.
