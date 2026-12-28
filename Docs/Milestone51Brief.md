# WayGuide — Milestone 5.1: Visual Design and UX Refinement

## 1. Authorization and current project state

The project owner has manually verified that the M5 interface is functional.

However, the current visual design has not been accepted.

The owner's feedback is that the interface:

- Works functionally.
- Has a reasonably organized structure.
- Looks bland and visually unfinished.
- Resembles a prototype using default Unity UI styling.
- Contains too many visible buttons and informational labels.
- Lacks a coherent modern visual identity.
- Obstructs important map content on certain screen sizes.
- Particularly obstructs the ground floor in the all-floor overview because of the bottom navigation panel.

The project owner has approved the following design direction:

- Google Maps-inspired light design.
- Retain the existing burgundy accent, but use it sparingly.
- Draggable and collapsible navigation bottom sheet.
- Preserve the existing 3D model appearance.
- Material Symbols Rounded iconography.
- Fullscreen search when activated.
- Subtle, smooth UI transitions.

You are authorized to implement Milestone 5.1 only.

Do not begin M6.

Read AGENTS.md and all relevant project documentation before implementation.

Inspect the actual M5 implementation and identify its current commit and verification status. Do not assume a commit hash or test count.

Preserve all approved functionality from previous milestones.

Unlike previous milestones, final visual acceptance by the project owner is required before committing and pushing M5.1.

## 2. Primary objective

Redesign the existing WayGuide interface into a polished, modern, map-first mobile application.

This is a visual design and user-experience refinement milestone, not a feature-development milestone.

The application should feel deliberately designed rather than assembled from default Unity UI elements.

The redesign must improve:

- Visual identity.
- Visual hierarchy.
- Interface simplicity.
- Iconography.
- Typography.
- Spacing.
- Contextual interaction.
- Responsive layout.
- Map visibility.
- Navigation panel behavior.
- Search presentation.
- Animation consistency.
- Accessibility and usability.

A successful compilation and passing automated tests are not sufficient evidence of visual quality.

The actual rendered application must be visually inspected.

## 3. Initial visual and technical audit

Before modifying the interface, inspect the existing M5 implementation.

Capture the current interface at representative portrait phone and tablet resolutions.

Inspect:

- Campus interface.
- Building overview.
- Individual floor interface.
- Room selection.
- Navigation endpoint selection.
- Active navigation route.
- Search interface.
- Search results.
- Settings.
- First-launch language selection.
- Loading interface.
- Confirmation dialogs.
- English and Turkish layouts.

Identify:

- Redundant buttons.
- Redundant headings.
- Unnecessary informational text.
- Controls that can use recognizable icons.
- Inconsistent button styling.
- Inconsistent corner radii.
- Inconsistent spacing.
- Excessively large panels.
- Poor visual hierarchy.
- Default Unity UI appearances.
- Weak contrast.
- Clipped or overflowing text.
- Overlapping UI elements.
- UI elements obstructing important map content.
- Controls displayed outside their relevant context.
- Problems caused by different screen aspect ratios.

Pay particular attention to the bottom navigation panel obscuring the ground floor in the all-floor overview.

Record the identified problems in the milestone report.

Preserve unrelated project-owner changes.

Do not modify existing building models, lighting, map materials or physical navigation geometry as part of this redesign.

## 4. Design philosophy

Take inspiration from modern Google Maps mobile interfaces.

Do not copy Google branding, logos or proprietary graphical assets.

Apply the following design principles:

### Map-first

The 3D map is the primary content.

UI should support map interaction rather than dominate the screen.

Avoid permanent dashboard-like panels occupying large portions of the map.

### Progressive disclosure

Only display controls and information relevant to the user's current task.

Reveal additional information when requested or when the application state requires it.

Do not display every navigation option simultaneously.

### Visual hierarchy

Primary actions should be immediately recognizable.

Secondary actions should have less visual weight.

Destructive or consequential actions must remain distinguishable.

Avoid giving every button the same size, color and prominence.

### Simplicity

Remove unnecessary labels, explanatory paragraphs and duplicated information.

Use recognizable icons for common actions.

Keep meaningful text where it improves comprehension.

### Consistency

Use a unified design system throughout the application.

All screens must feel like parts of the same product.

## 5. Visual design system

Retain the existing approved palette:

- Primary accent: #861F41.
- Pressed or dark accent: #60152E.
- Background: #F4F5F7.
- Surface: #FFFFFF.
- Primary text: #202124.
- Secondary text: #70757A.
- Border: #DADCE0.

Use burgundy sparingly.

Appropriate uses include:

- Primary navigation actions.
- Selected states.
- Important destination highlights.
- Active filter indicators.
- Selected settings.
- Important brand details.

