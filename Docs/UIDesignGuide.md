# WayGuide mobile interface · M5.1

## Visual language

Start from the map. Campus offers search, settings and a camera reset. Inside a building, the header identifies the building and adds the floor only in individual mode. The directions pill opens destination selection. Tapping a room while browsing opens inspection without assigning an endpoint. Keep a single prominent action for the next consequential step. Common actions have icons, while confirmation, clearing and navigation retain labels.

The provisional palette in **Assets/WayGuide/Mobile/Theme.asset** uses #861F41 for primary actions and selection, #60152E when pressed, #F4F5F7 for the background, #FFFFFF surfaces, #202124 text, #70757A secondary elements and #DADCE0 separators. Tint #F9EAF0 supports chips. The dark shadow at 16% opacity is a sliced image. Avoid gradients, heavy borders and runtime blurs. The WayGuide wordmark is text. The 3D models and materials remain independent of UI styling.

## Authoring

- Open Bootstrap, Campus or Building_Prototype under Assets/WayGuide/Scenes. All screens are saved uGUI objects. Move them using Rect Transform and edit Theme Binding > Role, Shape, Key and Theme. Use Preview theme on that component. A disabled binding leaves the authored style alone. Inspect the result in Play Mode starting from Bootstrap.
- Inter Regular and SemiBold use the existing atlases and OFL license under Assets/WayGuide/Art/Inter. Heading 40, body 28, control 27 and small 24 are Canvas reference units. The secondary floor line uses 82% of the header label. Preserve Turkish glyphs. Use WayGuide > Interface translations to edit bilingual keys. Never localize stable IDs.
- The 720 × 1120 Expand scaler uses approximately two reference units per logical unit on a 360-wide phone. Use a spacing progression of 8, 16, 24, 32, 48 and 64 units. Padding 16, Gap 8 and List Inset 24 live on the theme. Keep touch areas around 88–100 units when space permits. The actual density varies by device. Verify on hardware.
- Small, card, sheet and pill radii are 18, 36, 48 and 56 units. The Theme Binding uses the border on Mobile/Round.png and pixels-per-unit scaling. Mobile/Elevation.png is a precomputed soft edge. A flat lower backing keeps the sheet flush with the bottom. Position floating controls and their shadow siblings together.
- Material Symbols Rounded come from [Google's icon repository](https://github.com/google/material-design-icons/tree/master/symbols/web). Assets/WayGuide/Art/SymbolsRounded contains white transparent 96 px rasterizations of selected 24 px paths, LICENSE.txt (Apache 2.0) and NOTICE.txt. Change Image > Source Image on the child graphic. Standard Icon uses Icon Size 42, Standard Target uses Touch Size 88. Larger and optically adjusted symbols keep their own Rect Transform. Descriptive GameObject names aid editing. Full native screen reader behavior is unverified.
- SearchResult and FloorSelectorEntry in Assets/WayGuide/Prefabs/UI are reused for dynamic rows. Keep Badge, Tint, Label, Details and chevron_right on the search row. Its optional category image takes priority. The selected filter has a checkmark. The active floor uses weight and color. The saved Settings controls show either values or Switch Indicator knobs.

## Layout and interaction

CampusUI/SafeArea and BuildingUI/SafeArea hold FloatingHeader and sibling actions. Keep header and panel anchored to the top and bottom respectively. Campus search opens the full Directory. Building search inherits the active origin or destination context. A ScrollRect owns the results. The TMP field uses the native keyboard and reserves bottom overlap on Android. Back dismisses a filter first, then search. Opening or closing search does not commit a result.

BuildingUI/SafeArea has Bottom Sheet, Navigation Sheet and Map Content Area. NavigationPanel contains DragHandle, ExpandOrCollapse, Status, Detail and Body/Actions with Endpoints, Room and Placement. The sheet hides during browsing. Room inspection shows category and people plus a destination action. Setup exposes endpoints and relevant connector controls. Placement reserves an action strip for cancellation and confirmation. A successful route collapses to a summary. Expand to edit or clear. The original Navigate action remains explicit. Back dismisses inspection or collapses the sheet before leaving the underlying context.

Bottom Sheet defaults to 152 units collapsed, plus 112 units during placement. Navigation Sheet body heights are 250 for room inspection, 222 for placement and 272 for endpoints. The expanded sheet is capped at 42% of available safe height and the body scrolls. A drag on the handle follows one pointer in local Canvas units and snaps at half travel. The scroll view owns dragging inside its body. The map input classifier rejects UI-started gestures through release. Focus loss and overlay entry cancel handle ownership. The shared unscaled timings are 100 ms for buttons, 200 ms for overlay entry and 240 ms for sheet snaps. Dismissal restores input immediately.

Safe Area converts Screen.safeArea to normalized anchors. Map Content Area subtracts the measured header, visible sheet or overview action, side rail and Clearance 16 in scaled units. The camera viewport remains full size. OverviewLayout inverts projected corner heights to derive scroll limits, using cached camera-space corners throughout the sheet transition. Pinned ends follow the moving boundary. An intermediate scroll position is clamped only when necessary. The presentation roots remain separate from fixed NavMesh coordinates. Individual framing uses available space when entering a floor or changing aspect. Manual camera exploration remains under user control. The compact rail lives under IndividualFloorControls with Floor Rail > Gap 16 and a scrolling viewport.

## Review criteria

Inspect the actual PlayMode renders at 720 × 1280, 1080 × 1920, 1080 × 2340, 1080 × 2400 and 1200 × 1600. Verify the highest and lowest floors, visible captions, English and Turkish wrapping, target spacing, selected states, modal input capture and explicit route confirmation. Compare the five baseline pairs in Logs/M51/index.html. Device checks and the owner's visual decision are separate from automated verification.

## Final M5.1 review

The query stays visible during confirmation. The tinted category icon accompanies a plain heading with a separate code and category line. Location and faculty names follow the divider. Missing rows collapse before Confirm. Building-only previews use the localized indoor availability line. Results follow the category filter directly without a total. The individual floor starts centered within the space left of the rail. The overview keeps the existing minimum spacing and projected endpoint constraints.

On first entry and after rebuilding, check that exactly one floor button has the primary background and bold white text. Its stable floor ID must match the displayed floor even if the caption or list order changes.
