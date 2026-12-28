## 7. Development roadmap

Record the following approved roadmap:

### M0 — Project foundation

Project configuration, approved packages, folders, assemblies, initial scenes, permanent instructions, Git configuration and documentation.

### M1 — Campus and building interaction

Placeholder campus with one supported and one unsupported building, camera controls, building selection, scene transitions, three-floor 3D overview and individual floor interaction.

### M2 — Navigation system

Per-floor NavMesh, connector graph, multiple staircases, elevator support, shortest-path calculation, origin and destination selection, route rendering and navigation-session behavior.

### M3 — Directory and search

Building directory assets, POIs, professor information, ranked fuzzy search, campus-wide search and destination selection.

### M4 — Editor integration tools

Building Manager, Scene view placement, collider utilities, connector management, CSV import/export and validation.

### M5 — UI, settings and localization

Canvas interface refinement, centralized theme, Inter font, English and Turkish localization, persistent preferences and optional first-launch language selection.

### M6 — Integration and testing

Integrate actual campus and building models, configure real POIs, bake NavMeshes, run automated tests, test Android and profile performance.

### M7 — Submission preparation

Final bug fixes, documentation, architecture diagrams, APK preparation and presentation support.

The prototype should eventually include:

- One supported placeholder building.
- One unsupported placeholder building.
- Three placeholder floors.
- Five POIs per floor.
- Fifteen POIs total.
- Diverse room categories.
- Two staircases.
- One elevator.

These placeholder assets and systems are not part of Milestone 0.

Target a functional prototype by December 10, feature freeze by December 12 and submission preparation on December 13.

Treat these dates as development targets, not permission to skip verification or architectural requirements.


Current authorization: M5.1 only. M5 baseline is 6db86fe.
M1 implements campus/building exploration, not navigation or a complete POI directory.
M2.1 refines camera rotation, wheel zoom, code readability and documentation. M3 implements offline directory search. M4 adds the Building Manager and authoring tools. M5 adds mobile layout, settings, localization and automatic frame-rate fallback. M5.1 refines the mobile interface and map visibility. Wait for explicit owner visual approval before committing or pushing M5.1. M6 requires separate approval. Successfully verified milestone commits are now authorized to push to configured main without force or history rewrites.