Do not make every button burgundy.

Most secondary controls should use neutral surfaces and dark icons.

Use:

- Clean white floating surfaces.
- Subtle elevation.
- Soft shadows.
- Consistent rounded corners.
- Restrained borders.
- Generous but efficient whitespace.
- Clear typography.
- Consistent icon sizes.

Avoid:

- Excessive gradients.
- Heavy shadows.
- Decorative outlines around every element.
- Excessive use of accent colors.
- Default Unity button sprites.
- Unstyled rectangular controls.
- Excessive transparency.
- Visually noisy backgrounds.
- Unnecessary decorative elements.

Retain the existing WayGuide wordmark unless the owner supplies a replacement logo.

## 6. Design tokens and theme architecture

Extend the existing M5 centralized theme system.

Do not introduce a competing theme framework.

Centralize reusable visual values for:

- Surface colors.
- Accent colors.
- Semantic colors.
- Typography.
- Icon sizes.
- Touch-target sizes.
- Spacing.
- Corner radii.
- Borders.
- Shadows.
- Button states.
- Animation durations.

Use a consistent spacing system.

A proposed starting scale is:

- 4 units for very small spacing.
- 8 units for compact spacing.
- 12 units for related elements.
- 16 units for standard padding.
- 24 units for section separation.
- 32 units for larger separation.

Use a consistent family of corner radii rather than arbitrary values for every panel.

Suggested starting values:

- Small controls: 8–12 units.
- Cards and floating panels: 16–20 units.
- Bottom-sheet upper corners: 24–28 units.
- Circular and pill controls: fully rounded.

These values are design starting points, not mandatory raw screen-pixel measurements.

Adapt them to the existing Canvas Scaler configuration and verify the actual rendered result.

The owner must be able to adjust important visual values without editing source code.

Document exact theme asset and Inspector locations.

## 7. Typography

Retain Inter as the primary typeface.

Use the existing licensed font assets where available.

Establish a deliberate typography hierarchy.

Suggested logical sizes:

- Screen titles: 22–24.
- Important contextual headings: 18–20.
- Primary body text: 14–16.
- Button labels: 14–16.
- Secondary information: 12–14.
- Map labels: context-dependent and readable.

Adjust these values to the actual Canvas scaling and device layouts.

Use font weight, spacing and color to communicate hierarchy.

Avoid excessive bold text.

Avoid unnecessary headings above self-explanatory controls.

Do not reduce text to unreadable sizes merely to fit existing layouts.

Ensure English and Turkish text remain readable.

Verify that longer Turkish translations fit their intended controls.

## 8. Material Symbols Rounded iconography

Replace inconsistent, generic or text-heavy controls with Material Symbols Rounded icons where appropriate.

Use official Material Symbols assets under their applicable license.

Include the required license and attribution information in the project.

Do not add an external Unity package solely to obtain icons.

Prefer a curated collection of required icon assets rather than importing an unnecessarily large icon library.

Use a consistent rounded icon style throughout the application.

Appropriate icons include:

- Search.
- Settings.
- Arrow back.
- Close.
- Clear.
- Layers.
- Center or reset map.
- Navigation.
- Location pin.
- Starting point.
- Edit.
- Expand.
- Collapse.
- Stairs.
- Elevator.
- Check.
- Language.
- Visibility.
- Haptic feedback.
- Warning.
- Information where genuinely necessary.

Choose actual symbols appropriate to their function.

Do not use emojis as interface icons.

Avoid mixing unrelated filled, outlined and rounded icon families.

Use consistent optical sizes and stroke appearance.

Ensure icons remain sharp at representative phone and tablet resolutions.

If vector assets require an unapproved Unity dependency, use a suitable existing supported asset format instead.

Do not introduce a new package without approval.

## 9. Icon-only versus text controls

Use icon-only controls when the action is recognizable and unambiguous.

Examples:

- Settings.
- Search.
- Back.
- Close.
- Reset camera.
- Floor overview.
- Edit endpoint.
- Clear input.
- Expand or collapse bottom sheet.

Retain text for actions where icons alone could cause confusion.

Examples:

- Navigate.
- Confirm destination.
- Confirm starting point.
- Exit application.
- Reset settings.
- Important error-recovery actions.

Use icon-and-text combinations for important primary actions where appropriate.

Do not replace every text button with an icon indiscriminately.

Icon-only buttons must have adequate touch targets even when their visible icons are small.

Provide descriptive names and accessibility information where supported by the existing Unity UI architecture.

Use helpful desktop tooltips where practical without cluttering the mobile interface.

## 10. Remove unnecessary interface text

Audit all visible user-facing text.

Remove or consolidate:

