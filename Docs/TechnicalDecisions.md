# Technical decisions

## Approved

- Offline Android-first C#/Unity application; Windows development; portrait phones/tablets.
- Unity 6000.6.12f1 and URP. No Editor version change without approval.
- Saved editable scene objects, prefabs and uGUI/TMP UI; Editor-only generation permitted.
- Persistent Bootstrap plus Campus and separate supported-building scenes; async content loading.
- Modular namespaces/assemblies without a monolithic manager or excessive singleton framework.
- Hybrid per-floor NavMesh + explicit connector graph + Dijkstra using complete route costs.
- Navigation and presentation coordinates remain independent; routes store floor-local points.
- Ordinary rooms are destinations through entrances, not walk-through shortcuts.
- ScriptableObject building directories separate metadata/stable IDs from physical bindings.
- Custom bilingual ranked/fuzzy search; no external fuzzy dependency or silent ambiguous correction.
- English default and Turkish via Unity Localization; local preferences; Inter font with license in M5.
- Provisional NEU-inspired palette (not official brand verification): #861F41, #60152E,
  #F4F5F7, #FFFFFF, #202124, #70757A, #DADCE0. Central theme asset belongs to M5.
- Target 60 FPS with configurable sustained-performance 30 FPS fallback later; no adaptation in M0.
- Owner authorization updated in M2: commit successfully verified milestone work and push to configured main. Never force-push or rewrite published history; preserve local work and report push failures.
- 2026-12-09 owner approval: preserve the already staged Unity template as a separate baseline commit.
- 2026-12-09 owner approval: allow Unity Localization's required Addressables and Newtonsoft JSON
  dependencies solely for offline localization. No remote content or Addressables scene framework.
  UPM resolved Addressables 2.11.2, JSON 3.2.2 and Scriptable Build Pipeline 3.0.3 transitively;
  registry metadata specified lower minimum dependency versions. No direct Addressables dependency added.

## M0 implementation choices within the approved scope

- One runtime assembly initially, plus Editor and two test assemblies. Folders reserve later features.
- Retain Bootstrap through additive loading rather than DontDestroyOnLoad or a global singleton.
- Serialize the initial content scene path and frame target directly on the saved Application object.
  EditMode checks guard build-list validity; a broader scene reference abstraction is unnecessary in M0.
- Use existing mobile URP asset as Graphics fallback; retain Mobile/PC quality overrides.
- Retain template assets and existing compatible development packages. No cleanup of unrelated assets.
- Use provisional Android identifier `com.wayguide.app`; leave company name, minimum SDK 26,
  target SDK Auto, signing and release settings inherited and undecided.
- Minimal content scenes have a camera/light only. No UI, font, theme asset or geometry is needed yet.
- Use installed Editor batch APIs to resolve packages and save scenes; no Pipeline/MCP package added.

## Unresolved or intentionally deferred

M1 implements the camera, selection and floor presentation choices below; these supersede
the historical M0 statement that camera/floor settings and all UI are deferred.

- Final minimum Android API, release identifier, signing/keystore and release build settings.
- Per-floor isolation and coordinate registration were resolved in M2; see the implemented decisions below.
- Real-model calibration of provisional physical costs, snapping tolerances and camera/layout settings.
- Frame-rate fallback thresholds/hysteresis; physical Honor X8a profiling and tablet/device validation.
- Inter import/Turkish glyph coverage, theme asset, localization tables and first-launch flow (M5).
- Android status bar/Back/system navigation and safe-area integration, validated on hardware later.
- Real campus/model dimensions, floor origins, POIs and logo supplied by the owner (M6).
- Real Eğitim Sarayı has four floors; the later placeholder prototype uses three. Neither is authored in M0.

## M1 implementation decisions within authorization

- Preserve owner commit 755454e after approved 0da403f. It added an Android build profile
  using the global scene list and normalized the template icon to LFS without changing bytes.
- Preserve the separately saved Android profile compression change outside the feature commit.
  Restore Visible Meta Files after Editor closure changed it to Unity Version Control.
- Reuse the same camera movement component for campus/interior; keep gesture interpretation separate.
- Use a single Bootstrap transition owner, one persistent EventSystem and source-scene retention
  for recoverable load errors. No extra persistent singleton or addressable scene framework.
- Use saved ground-perimeter bars as the selection outline; pressed tint uses property blocks.
  This is a lightweight footprint outline rather than a full building silhouette outline.
