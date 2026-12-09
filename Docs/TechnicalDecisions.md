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
- Local milestone commit after successful verification; never push automatically.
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

- Final minimum Android API, release identifier, signing/keystore and release build settings.
- Exact per-floor NavMesh query isolation strategy and coordinate registration tooling (must be proven in M2).
- Physical connector costs, snapping tolerances, camera limits/sensitivities and floor overview spacing.
- Frame-rate fallback thresholds/hysteresis; physical Honor X8a profiling and tablet/device validation.
- Inter import/Turkish glyph coverage, theme asset, localization tables and first-launch flow (M5).
- Android status bar/Back/system navigation and safe-area integration, validated on hardware later.
- Real campus/model dimensions, floor origins, POIs and logo supplied by the owner (M6).
- Real Eğitim Sarayı has four floors; the later placeholder prototype uses three. Neither is authored in M0.

Sources: owner-approved brief (captured in Requirements.md and DevelopmentRoadmap.md),
installed project manifests, and Unity registry package metadata checked on 2026-12-09.