- Instructions that merely explain obvious controls.
- Repeated screen titles.
- Repeated building names.
- Repeated floor names.
- Redundant navigation headings.
- Technical status descriptions.
- Developer-oriented information.
- Labels that duplicate recognizable icons.
- Informational paragraphs that are not required for the current task.

Retain:

- Essential navigation instructions.
- Room and building identification.
- Relevant floor information.
- Error and warning messages.
- Confirmation information.
- Required accessibility information.
- Important route status.
- Information necessary to distinguish search results.

Do not remove meaningful functionality or important feedback in the name of minimalism.

The application should communicate through its interface design rather than continuously explaining itself.

## 11. Campus interface redesign

The campus screen must be visually minimal.

Use a modern floating search bar near the top of the usable screen.

The search bar should:

- Have a rounded or pill-shaped surface.
- Use a Material Symbols Rounded search icon.
- Display concise localized placeholder text.
- Open the fullscreen search interface when activated.

Provide settings access through a recognizable icon.

Provide a floating camera-reset control in an appropriate unobtrusive position.

Keep the map as the dominant visual content.

Do not permanently display a large navigation panel on campus.

Do not display unnecessary instructions telling users to select a building.

Preserve:

- Campus panning.
- Pinch and mouse-wheel zoom.
- Existing camera inclination.
- Existing camera bounds.
- Building labels.
- Building selection.
- Unsupported-building feedback.
- Supported-building entry.
- Camera restoration after returning from a building.

Do not add campus camera rotation.

Use contextual feedback rather than permanent instructional panels.

## 12. All-floor overview redesign

The all-floor view must prioritize the actual separated 3D floors.

Use a compact floating header containing only relevant controls, such as:

- Back action.
- Building identification.
- Current overview context where useful.
- Search access.
- Settings access where appropriate.

Avoid displaying unnecessary floor information that is already communicated by floor labels.

The overview must retain:

- Actual 3D floor models.
- Highest floor at the top.
- Ground floor at the bottom.
- Free vertical scrolling.
- Floor selection.
- Floor labels.
- Existing route visualization.
- Existing floor separation behavior.

Do not replace the overview with cards, thumbnails, screenshots or a conventional floor list.

The navigation bottom sheet must not permanently obstruct any floor.

When inspecting an existing route, use a compact collapsed route summary by default.

Users must be able to inspect every floor, including the ground floor, at all supported portrait aspect ratios.

## 13. Individual-floor interface redesign

Use a minimal floating header.

Provide relevant access to:

- Back or overview navigation.
- Building and current floor identification.
- Search.
- Settings where appropriate.

Use a compact vertical floor selector positioned along an appropriate screen edge.

The selector should:

- Support arbitrary floor counts.
- Clearly indicate the selected floor.
- Use concise floor labels.
- Provide access to the all-floor overview.
- Remain usable without obstructing important controls.
- Adapt if the available vertical space becomes insufficient.

Do not hardcode the prototype's three floors.

Preserve the existing four-floor integration readiness.

Keep navigation controls contextual.

Preserve:

- Mouse and touch panning.
- Mouse-wheel and pinch zoom.
- Right-drag rotation.
- Two-finger twist rotation.
- Simultaneous pinch and twist.
- Room selection.
- Manual origin placement.
- Marker dragging.
- Floor switching.
- Route rendering.

Do not modify the existing 3D model appearance.

## 14. Contextual navigation interface

Replace the current permanently expanded navigation control collection with a contextual interface.

The interface must reflect the actual navigation session state.

### Browsing

When no navigation interaction is active:

- Keep the map visually clear.
- Do not display a large empty navigation panel.
- Do not show irrelevant endpoint controls.

### Room inspection

When a room is selected:

- Display its name.
- Display its code and floor where relevant.
- Display useful professor or category information when applicable.
- Provide a clear action to use it as a destination.
- Provide a close or dismiss action.

Avoid displaying unnecessary metadata.

### Navigation setup

When the user is preparing a route:

- Display starting point.
- Display destination.
- Provide concise endpoint editing controls.
- Display stairs or elevator options only when relevant.
- Display the primary Navigate action when appropriate.

Do not display controls that cannot currently be used.

### Origin placement

During manual origin placement:

- Prioritize the map.
- Collapse or minimize obstructive panels.
- Display only essential placement guidance.
- Provide accessible confirmation and cancellation controls.

The user must be able to place and drag the origin marker without interference from unrelated interface elements.

### Route available

When a route is successfully calculated:

- Display a compact route summary.
- Allow the user to expand the bottom sheet for additional controls.
- Preserve access to endpoint editing and route clearing.
- Keep the route and floor models visible.

### Route unavailable

Display a concise localized error and an appropriate recovery action.

Do not expose technical routing diagnostics to ordinary users.