- Use fixed-depth perspective layout along camera up, with conservative bounds and endpoint
  gap checks. Scroll starts at the highest floor; no snap, elasticity or remembered overview state.
- Navigation roots stay fixed and visual presentation roots move. Registration transforms are
  present, but NavMesh baking, query isolation and routing remain M2.
- Use temporary bundled TMP Essentials/Liberation Sans (license retained), not Inter or a theme framework.
- Safe-area Canvas layout uses the approved palette and rounded built-in UI sprites. The compact
  floor-selector list can scroll independently; the actual floor overview is entirely 3D.
- No packages were added/upgraded. New assembly references point only to existing UI/TMP/Input packages.
- Test-only offscreen rendering captures actual scenes/UI for review. It is not an application
  rendering mechanism and does not add runtime floor-preview cameras or RenderTextures.

Sources: owner-approved brief (captured in Requirements.md and DevelopmentRoadmap.md),
installed project manifests, and Unity registry package metadata checked on 2026-12-09.

## M2 implementation decisions — 2026-12-09

- M1 commit 567d228 is approved. M2 alone is authorized; M3 remains gated. The owner now
  permanently authorizes pushes of verified milestone commits to configured main. This
  supersedes historical no-push instructions throughout the M0/M1 records.
- Use one unique Unity navigation agent type per floor, all with the same provisional physical
  dimensions. Query filters select that type and Walkable area only. This avoids both global
  query ambiguity and the 32-area ceiling of one-area-per-floor designs. Adding floors does
  not require code changes. Loaded surfaces sharing a type are rejected, including at sample time.
- Navigation roots/surfaces remain fixed siblings of visual presentation. Navigation geometry
  is saved invisible BoxCollider geometry on Ignore Raycast, collected by Children + layer mask.
  It is independent of visible model meshes and POI colliders. Corridors and public halls are
  baked; ordinary rooms are absent. One model unit provisionally represents one metre.
- Radius .25 m, height 1.8 m, climb .2 m, slope 40 degrees, voxel .05 m and snap .45 m are
  provisional. Door approach points sit on the corridor side; actual ordinary-room interiors
  have no fabricated route. Each floor has one classroom with two edited doorway openings.
- Keep native complete NavMesh corner paths with no decorative smoothing. Re-raycasting exact
  boundary corners falsely rejected a complete public-hall path in testing; validate complete
  status, both endpoints, filtered corner samples and configured local bounds instead.
- Explicit stair stop pairs use 8 m / 10 m walking lengths per flight in the two prototype
  stair systems. Elevators connect every configured served-floor pair using fixed-world Y
  distance only. Stair links can be nonadjacent or serve subsets; no implicit level arithmetic.
- Stable node/edge insertion order and strict distance improvements make Dijkstra ties
  deterministic. All valid room exits/entrances participate. Intermediate floors are allowed.
- Cache fixed horizontal paths; recompute dynamic endpoints only on Navigate. Configuration
  signatures include data assets, agent types, fixed transforms, connector enable state,
  endpoints and stair costs. Explicit RoutePlanner.Invalidate supports in-place data rebuilds.
- Main-thread coroutine batches eight native path queries between yields. No background Unity
  API access, runtime baking, NavMeshAgent, OffMeshLink, remote content or new package.
- Route LineRenderers and marker prefab instances are reused under presentation roots. Shader
  UV clipping implements dashes/arrows and optional directional motion without per-dash objects.
  Green circle = start, orange square = destination, blue circle = connector approach. Lines do
  not cross empty overview gaps. Unchanged-floor stair continuation uses an approach marker.
- Minimal physical RoomLocation stable IDs are future directory bindings, not a second search
  database. Display/category strings are temporary authoring fallbacks. Full metadata stays M3.
- RouteStyle and RouteAnimation use namespaced PlayerPrefs keys, ready for M5 settings binding.
  No route/session persists between building visits. No accessibility certification is implied.
- Existing Android compression and Unity Version Control edits are preserved outside M2.
  M0's serialization test is run with committed Visible Meta Files configuration and the
  user's local mode restored afterward; the user override itself is not a new feature regression.

## M2.1 — Camera input units and maintainability (2026-12-10)

- Keep MapCamera and PointerGestures, rather than introducing a second camera framework or package.
  Add yaw to CameraState and orbit the camera about focus; never rotate floor/nav roots.
