# Eğitim Sarayı integration checklist

[Full tutorial](RealBuildingIntegrationTutorial.md) · [Building Manager](BuildingManagerGuide.md)

**Tools → WayGuide → Building Manager** outside Play Mode. Save scenes and project after each checkpoint. Refresh after external edits. Play only from Bootstrap. Keep the prototype, Building.unity, existing .meta files and owner settings backed up.

## Pilot

- [ ] **1 · Import** — Inspect Art/Models/Egitim Sarayi/Ground Floor/Floor 0.fbx. Metric, shared XY datum, each walking surface at Blender Z=0. Rotation and scale applied. Test a known length, a doorway and a stair landmark in Unity. No automatic colliders.
- [ ] **2 · Register** — Building → Create definition → record generated ID. Enter English and Turkish. Create associated directory. Blank Scene Path and empty directory → Create empty scene from approved shell → EgitimSarayiReal.unity. Check Supported. Enable scene in Build Profiles.
- [ ] Back up Campus. Duplicate the existing representation, clear copied Definition, remove old list entry and disable old hierarchy. Campus binding → Register binding. One active representation.
- [ ] **3 · Present** — Floors → New floor name → New level → Add floor. Record ID. Assign FBX / prefab. Measure framing. Register model and label hits on WayGuideSelection. Test model, label and selected button.
- [ ] **4 · Bake** — Public slabs only below FixedNavigationSpace/EditableNavigationGeometry. Non-trigger Ignore Raycast boxes. Window → AI → Navigation → Agents. Unique type per level. Children, Physics Colliders, only Ignore Raycast, Walkable. Check bounds. Bake selected floor → save → Validate floor.
- [ ] **5 · Select** — Rooms & POIs → Category → Create POI · click in Scene or Create POI at local position. Names, code, Searchable, Label Anchor, Create box, Place entrance in Scene on public side. Validate POI → Activate after validation.
- [ ] **6 · Route** — Repeat for second room. Confirm known and manual starts. Navigate both directions. Check every door, wall and ordinary room exclusion.

## Repeat and connect

| Level / Display Name | Generated floorId | Fixed Y in m | Model + hits | Unique agent + bake | Rooms + stops |
|---|---|---|---|---|---|
| 0 Ground floor | | 0 | ☐ | ☐ | ☐ |
| 1 First floor | | | ☐ | ☐ | ☐ |
| 2 Second floor | | | ☐ | ☐ | ☐ |
| 3 Third floor | | | ☐ | ☐ | ☐ |

- [ ] Keep Presentation at local zero. Use cumulative measured Y on fixed roots. Unit scales. Sync floor captions and labels.
- [ ] **7 · Stairs** — Connectors → New staircase. Available. Add current floor stop per landing. Add stair link · enter measured length. Positive metres, zero-based stop indices. Validate network.
- [ ] **8 · Two levels** — Ground ↔ first complete in both directions. Check markers and actual landings.
- [ ] **9 · Four levels** — Repeat up to third. One connector per stair system, adjacent links 0↔1, 1↔2, 2↔3 if inserted in that order. Test all six pairs and alternative stairs. No elevator.
- [ ] **10 · Directory** — Export CSV backup → Sheets plain text → preserve 13 headers, IDs, UTF-8 and booleans. Preview CSV → review → Apply preview → re-export IDs immediately. Move pending bindings, add hits and doors, validate and activate. Test Turkish, English, aliases, codes and professor searches.
- [ ] **11 · Campus** — Replace temporary visuals. Refit labels, outline, tint, colliders and camera bounds. Disable old hits. Verify supported entry, unsupported message, room confirmation and return.
- [ ] Validation → Validate building and Validate all definitions and open scenes. Review warnings, close other buildings and retest. Check highest and ground caption at both sheet states, phone and tablet. Test selector after search and settings.
- [ ] **12 · Android** — File → Build Profiles → Android™. Bootstrap first, Campus and real scene enabled. Verify IL2CPP ARM64, Development Build, APK. Build to Builds/Android/WayGuide-ES-pilot.apk. Install on Honor X8a. Test offline first launch, gestures, keyboard, Back, haptics, safe areas and actual routes. Profile loading, memory and frame times separately. Record results before sign-off.