Preserve all existing navigation session rules.

Do not introduce automatic navigation calculation.

The separate Navigate action remains mandatory.

## 15. Draggable and collapsible bottom sheet

Implement a reusable modern bottom-sheet component using saved editable Unity UI objects.

The bottom sheet must support:

- A hidden or dismissed state where appropriate.
- A compact collapsed state.
- An expanded state.
- Smooth transitions between states.
- Dragging using a visible handle.
- Touch interaction.
- Mouse interaction for Editor testing.
- Explicit expand and collapse controls where useful.

The bottom sheet should use:

- A white or neutral surface.
- Rounded upper corners.
- Subtle elevation.
- A small centered drag handle.
- Consistent internal spacing.

### Behavior

The bottom sheet must respond to navigation context.

Examples:

- No large sheet while casually browsing.
- Compact room information when inspecting a room.
- Expanded endpoint controls while preparing navigation.
- Collapsed route summary while inspecting a calculated route.

The owner must be able to configure relevant sheet heights and transition behavior.

Do not use a fixed expanded height that assumes a particular phone resolution.

Calculate available height from the current safe area and content requirements.

Use content scrolling if necessary.

### Gesture handling

Dragging the sheet must not pan, zoom or rotate the map.

Scrolling sheet content must not scroll the floor overview.

Touch ownership must remain consistent throughout a gesture.

Handle interactions involving:

- Dragging the sheet handle.
- Scrolling content inside the sheet.
- Pressing buttons.
- Interrupted gestures.
- Finger cancellation.
- Application pause.
- Scene transitions.
- Opening other overlays.

Prefer a straightforward, reliable implementation.

Avoid unnecessarily complex gesture physics.

### Snap behavior

Use predictable snap states.

A released sheet should settle into the appropriate collapsed or expanded state based on its position and, where useful, drag velocity.

Avoid excessive bouncing or spring effects.

A small configurable drag threshold is acceptable.

Preserve ordinary map gestures outside the sheet.

## 16. Critical requirement: UI-aware map content area

The existing issue where the bottom navigation panel obscures the ground floor must be fixed architecturally.

Do not solve this by manually moving a panel or floor by a fixed number of pixels.

Implement a shared concept of the usable map content area.

This area must account for:

- Current screen dimensions.
- Screen.safeArea.
- Top floating controls.
- Header height.
- Bottom-sheet height.
- Bottom-sheet state.
- Relevant side controls.
- Portrait aspect ratio.
- Changes in visible interface content.

Calculate occupied UI regions from actual layout information where practical.

Avoid relying entirely on hardcoded screen-space offsets.

### All-floor overview

Integrate the usable map area with the existing projected floor layout and scroll bounds.

The overview must:

- Keep floor models accessible.
- Account for the visible top and bottom interface boundaries.
- Allow the ground floor to be fully inspected.
- Allow the highest floor to be fully inspected.
- Preserve non-overlapping projected floor bounds.
- Preserve free vertical scrolling.
- Preserve the approved floor ordering.

If all floors cannot fit simultaneously, scrolling is acceptable and expected.

However, no floor may remain permanently inaccessible behind a panel.

Do not shrink the entire building to an unreadably small size simply to fit every floor on screen.

### Individual-floor view

Account for occupied UI space when performing relevant camera framing or reset operations.

Preserve user-controlled camera movement.

Do not continuously reposition the camera while the user is inspecting a floor.

Do not introduce automatic route framing.

The user must remain able to inspect and select rooms near screen edges.

### Campus view

Ensure default campus framing and camera reset account for important floating controls.

Do not unnecessarily reduce the usable map area because of small floating buttons.

### Coordinate correctness

Preserve:

- Existing raycast selection.
- Screen-to-world conversion.
- Cursor-centered zoom.
- Pinch midpoint behavior.
- Origin placement.
- Marker dragging.
- Floor-local route rendering.
- Fixed navigation coordinate systems.

If changing camera viewport behavior, verify that all coordinate conversion and gesture calculations remain correct.

Do not alter baked NavMesh coordinates to solve a UI layout problem.

### Dynamic changes

When the bottom sheet expands or collapses, update the relevant usable map area and overview bounds.

Avoid abrupt camera jumps.

Preserve the user's current map context wherever possible.

During sheet animation, use an efficient layout-update strategy.

Do not introduce expensive scene-wide recalculation every frame.

Document the actual implementation and coordinate-space relationships.

## 17. Fullscreen search redesign

Replace the existing search presentation with a dedicated fullscreen search interface.

Opening search must preserve the underlying map and navigation context.

Do not load a new building scene solely to display search.

Use a saved editable Canvas screen or reusable prefab.

The search interface should contain:

- A clear back action.
- A prominent search input.
- A search icon where appropriate.
- A clear-query icon.
- Compact category filtering.
- A scrollable result list.

Use a clean light background.

Do not display unnecessary map controls while fullscreen search is active.

### Search results

Design result rows with clear visual hierarchy.

Use:

- Category icon.
- Primary room or building name.
- Secondary room code, floor and building information.
- Relevant professor information.
- Subtle category colors where appropriate.

Avoid excessive borders or oversized individual result cards.

Use whitespace and subtle separators to distinguish results.

Maintain readable and sufficiently large touch targets.

Do not duplicate the same information in multiple lines unnecessarily.

### Search states

Support:

- Empty query.
- Active query.
- Matching results.
- No results.
- Category filtering.
- Result inspection.
- Result confirmation.

Keep empty and no-results states concise.

Do not add search history, favorites or suggested destinations.

Preserve the existing search engine, ranking, bilingual matching and room-code safeguards.

### Category filters

Use a compact and discoverable filter interface.

Horizontally scrollable filter chips or an appropriate compact selector are acceptable.

Use configured category definitions.

Clearly indicate the selected filter.

Do not create a large permanent filter panel.

### Keyboard behavior

Focus the search input appropriately when entering fullscreen search.

Ensure the Android keyboard does not obscure the active input or essential actions.

Keep relevant search results accessible.

Preserve correct back behavior when the keyboard is visible.

Do not introduce a custom software keyboard.

### Closing search

Closing search must restore the previous map context.

Do not reset:

- Camera position.
- Camera rotation.
- Current floor.
- Confirmed endpoints.
- Calculated route.

Selecting a result must continue to follow the approved confirmation and cross-scene destination-transfer behavior.

## 18. Settings interface refinement

Redesign the existing settings interface using the same visual language.

Use a clean fullscreen settings screen.

Group related preferences into understandable sections.

Prefer familiar mobile settings patterns:

- Simple setting rows.
- Clearly labeled toggles.
- Selected-value indicators.
- Compact sliders.
- Consistent icons where useful.
- Clear section separation.

Avoid placing every setting inside an unnecessarily large individual card.

Avoid excessive descriptive paragraphs.

Retain all existing approved settings functionality.

Preserve preference persistence and immediate application behavior.

Do not introduce new settings solely to fill the screen.

## 19. Dialogs and contextual feedback

Apply consistent styling to:

- Exit confirmation.
- Settings reset confirmation.
- Destination confirmation.
- Unsupported-building feedback.
- Navigation errors.
- Loading failures.

Use concise headings and messages.

Clearly distinguish primary and secondary actions.

Avoid displaying technical diagnostics to ordinary users.

Use contextual messages or unobtrusive temporary feedback for minor events where appropriate.

Do not introduce modal dialogs for trivial interactions.

Important decisions must still require the appropriate existing confirmation.

## 20. First-launch and loading interfaces

Apply the same visual identity to the existing first-launch language selection.

Keep the screen simple.

Retain:

- English option.
- Türkçe option.
- Explicit confirmation.
- Existing preference persistence.

Do not introduce additional onboarding steps.

Refine the loading interface to use the same typography, surfaces and visual hierarchy.

Do not fabricate loading progress.

Preserve existing scene transitions and failure recovery.

## 21. UI animation and motion

Use subtle, smooth transitions.

Appropriate animation targets include:

- Bottom-sheet expansion and collapse.
- Fullscreen search opening and closing.
- Settings opening and closing.
- Dialog appearance.
- Button press feedback.
- Selected-state changes.
- Contextual information appearance.

Use restrained easing and short durations.

Suggested starting values:

- Button feedback: approximately 80–120 ms.
- Small contextual transitions: approximately 150–220 ms.
- Bottom-sheet and fullscreen transitions: approximately 200–300 ms.

Adjust these values based on actual rendered behavior.

Animations should feel responsive rather than decorative.

Avoid:

- Excessive bounce.
- Long transition delays.
- Overshooting panels.
- Unnecessary scale animations.
- Repeated attention-grabbing effects.
- Animations that block input longer than necessary.

Use existing Unity capabilities.

Do not add an animation or tweening package.

Use appropriate unscaled timing for UI transitions where necessary.

Preserve the existing asynchronous scene-loading architecture.

## 22. Responsive layout and accessibility

Design for portrait phones and tablets.

Verify at minimum:

- 720 × 1280.
- 1080 × 1920.
- 1080 × 2340.
- 1080 × 2400.
- 1200 × 1600 portrait tablet.

Also test representative simulated safe-area insets.

The layout must not depend on one specific reference resolution.

Use appropriate:

- Anchors.
- Layout groups.
- Content sizing.
- Safe-area containers.
- Flexible spacing.
- Scrollable content.