- Normalize wheel by 120 only for explicit native Windows scroll range. Default normalized input
  previously received a second /120 plus .12 scaling, yielding .001 log-distance per step. Use
  .18 log-distance per normalized step provisionally; pinch remains multiplier 1. No delta-time
  factor belongs in event-based wheel/pinch zoom. Overview scrolling retains its prior calculation.
- Use screen-width-normalized right-drag at 180 degrees/width, touch twist multiplier 1, three-degree
  dead zone, 20-pixel minimum pair span and exponential yaw response 18/second. Hardware feel remains
  a manual verification item. Sort touch IDs and rebase on count/identity changes.
- Frame new floor selections at default yaw 0; do not introduce a per-floor camera cache absent
  from M1/M2. Overview explicitly restores yaw zero. Preserve existing model/nav registration.
- Refactor only identified dense gesture, Dijkstra selection/reconstruction and status-message
  responsibilities. Keep meaningful assemblies and historical authoring tools, rather than a
  general utility framework. Explain coordinate/filter/cache/renderer decisions in place.
- Keep camera tuning on existing scene components with headers/tooltips. Migrate renamed serialized
  fields and copy the old shared pan value to the new touch field once through an Editor migration.
- Maintain CodeGuide.md and ConfigurationGuide.md each milestone; AGENTS.md makes readability,
  practical configuration and presentation readiness permanent requirements. No M3 work authorized.

## M3 decisions · 2026-12-15

Keep inline professor assignments and a campus-readable floor caption on each POI. Authors
must synchronize repeated names and captions. Reuse category assets and a cycling filter,
with All as default and building rows excluded under specific categories. Cache one row per
destination. Use bounded one-edit matching from five characters and no numerical fuzzy guesses.
Show all associated staff for context. Reuse existing loading recovery by keeping IDs local to
the transition coroutine. Inspection is reversible until confirmation. Existing map-only
selection remains available for the hidden second-floor restroom. Color and icon metadata are
editable for future styling. No new packages, registry, server, CSV or manager window.

## M4 · 2026-12-15

Use IMGUI and a small set of Editor files sharing the existing assemblies. Keep the approved
scene shell and strip only new copies after confirmation. Use random prefixed GUIDs for new
identities. Keep inline professors with explicit person IDs rather than migrating runtime assets
to a personnel database. The known fictional M3 assignments were identified explicitly.
CSV uses quoted UTF-8 fields and percent-escaped nested separators. Imported rooms stay pending.
Bake to a new asset so a shared old asset is never overwritten. Leave global agent creation to
Unity's Navigation window. Signed agent IDs may be negative. Use live filtered probes for
walkability. The manager archives removed physical hierarchies and retains detached references'
objects. Validation only inspects loaded physical scenes to preserve unsaved owner work.

## M5 decisions

- Use two static Inter 4.1 TMP atlases from the official release (Regular and SemiBold) with the project's LiberationSans SDF fallback. This bounds atlas growth. Font sources and the SIL Open Font License 1.1 are under Assets/WayGuide/Art/Inter. Original icons use editable uGUI strokes. The text wordmark and colors are provisional.
- Use direct Unity Localization assets and a dedicated translation editor to avoid modifying the owner's Addressables setup. English is the initial and reset language. A separate completion flag distinguishes a confirmed choice from a default.
- Keep existing route keys. A single sensitivity multiplier scales input before camera constraints. Preserve separate overview units. A configurable consecutive-window policy latches the reduced target for the process to avoid oscillation.
- Request visible Android bars with Screen.fullScreen disabled at player startup. The serialized fullscreen default is retained because Unity rewrote it during import. The OS may still impose edge-to-edge behavior. Avoid native overrides.
- Use a category list with pooled result-style buttons, optional icons and a tinted fallback chip. Back closes the list first. A route remains intact across settings and language changes. Endpoint editing still invalidates it.

## M5.1 decisions

Use 96 px transparent Material Symbols Rounded PNGs rasterized from the official 24 px SVG paths. This keeps uGUI independent from a vector package. Use the existing theme and static sliced sprites for radius and elevation. The approved 3D views, Inter assets and frame-rate policy are unchanged.

Use one centered grab strip, one owner pointer and a midpoint snap without flinging. Scroll the inner body when capped. A sheet has no role during casual exploration. The directions pill opens destination mode with a second option to select the start first. Back dismisses a room preview and collapses an expanded sheet before leaving the floor. Search, settings and dialogs fade in with immediate dismissal. The new defaults are design choices for owner review. No commit or push until explicit visual approval.