Ensure controls do not overlap one another.

Ensure text does not clip.

Ensure controls do not extend outside usable screen bounds.

Maintain sufficiently large touch targets.

Aim for touch areas equivalent to approximately 48 dp where practical, rather than assuming 48 raw screen pixels.

Small visible icons may be centered inside larger invisible interaction areas.

Maintain readable text contrast.

Do not use color alone to communicate critical selected, disabled or error states.

Avoid covering important map content with permanent UI.

## 23. Preserve existing functionality

This milestone must not break or unnecessarily rewrite existing systems.

Preserve:

- Campus exploration.
- Building selection.
- Additive scene transitions.
- Floor overview.
- Floor selection.
- Camera panning.
- Camera zoom.
- Individual-floor rotation.
- Manual origin placement.
- Origin marker dragging.
- Known-room origin selection.
- Destination selection.
- Endpoint confirmation.
- Route invalidation.
- Dijkstra routing.
- Per-floor NavMesh isolation.
- Multiple room entrances.
- Staircase and elevator connections.
- Route styles.
- Directional animation.
- Bilingual search.
- Directory metadata.
- Settings persistence.
- English and Turkish localization.
- Haptic feedback.
- Label visibility.
- Camera sensitivity settings.
- Frame-rate management.
- Android back behavior.
- Exit confirmation.
- Building Manager compatibility.

Preserve all stable identifiers.

Preserve existing building models and navigation geometry.

Do not add new navigation features.

Do not modify route costs or routing algorithms as part of the redesign.

## 24. Unity authoring requirements

All static interface objects must remain saved and editable in Unity.

Use the existing uGUI and TextMeshPro architecture.

Do not generate entire static screens or interface hierarchies at runtime.

Dynamic content may continue to instantiate saved editable prefabs.

Reuse and refine existing prefabs where practical.

Create reusable UI components for repeated visual patterns.

Examples:

- Floating icon button.
- Primary pill button.
- Search bar.
- Search result row.
- Settings row.
- Bottom-sheet container.
- Confirmation dialog.
- Contextual information card.
- Floor-selector entry.

Do not create a separate prefab for every trivial visual variation.

Use centralized theme configuration and appropriate prefab variants where useful.

Preserve serialized references and asset GUIDs when possible.

The project owner must be able to:

- Move UI elements.
- Change colors.
- Change icons.
- Modify text.
- Adjust spacing.
- Adjust panel dimensions.
- Adjust animation durations.
- Modify bottom-sheet configuration.

These operations must not require rewriting application logic.

## 25. Code organization and maintainability

Follow the permanent M2.1 development standards.

Keep the implementation understandable for the owner's university presentation.

Maintain clear responsibilities between:

- Theme configuration.
- UI presentation.
- Navigation session state.
- Bottom-sheet interaction.
- Map content-area calculation.
- Responsive layout.
- Search presentation.
- UI animation.
- Existing camera and input systems.

Do not place all redesign functionality inside one oversized UI manager.

Do not introduce an unnecessary generic UI framework.

Use descriptive class and method names.

Add useful comments explaining:

- Bottom-sheet state transitions.
- Drag and scroll ownership.
- UI-aware map area calculation.
- Safe-area conversion.
- Camera framing integration.
- Contextual visibility rules.
- Fullscreen search lifecycle.
- Animation behavior.
- Layout update timing.

Expose relevant configuration through clearly organized Inspector fields.

Update CodeGuide.md and ConfigurationGuide.md to explain the actual implementation.

## 26. Performance requirements

The redesign must remain suitable for mobile devices.

Avoid:

- Continuous theme application.
- Unnecessary Canvas rebuilds.
- Excessive layout recalculation.
- Repeated scene-wide searches.
- Runtime creation of unnecessary textures.
- Excessive transparent fullscreen layers.
- Expensive blur effects.
- Excessive shadows.
- Per-frame object allocation.
- Unnecessary material instantiation.
- Repeated creation of search result objects.

Preserve existing search result pooling.

Use lightweight visual assets.

Avoid using real-time blur behind floating panels.

Subtle sprite-based or similarly inexpensive elevation effects are acceptable.

Ensure bottom-sheet animation does not repeatedly trigger expensive navigation or geometry operations.

Do not modify the existing 60-to-30 FPS fallback policy unless a specific regression requires correction.

## 27. Automated testing

Determine the actual current M5 automated test baseline.

Preserve and rerun all existing tests.

Add appropriate tests for the redesign.

### EditMode coverage

Test:

- Usable map area calculations.
- Safe-area handling.
- Collapsed bottom-sheet occupied height.
- Expanded bottom-sheet occupied height.
- Different portrait aspect ratios.
- Invalid or extreme layout inputs.
- Bottom-sheet snap-state decisions.
- Contextual visibility rules.
- Theme configuration validity.
- Icon and prefab references where practical.

### PlayMode coverage

Test:

- Bottom-sheet expansion and collapse.
- Bottom-sheet dragging.
- Map input blocked during sheet dragging.
- Content scrolling not affecting the map.
- Existing map gestures outside the sheet.
- Contextual navigation controls.
- Ground-floor accessibility in the overview.
- Highest-floor accessibility.
- Updated overview scroll bounds.
- Floor selection after layout changes.
- Room selection after layout changes.
- Manual origin placement.
- Marker dragging.
- Camera rotation.
- Route visualization.
- Fullscreen search opening and closing.
- Camera-state preservation after search.
- Navigation-state preservation after search.
- Settings opening and closing.
- English and Turkish layout behavior.
- Back navigation.
- Existing scene transitions.
- Existing navigation functionality.

Use representative phone and tablet dimensions where practical.

Do not weaken existing tests merely because the UI hierarchy has changed.

If tests require legitimate updates to reference the redesigned interface, preserve their original behavioral assertions and explain the changes.

Automated tests must verify functionality, not pretend to measure visual attractiveness.

## 28. Mandatory visual verification

Visual verification is a primary deliverable of M5.1.

Capture actual Unity-rendered application screenshots.

Do not provide conceptual mockups as evidence of implemented functionality.

Do not rely exclusively on batch-mode compilation.

Inspect the actual rendered screenshots before reporting completion.

### Required captures

Provide screenshots of:

1. Campus interface.
2. All-floor overview with no active navigation.
3. All-floor overview with a collapsed route sheet.
4. All-floor overview with an expanded navigation sheet.
5. Ground floor fully accessible in the overview.
6. Individual-floor browsing.
7. Room inspection.
8. Navigation endpoint selection.
9. Manual origin placement.
10. Active route with collapsed bottom sheet.
11. Active route with expanded bottom sheet.
12. Fullscreen search.
13. Search results.
14. Category filtering.
15. Settings.
16. Turkish interface.
17. First-launch language selection.
18. Exit confirmation.

Capture representative phone and tablet layouts.

At minimum, demonstrate a short portrait phone, a tall portrait phone and a portrait tablet.

### Before-and-after comparison

Provide side-by-side comparisons of the previous and redesigned:

- Campus interface.
- All-floor overview.
- Individual-floor interface.
- Navigation controls.
- Search interface.

Use equivalent application states and comparable screen dimensions.

### Visual inspection checklist

Inspect for:

- Modern visual appearance.
- Consistent typography.
- Consistent iconography.
- Appropriate visual hierarchy.
- Restrained accent-color usage.
- Clean floating surfaces.
- Consistent corner radii.
- Consistent spacing.
- Adequate whitespace.
- Absence of redundant controls.
- Absence of unnecessary text.
- No overlapping interface elements.
- No clipped text.
- No permanently obstructed floors.
- No inaccessible controls.
- Readable English and Turkish text.
- Appropriate map visibility.

If the result still resembles a default Unity prototype, continue refining it before presenting it for acceptance.

Do not claim visual acceptance on behalf of the project owner.

## 29. Android verification

Preserve the existing Android configuration.

If the installed Android build environment is functional, produce an updated development APK after successful implementation and automated verification.

Do not commit APK files.

Report the exact output path.

If a build cannot be produced, report the actual blocker.

Provide a physical-device verification checklist covering:

- Touch-target sizes.
- Bottom-sheet dragging.
- Bottom-sheet content scrolling.
- Map gesture isolation.
- Fullscreen search.
- Software keyboard behavior.
- Floor accessibility.
- Safe-area behavior.
- Turkish text.
- UI animation responsiveness.
- Frame-rate behavior.

Distinguish physical Android testing from simulated Editor testing.

Do not claim physical-device verification unless it actually occurred.

## 30. Explicitly excluded from M5.1

Do not implement:

- New navigation algorithms.
- New route types.
- New search algorithms.
- New positioning systems.
- New building models.
- Changes to existing 3D map appearance.
- New map materials or lighting.
- Route smoothing.
- Live location tracking.
- Travel-time estimates.
- Search history.
- Favorites.
- Accounts.
- Cloud services.
- Dark mode.
- Additional languages.
- New third-party Unity packages.
- Complete real-building integration.
- Final release signing.
- App store publication.

Do not begin M6.

## 31. Acceptance criteria

M5.1 is ready for owner acceptance only when:

- The interface has a coherent modern visual identity.
- The approved Google Maps-inspired design principles are evident.
- Burgundy is used selectively.
- Material Symbols Rounded icons are implemented consistently.
- Recognizable icon-only controls replace unnecessary text buttons.
- Essential text remains readable.
- Redundant information is removed.
- The campus interface is minimal.
- The all-floor overview prioritizes floor visibility.
- The individual-floor interface prioritizes map interaction.
- Navigation controls are contextual.
- The bottom sheet is draggable and collapsible.
- Bottom-sheet gestures do not affect the map.
- Fullscreen search works.
- Search preserves the previous map context.
- Settings follow the same visual language.
- Animations are subtle and responsive.
- Existing 3D models retain their appearance.
- Static UI remains saved and editable.
- Phone and tablet layouts remain usable.
- English and Turkish layouts remain usable.
- UI elements do not overlap one another.
- The ground floor can be fully inspected.
- The highest floor can be fully inspected.
- Bottom-sheet expansion does not permanently obstruct map content.
- Existing camera and navigation functionality remains intact.
- Existing automated tests pass.
- New relevant automated tests pass.
- Actual rendered screenshots have been produced and inspected.
- Known limitations are reported transparently.

Final aesthetic approval must come from the project owner.

## 32. Documentation

Update relevant project documentation:

- AGENTS.md, where permanent UI design standards require clarification.
- Architecture.md.
- TechnicalDecisions.md.
- DevelopmentRoadmap.md.
- DevelopmentLog.md.
- Testing.md.
- CodeGuide.md.
- ConfigurationGuide.md.

Create or update a dedicated document:

`Docs/UIDesignGuide.md`

The guide must document:

- Visual design philosophy.
- Approved color palette.
- Accent-color usage.
- Typography hierarchy.
- Material Symbols Rounded icon usage.
- Icon licensing.
- Spacing system.
- Corner-radius system.
- Reusable component styles.
- Floating control placement.
- Bottom-sheet behavior.
- Contextual visibility rules.
- Fullscreen search behavior.
- Responsive layout rules.
- UI-aware map content area.
- Safe-area handling.
- Animation durations.
- Visual acceptance criteria.
- Exact configuration locations.

The guide must reflect the actual implemented design.

Do not document proposed functionality as completed functionality.

## 33. Git workflow and visual approval gate

This milestone has a special approval requirement.

After implementation:

1. Complete compilation.
2. Run automated tests.
3. Produce visual verification captures.
4. Inspect the rendered results.
5. Present the implementation report and screenshots.
6. Wait for explicit project-owner visual approval.

Do not create or push the final M5.1 milestone commit before visual approval.

Preserve the completed working changes locally while awaiting approval.

Do not discard the redesign.

Do not modify unrelated project-owner changes.

After explicit approval, use the commit summary:

`feat: refine mobile UI and map-first user experience (M5.1)`

Write a concise, accurate commit description based on the actual implementation.

Describe:

- Visual design refinement.
- Material Symbols Rounded iconography.
- Contextual navigation controls.
- Draggable bottom sheet.
- Fullscreen search.
- Responsive map framing.
- Actual automated verification results.

Stage only relevant milestone changes.

Include required icon and font licenses.

Exclude generated logs, temporary captures, APK files, build artifacts and credentials.

Push the approved milestone commit to main.

Verify the remote commit hash.

Do not force-push or rewrite published history.

## 34. Required completion report

Provide a structured report containing:

1. Actual M5 baseline commit and test count.
2. Initial visual audit findings.
3. Implemented visual design changes.
4. Important scripts, scenes, prefabs and assets modified.
5. Theme and design-token configuration.
6. Typography improvements.
7. Material Symbols Rounded implementation and licensing.
8. Removed redundant buttons and text.
9. Campus interface changes.
10. All-floor overview changes.
11. Individual-floor interface changes.
12. Contextual navigation behavior.
13. Bottom-sheet implementation.
14. Drag and scroll gesture handling.
15. UI-aware map content-area implementation.
16. Explanation of how ground-floor obstruction was resolved.
17. Fullscreen search implementation.
18. Settings interface improvements.
19. Animation configuration.
20. Responsive layout and safe-area verification.
21. Exact Inspector and asset locations for visual configuration.
22. Compilation results.
23. Existing and new automated test results.
24. Before-and-after screenshots.
25. Phone and tablet visual verification captures.
26. Android APK build result.
27. Physical-device verification status.
28. Manual verification instructions.
29. Documentation locations.
30. Known limitations, warnings and blockers.
31. Decisions made without explicit project-owner guidance.
32. Current Git status.
33. Final milestone status.

The expected status after successful implementation is:

**M5.1 — Implemented and verified, awaiting owner visual acceptance.**

Do not claim final visual approval.

Do not commit or push the final milestone until explicitly authorized.

Do not begin M6.

Begin by inspecting the actual M5 implementation and capturing its current visual appearance before making changes.