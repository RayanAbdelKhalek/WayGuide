# WayGuide — Milestone 5: UI, Settings and Localization

## 1. Authorization and project state

The project owner has authorized proceeding to Milestone 5.

Approved M4 baseline:

`46b65450f90312315c272e781e4a3c18e5489c40`

Previous verification:

- 59 EditMode tests passed.
- 29 PlayMode tests passed.
- 88 total passing automated tests.
- All previous automated tests preserved.
- Four-floor staircase-only navigation verified.
- No C# compiler warnings or errors.
- Successfully pushed to main.

You are authorized to implement Milestone 5 only.

Do not begin M6 without explicit project-owner approval.

Read AGENTS.md and all relevant project documentation before implementation.

Follow the permanent code readability, commenting, configuration discoverability, documentation and Git workflow requirements introduced in M2.1.

Preserve all approved functionality from M0 through M4.

## 2. Milestone objectives

Transform the existing functional prototype into a coherent, presentable mobile application.

Implement:

- Consistent visual identity.
- Centralized editable theme configuration.
- Inter typography.
- Improved campus interface.
- Improved building and floor interfaces.
- Improved navigation controls.
- Improved search interface.
- Fullscreen settings interface.
- Persistent user preferences.
- English and Turkish localization.
- First-launch language selection.
- Haptic feedback.
- Room and building label visibility settings.
- User-adjustable camera sensitivity.
- Persistent route appearance settings.
- Android safe-area handling.
- Automatic sustained-performance fallback from 60 FPS to 30 FPS.
- Application exit confirmation.

Do not redesign the underlying navigation architecture.

## 3. Initial inspection

Before implementation:

- Verify the repository state and approved M4 commit.
- Inspect Bootstrap, Campus and Building_Prototype scenes.
- Inspect existing Canvas hierarchies.
- Inspect reusable UI prefabs.
- Inspect existing TextMeshPro font assets.
- Inspect existing search interfaces.
- Inspect navigation session controls.
- Inspect room and building labels.
- Inspect camera configuration and sensitivity settings.
- Inspect existing route appearance persistence.
- Inspect input blocking and gesture handling.
- Inspect scene transitions and loading interfaces.
- Inspect existing safe-area behavior.
- Inspect installed Unity Localization capabilities.
- Inspect current Android player settings.
- Inspect existing automated tests.
- Identify duplicated UI styling and user-facing strings.

Preserve unrelated project-owner changes, including:

- Android compression settings.
- Existing build-settings modifications.
- Addressables configuration changes.
- Intentional camera configuration changes.
- Any imported building models or other owner-created assets.

Do not overwrite unrelated changes to obtain a clean working tree.

Do not introduce new Unity packages.

Unity Localization is already approved and installed. Use its existing supported dependencies without introducing an independent Addressables-based application architecture.

## 4. Visual identity

Implement the approved provisional NEU-inspired light theme.

Use these default colors:

- Primary: #861F41.
- Primary dark: #60152E.
- Background: #F4F5F7.
- Surface: #FFFFFF.
- Primary text: #202124.
- Secondary text: #70757A.
- Border: #DADCE0.

Additional semantic colors may be introduced for:

- Success.
- Warning.
- Error.
- Disabled controls.
- Selected controls.
- Navigation status.

Choose accessible, visually consistent defaults.

Document any additional colors and implementation decisions.

Do not claim official university branding approval.

Do not use the official university logo unless an approved asset has been supplied by the project owner.

Use a simple WayGuide text wordmark until the owner supplies a final logo.

## 5. Centralized theme configuration

Implement a centralized editable theme asset using ScriptableObject or the existing equivalent architecture.

The owner must be able to modify the application's visual appearance without manually editing every individual button or panel.

Support centralized configuration of:

- Primary and secondary colors.
- Background and surface colors.
- Text colors.
- Border colors.
- Semantic status colors.
- Disabled-state appearance.
- Selected-state appearance.
- Typography references.
- Common text sizes.
- Common spacing values.
- Reusable corner-radius styles where practical.
- Shared button and panel appearance.

Use straightforward reusable theme-binding components where appropriate.

Do not introduce a complicated CSS-like styling framework.

Theme application must preserve saved editable UI objects.

The owner must remain able to inspect and modify individual Canvas objects and prefabs.

Provide an Editor preview or explicit theme-application workflow where practical.

Avoid continuously applying theme values every frame.

Document how to change the theme and how to override individual elements intentionally.

## 6. Typography

Use Inter as the primary application font.

Use an appropriately licensed official Inter font distribution.

Include the required font license in the project.

Verify that the font assets support English and Turkish characters, including:

- Ç and ç.
- Ğ and ğ.
- İ and ı.
- Ö and ö.
- Ş and ş.
- Ü and ü.

Configure suitable TextMeshPro font assets and fallbacks.

Use appropriate regular, medium, semibold and bold weights where practical.

Avoid importing unnecessary font variants.

Define a consistent hierarchy for:

- Application title.
- Screen headings.
- Section headings.
- Body text.
- Secondary information.
- Button labels.
- Search results.
- Map labels.
- Status messages.

Ensure readable text sizes on portrait phones and tablets.

Do not solve layout problems by making important text excessively small.

If the Inter font cannot be obtained or verified, preserve the existing working font configuration and report the blocker.

## 7. General UI architecture

Continue using Unity Canvas, uGUI and TextMeshPro.

All static interface objects must exist as saved, editable scene objects or prefabs.

Do not generate static screens, panels, buttons or labels entirely from runtime scripts.

Dynamic content may instantiate saved editable prefabs, including:

- Search results.
- Floor-selector entries.
- Category options.
- Contextual messages.
- Other genuinely data-dependent elements.

Reuse existing components and prefabs wherever practical.

Preserve serialized references and asset GUIDs when restructuring existing UI.

Avoid duplicating complete screens across scenes unnecessarily.

Use consistent:

- Margins.
- Padding.
- Alignment.
- Button heights.
- Icon sizes.
- Rounded panel appearance.
- Visual hierarchy.
- Interaction feedback.

Use Canvas Scaler configuration appropriate for portrait phones and tablets.

Preserve existing mouse and touch compatibility.

## 8. Campus interface

Improve the campus exploration interface while preserving the approved interaction model.

Provide a clear interface containing:

- WayGuide wordmark or application title.
- Campus search access.
- Settings access.
- Camera reset control.
- Contextual building information where appropriate.
- Unsupported-building feedback.

Keep the campus map as the primary visual element.

Building labels must remain readable and appropriately positioned.

Preserve:

- One-finger and mouse panning.
- Pinch and mouse-wheel zoom.
- Existing camera inclination.
- Existing camera bounds.
- Existing selection feedback.
- Supported building entry.
- Unsupported building behavior.
- Camera state restoration after returning from a building.

Do not introduce campus camera rotation.

Do not require an additional confirmation step for ordinary supported building selection unless already required by the approved search workflow.

## 9. Building interface

Improve the building exploration interface.

Provide:

- Clear building identification.
- Current floor identification.
- Back or campus-return control.
- Search access.
- Settings access.
- Floor overview access.
- Contextual navigation controls.
- Existing floor-selector functionality.

Preserve the actual three-dimensional floor overview.

Do not replace it with screenshots, cards, RenderTextures or a conventional floor list.

The overview must retain:

- Highest floor at the top.
- Non-overlapping projected floor bounds.
- Free vertical scrolling.
- Floor selection.
- Floor labels.
- Route-related information.

Do not display ordinary room labels in overview mode.

## 10. Individual floor interface

Improve the individual floor presentation and controls.

Preserve:

- Existing perspective camera.
- One-finger and mouse panning.
- Pinch and mouse-wheel zoom.
- Right-drag horizontal rotation.
- Two-finger twist rotation.
- Simultaneous pinch and twist.
- Direct floor switching.
- Overview access.
- Room selection.
- Manual origin placement.
- Marker dragging.
- Route visualization.

Keep navigation controls accessible without excessively obstructing the floor model.

The floor selector must support arbitrary configured floor counts.

Do not hardcode the prototype's three floors.

Use clear selected-floor feedback.

Ensure the actual four-floor building can use the same interface without requiring a redesign.

## 11. Navigation interface

Improve the presentation of the existing navigation session.

Clearly distinguish:

- No origin selected.
- Pending origin selection.
- Confirmed origin.
- No destination selected.
- Pending destination selection.
- Confirmed destination.
- Ready to navigate.
- Calculating route.
- Route available.
- Route unavailable.
- Elevator fallback to stairs.

Provide understandable controls for:

- Selecting an origin.
- Searching for a known-room origin.
- Confirming or cancelling an origin.
- Selecting a destination.
- Confirming or cancelling a destination.
- Choosing stairs or elevator where available.
- Starting navigation.
- Changing either endpoint.
- Clearing an existing route or session where appropriate.

Preserve all approved M2 and M3 navigation behavior.

Changing an endpoint must invalidate an outdated route.

Changing the destination must preserve the confirmed origin.

Changing the origin must preserve the confirmed destination.

The separate Navigate action remains mandatory.

Do not automatically calculate routes when selecting endpoints.

Do not introduce live location tracking, distance estimates, travel-time estimates, written turn-by-turn directions or alternative routes.

### Contextual presentation

Avoid displaying every navigation control simultaneously when it is irrelevant.

Use a straightforward contextual panel or equivalent presentation.

The interface must make it clear what the user needs to do next.

Do not hide important navigation status information behind unnecessary menus.

## 12. Search interface

Improve the existing M3 search interface without replacing its search engine.

Provide consistent styling for:

- Search input.
- Search icon.
- Clear-query action.
- Close or return action.
- Search results.
- Category filters.
- Result confirmation.
- Empty-query state.
- No-results state.
- Unsupported-building feedback.

Replace the provisional cycling category control with a more discoverable selection interface, such as a compact dropdown or horizontally scrollable filter options.

Use editable category definitions rather than hardcoded category names.

Display configured category colors and icons where available.

Provide a suitable fallback when a category has no icon.

Maintain sufficient result information to distinguish:

- Room names.
- Room codes.
- Buildings.
- Floors.
- Categories.
- Professor associations.

Preserve:

- Live search.
- Ranked results.
- English and Turkish matching.
- Strict room-code handling.
- Explicit result confirmation.
- Campus-wide search.
- Building-specific search.
- Origin and destination search purposes.
- Cross-scene destination transfer.

Do not introduce search history or favorites.

## 13. Icons and reusable UI assets

Use a consistent icon style throughout the application.

Prefer simple, readable icons appropriate for mobile interfaces.

Required icons may include:

- Search.
- Settings.
- Back.
- Close.
- Confirm.
- Clear.
- Reset camera.
- Floor overview.
- Origin.
- Destination.
- Stairs.
- Elevator.
- Navigation.
- Language.
- Haptic feedback.

Use original simple assets or appropriately licensed assets.

Do not add a new icon package without approval.

Document third-party asset licenses where applicable.

Icons must be saved as editable project assets or appropriate reusable UI elements.

Do not use emojis as substitutes for essential application controls.

Provide text labels or accessible descriptions where an icon's meaning may be ambiguous.

## 14. Interaction feedback

Implement consistent visual feedback for:

- Normal controls.
- Pressed controls.
- Selected controls.
- Disabled controls.
- Focused text fields.
- Toggle states.
- Invalid input.
- Successful confirmation.
- Warnings and errors.

Preserve existing map selection outlines and press feedback.

Use subtle transitions where they improve clarity.

Avoid excessive animations, unnecessary delays or decorative effects that interfere with navigation.

UI animations must not block interaction longer than necessary.

Maintain the approved asynchronous building transition behavior.

## 15. Loading and transition interface

Improve the existing persistent loading Canvas.

Use the centralized theme.

Display clear localized loading information.

Preserve:

- Campus zoom transition.
- Fade transition.
- Asynchronous scene loading.
- Interaction locking.
- Failure recovery.
- Campus camera restoration.
- Single active camera behavior.

Do not fabricate loading progress percentages.

If accurate progress is unavailable, use an appropriate indeterminate loading indicator.

Do not introduce transition cancellation where it conflicts with the approved architecture.

## 16. Persistent settings architecture

Implement a centralized application settings service compatible with the existing Bootstrap lifecycle.

The settings service must remain available across additive scene transitions.

Store user preferences locally.

Use PlayerPrefs or another straightforward existing approved local persistence mechanism.

Do not introduce a database or cloud synchronization.

Support:

- Application language.
- Haptic feedback enabled state.
- Building-label visibility.
- Room-label visibility.
- Camera sensitivity preference.
- Route appearance.
- Directional route animation preference.

Performance-management preferences may be exposed where appropriate without allowing the user to accidentally disable essential mobile performance safeguards.

Preserve existing route appearance settings and their stored values.

Migrate existing PlayerPrefs keys where necessary.

Do not create competing settings systems that independently store the same preference.

Use descriptive centralized persistence keys.

Validate loaded values and recover safely from invalid or missing preferences.

Provide sensible defaults.

Apply setting changes immediately where practical.

Ensure newly loaded scenes receive the current settings.

Avoid requiring application restarts for ordinary setting changes.

## 17. Settings interface

Implement a saved editable fullscreen settings interface.

It must be accessible from campus and building views.

Organize settings into clear sections.

### General

- Application language.
- Haptic feedback.

### Map

- Building-label visibility.
- Room-label visibility.

### Controls

- Camera sensitivity.

### Navigation

- Route appearance.
- Directional animation.

### Performance

- Current automatic performance behavior.
- Relevant user-facing performance information where useful.

Provide a clear return action.

Opening settings must preserve:

- Current building.
- Current floor.
- Camera state.
- Confirmed navigation endpoints.
- Calculated route.
- Search context where practical.

Settings must block underlying map interaction.

Closing settings must restore the previous application context.

Provide a reset-to-defaults action with explicit confirmation.

Resetting preferences must not delete directory assets, building data or other project content.

## 18. Camera sensitivity settings

Expose a simple user-facing camera sensitivity control.

Use a slider or clearly labeled sensitivity options.

The setting should affect appropriate camera interactions while preserving the separately configured developer-level sensitivities.

Treat the user preference as a multiplier or equivalent adjustment rather than overwriting the Inspector configuration.

Preserve independent technical configuration for:

- Campus and individual-floor cameras.
- Mouse panning.
- Touch panning.
- Mouse-wheel zoom.
- Pinch zoom.
- Mouse rotation.
- Touch rotation.
- Overview scrolling.

Do not reintroduce the previously corrected mouse-wheel normalization problem.

Maintain frame-rate-independent input behavior.

Choose a practical bounded adjustment range.

Provide immediate feedback when changing sensitivity.

Document the exact relationship between the user preference and developer-configured sensitivity values.

## 19. Label visibility

Implement persistent visibility preferences for:

- Campus building labels.
- Individual-floor room labels.

Changes must apply immediately where relevant.

Apply saved preferences when entering a new scene.

Hiding labels must not disable:

- Physical selection colliders.
- Room selection.
- Building selection.
- Navigation entrances.
- Route markers.
- Navigation bindings.
- Label anchor transforms required by existing functionality.

Preserve floor overview labels.

Do not hide important route continuation information when ordinary room labels are disabled.

Avoid repeating the previous issue where disabling complete label objects interfered with geometry-related functionality.

## 20. Route appearance settings

Integrate the existing route appearance controls into the centralized settings architecture.

Support the approved styles:

- Solid.
- Dashed.
- Directional arrows.

Support optional directional animation.

Preserve existing route materials and rendering architecture.

Do not recreate the navigation route planner.

Changing route appearance must update existing visible routes without recalculating the route.

Preserve floor-local route rendering.

Preserve route continuation markers.

Avoid generating a separate GameObject for every dash or arrow.

Retain developer-level configuration for route width, offset, colors and animation behavior.

## 21. Haptic feedback

Implement a small centralized haptic feedback service.

Respect the persistent user preference.

Use supported Unity or Android functionality without adding a third-party package.

Provide restrained feedback for meaningful interactions, such as:

- Confirming an endpoint.
- Selecting an important destination.
- Completing a navigation-related action.

Avoid vibration on every ordinary UI interaction.

Do not trigger haptics continuously during dragging, scrolling, pinching or rotation.

Ensure unsupported platforms fail safely without exceptions.

Desktop Editor behavior may be a no-op.

Document the implementation and platform limitations.

If Android-specific vibration permissions or platform APIs are required, inspect and configure them appropriately.

Do not claim physical haptic behavior has been verified without device testing.

## 22. Localization architecture

Use the existing approved Unity Localization package.

Implement English and Turkish locales.

English remains the default application language.

Use editable localization tables for user-facing application strings.

Do not scatter hardcoded translated strings throughout unrelated scripts.

Use meaningful localization keys.

Localize all relevant application-facing text, including:

- Screen titles.
- Buttons.
- Settings.
- Navigation instructions.
- Search controls.
- Search states.
- Confirmation dialogs.
- Loading messages.
- Unsupported-building feedback.
- Error messages.
- Route status.
- Floor labels where appropriate.
- Category names.
- Exit confirmation.
- First-launch language selection.

Use natural Turkish translations.

Avoid literal translations that are technically correct but confusing in a navigation application.

Do not translate internal identifiers, room codes, filenames, debug logs or developer-only Editor tooling unless necessary.

The Building Manager may remain in English.

## 23. Directory metadata localization

Integrate the existing bilingual building, room and category metadata with the selected application language.

Use English or Turkish display names where available.

Provide a clear fallback order when a translation is missing.

Preserve original professor names.

Preserve room codes exactly.

Do not translate or modify stable identifiers.

Use the authoritative floor definitions and existing caption synchronization architecture.

The search engine must continue searching English and Turkish names, aliases and relevant metadata regardless of the selected display language.

Changing the application language must not restrict the searchable dataset.

Avoid creating separate physical POI bindings for each language.

## 24. Dynamic localized messages

Ensure runtime-generated messages support localization correctly.

Use localized templates with appropriate placeholders for:

- Building names.
- Floor names.
- Room names.
- Room codes.
- Navigation status.
- Search results.
- Error details.

Do not construct Turkish sentences by concatenating independently translated English fragments.

Use complete localized message templates where grammar requires it.

Preserve readable fallback behavior if a localization key is missing.

Missing translations must be detectable during development.

Do not expose raw localization keys to ordinary application users.

## 25. First-launch language selection

Implement a simple one-time language selection screen.

On the first application launch:

- Display English and Türkçe options.
- Allow the user to select a language.
- Require explicit confirmation.
- Save the selected language.
- Mark initial language selection as completed.
- Continue into the normal application flow.

On subsequent launches, load the saved language without repeating the initial screen.

The user must remain able to change language from Settings.

Use saved editable Canvas objects.

Integrate with the Bootstrap lifecycle without introducing unnecessary scenes or duplicate persistent services.

Ensure the interface remains understandable before a language has been selected.

Do not add an account system, registration process or onboarding tutorial.

## 26. Language switching

Changing the language from Settings must update the application interface without requiring a restart.

Ensure:

- Persistent UI updates.
- Currently loaded scene UI updates.
- Newly loaded scenes use the selected language.
- Search result display names update appropriately.
- Existing navigation status updates.
- Settings labels update.
- Relevant category and floor labels update.

Preserve current navigation endpoints and route.

Do not reload building scenes solely to change language.

Avoid resetting camera state.

Verify longer Turkish text does not overflow important controls.

## 27. Android safe areas and portrait layouts

Inspect and improve the existing safe-area implementation.

Support:

- Portrait phones.
- Portrait tablets.
- Display cutouts.
- Rounded display corners.
- Android status-bar insets where applicable.
- Android navigation-bar insets where applicable.
- Different portrait aspect ratios.

Preserve the approved portrait orientation.

Ensure important controls remain inside usable screen bounds.

Use responsive anchors and layout groups where appropriate.

Avoid relying on a single fixed reference resolution.

The 3D map should remain visible behind floating interface elements.

Fullscreen screens such as Settings and first-launch language selection must respect safe areas.

Test representative portrait layouts, including:

- 9:16.
- 9:19.5.
- 9:20.
- 3:4 portrait tablet.

Distinguish simulated layouts from actual physical-device verification.

## 28. Android status and navigation bars

Preserve the approved preference for showing the Android status bar where practical.

Respect platform behavior for system navigation controls.

Do not attempt to force unsupported system UI behavior.

Inspect Unity's existing Android fullscreen configuration.

Use the simplest reliable approach compatible with the current Unity version.

Avoid unnecessary native Android modifications.

If reliable status-bar visibility requires additional native implementation or conflicts with existing player behavior, document the limitation rather than introducing a risky workaround.

## 29. Mobile keyboard behavior

Improve search usability when the Android software keyboard is visible.

Ensure the user can:

- Read the active search query.
- Edit the query.
- Access relevant search results.
- Dismiss the keyboard.
- Close the search interface.
- Confirm a selected result.

Prevent underlying map gestures while interacting with the keyboard or search interface.

Use supported Unity and TextMeshPro input-field behavior.

Do not introduce a custom software keyboard.

Test simulated or Editor behavior where possible.

Physical Android keyboard verification remains required before final release.

## 30. Back navigation and exit confirmation

Implement consistent application back behavior.

Support Android back input using the existing Input System architecture.

Use Escape as an appropriate desktop testing equivalent where compatible with existing controls.

Back behavior must respect the current context.

For example:

- Close an active confirmation dialog.
- Close Settings.
- Close search.
- Cancel pending endpoint selection where appropriate.
- Return from an individual floor to the overview.
- Return from the building overview to campus.
- Request application exit from campus.

Do not unexpectedly discard a confirmed route when closing an ordinary overlay.

Returning to campus must preserve the approved navigation-session cleanup behavior.

At campus level, display a localized exit confirmation dialog.

Provide:

- Cancel.
- Exit.

Only quit after explicit confirmation.

Ensure Editor testing does not accidentally close the Unity Editor.

Document the back-action priority and any platform limitations.

## 31. Automatic frame-rate management

Implement the approved automatic sustained-performance fallback.

The application should target 60 FPS by default.

When the device cannot sustain acceptable performance for a meaningful period, automatically reduce the target to 30 FPS.

Do not trigger fallback because of a single slow frame.

Use a lightweight frame-time sampling approach.

Account for:

- Initial scene loading.
- Asynchronous transitions.
- Temporary loading spikes.
- Application pause and resume.
- Startup initialization.
- Short-lived performance interruptions.

Do not measure ordinary loading transitions as sustained gameplay performance.

Expose developer-configurable values for:

- Normal target frame rate.
- Fallback target frame rate.
- Sampling interval or window.
- Performance threshold.
- Required duration before fallback.
- Startup or transition grace period.

Use a simple stable policy.

Do not continuously oscillate between 30 and 60 FPS.

A conservative fallback that remains active for the current application session is acceptable.

If automatic recovery to 60 FPS is implemented, use meaningful hysteresis and cooldown periods and document the behavior.

Do not introduce adaptive resolution, dynamic render-quality systems or complex thermal management without approval.

Use the existing URP configuration.

Do not modify unrelated Android compression settings.

## 32. Performance-management verification

Separate frame-rate decision logic from Unity-specific frame sampling where practical.

Make the decision logic testable using deterministic synthetic frame-time samples.

Verify:

- Stable performance retains the 60 FPS target.
- Brief slow frames do not trigger fallback.
- Sustained insufficient performance triggers 30 FPS.
- Loading spikes are excluded appropriately.
- Pause and resume do not produce invalid samples.
- The system does not oscillate rapidly.
- Invalid configuration values are handled safely.

Do not claim that the application achieves 60 FPS on the Honor X8a without measuring actual physical-device performance.

A target frame rate is not proof of achieved frame rate.

## 33. UI and runtime performance

Keep the interface suitable for mobile devices.

Avoid:

- Unnecessary Canvas rebuilds.
- Continuous theme application.
- Per-frame localization lookups.
- Repeated scene-wide object searches.
- Excessive transparent fullscreen layers.
- Unnecessary runtime texture generation.
- Excessive UI animations.
- Repeated material instantiation.
- Unnecessary layout rebuilding.
- Excessive temporary allocations.

Preserve existing search result pooling.

Reuse existing route renderers and markers.

Keep settings updates event-driven where practical.

Do not introduce a complex UI framework.

Measure relevant performance where practical and distinguish Editor results from physical-device measurements.

## 34. Code maintainability

Follow all permanent M2.1 development standards.

Organize new functionality by clear responsibilities.

Maintain understandable separation between:

- Theme configuration.
- Theme application.
- Persistent preferences.
- Settings UI.
- Localization.
- First-launch flow.
- Haptic feedback.
- Back navigation.
- Frame-rate management.
- Existing exploration and navigation controllers.

Do not introduce unnecessary generic frameworks or service abstractions.

Do not place all settings, localization and performance logic into one oversized manager.

Use descriptive names and focused methods.

Add useful comments explaining:

- Settings persistence and migration.
- Scene lifecycle integration.
- Theme application.
- Localization initialization.
- Bilingual metadata fallback.
- Input blocking.
- Back-action priority.
- Safe-area coordinate handling.
- Camera sensitivity multiplication.
- Frame-time sampling.
- Performance fallback thresholds.
- Platform-specific behavior.

The implementation must remain understandable to the project owner for university presentation and future modification.

Expose frequently adjusted values through clear Inspector fields or configuration assets.

## 35. Automated testing

Preserve and rerun all 88 existing M0 through M4 automated tests.

Add appropriate EditMode and PlayMode coverage.

### EditMode tests

Cover:

- Theme configuration validity.
- Default settings.
- Settings persistence.
- Invalid saved-value recovery.
- Existing route preference migration.
- Camera sensitivity bounds.
- Language preference persistence.
- First-launch completion persistence.
- Localization key completeness.
- English and Turkish locale availability.
- Bilingual metadata fallback.
- Safe-area calculations.
- Back-action priority where testable.
- Frame-rate fallback decision logic.
- Loading grace periods.
- Sustained low-performance detection.
- Brief frame-spike rejection.
- Stable fallback behavior.

### PlayMode tests

Cover:

- First-launch language selection.
- Subsequent launch preference restoration.
- Opening and closing Settings.
- Settings blocking underlying map input.
- Immediate label visibility updates.
- Label visibility preserving physical selection.
- Camera sensitivity updates.
- Route appearance updates without route recalculation.
- Language switching.
- Current navigation session preservation during language switching.
- Search behavior remaining bilingual.
- Settings persistence across scene transitions.
- Correct localized loading and status messages.
- Back navigation from overlays.
- Exit confirmation cancellation.
- Existing campus exploration.
- Existing building exploration.
- Existing floor rotation.
- Existing search.
- Existing multi-floor navigation.
- Existing Building Manager compatibility.

Use deterministic fixtures.

Isolate and restore PlayerPrefs and localization state during tests.

Do not modify the project owner's actual preferences as a side effect of testing.

Do not weaken, remove or skip existing tests merely to obtain passing results.

Report actual test counts and failures transparently.

## 36. Visual verification

Provide actual Unity-rendered verification captures where practical.

Include:

- First-launch language selection.
- Campus view.
- Building overview.
- Individual floor view.
- Active navigation route.
- Search results.
- Category filtering.
- Destination confirmation.
- Origin-selection workflow.
- Settings screen.
- Turkish interface.
- Exit confirmation.
- Loading interface.

Verify representative portrait phone and tablet aspect ratios.

Inspect captures for:

- Overlapping controls.
- Clipped text.
- Inconsistent spacing.
- Unreadable labels.
- Incorrect localization.
- Missing icons.
- Unsafe screen-edge placement.
- Excessive map obstruction.
- Inconsistent visual appearance.

Do not claim visual verification solely because the application compiled.

If captures cannot be produced, report the limitation explicitly.

## 37. Android smoke-test build

Physical Android verification has remained outstanding since earlier milestones.

After successful implementation and automated verification, attempt a development APK build if the installed Unity Android environment supports it.

Use the existing Android configuration.

Preserve:

- Application identifier.
- Portrait orientation.
- Approved rendering pipeline.
- Owner-selected compression settings.
- Existing intentional build configuration.

Do not change signing credentials.

Do not create a final release signing configuration.

Do not commit APK files or generated build artifacts.

If an APK is successfully built, report:

- Exact local output path.
- Build type.
- APK size.
- Build duration where available.
- Warnings.
- Installation instructions.

Provide a practical Honor X8a smoke-test procedure covering:

- Application startup.
- First-launch language selection.
- Offline operation.
- Campus gestures.
- Building entry.
- Floor switching.
- Pinch and twist rotation.
- Search keyboard behavior.
- English and Turkish switching.
- Route calculation.
- Settings persistence.
- Haptic feedback.
- Android back behavior.
- Frame-rate behavior.
- Safe-area and system-bar behavior.

If Android building is blocked by missing SDK components, Gradle issues, licensing or another environment limitation, report the exact blocker.

Do not claim device verification unless a physical device was actually tested.

## 38. Explicitly excluded from M5

Do not implement:

- Complete real-building integration.
- Final campus terrain or building models.
- Automatic indoor positioning.
- GPS navigation.
- Bluetooth positioning.
- Live user tracking.
- Alternative route suggestions.
- Route smoothing.
- Written turn-by-turn instructions.
- Travel-time estimates.
- Search history.
- Favorites.
- Accounts.
- Cloud synchronization.
- Online services.
- Dark mode.
- Additional application languages.
- Final release signing.
- App store publication.
- New third-party dependencies.

Do not begin M6.

## 39. Acceptance criteria

M5 is complete only when:

- The application has a consistent visual identity.
- The approved color palette is implemented.
- Theme configuration is centralized and editable.
- Inter typography is implemented or a specific font blocker is documented.
- English and Turkish characters display correctly.
- Static UI remains saved and editable.
- Campus UI is improved.
- Building and individual-floor UI are improved.
- Navigation controls are understandable.
- Search UI is improved.
- Category colors and icons are displayed where configured.
- Settings are accessible from campus and buildings.
- User preferences persist across application launches.
- Existing route preferences remain functional.
- Camera sensitivity is user-adjustable.
- Developer-level camera configuration remains accessible.
- Room and building labels can be independently hidden.
- Haptic feedback respects user preferences.
- English and Turkish localization works.
- First-launch language selection works.
- Language changes preserve navigation state.
- Search remains bilingual regardless of selected language.
- Portrait phone and tablet layouts remain usable.
- Safe-area handling is functional.
- Back navigation is consistent.
- Exit confirmation works.
- Automatic 60-to-30 FPS fallback logic is functional.
- Existing navigation and search behavior remains intact.
- Existing Building Manager functionality remains intact.
- All existing and new automated tests pass.
- No unapproved packages or later milestone functionality are introduced.
- Actual Android build results or blockers are documented.

Physical Android verification must be reported separately from automated milestone verification.

Do not claim that untested physical-device behavior has been verified.

## 40. Documentation

Update relevant existing documentation:

- AGENTS.md, where permanent instructions require clarification.
- Architecture.md.
- TechnicalDecisions.md.
- DevelopmentRoadmap.md.
- DevelopmentLog.md.
- Testing.md.
- IntegrationGuide.md.
- CodeGuide.md.
- ConfigurationGuide.md.
- BuildingManagerGuide.md, if affected by metadata localization.

Document:

- Theme architecture.
- Theme asset location.
- Typography and font licensing.
- UI prefab organization.
- Settings architecture.
- Preference keys and defaults.
- Preference migration.
- Localization tables.
- Adding or modifying translations.
- Bilingual metadata fallback.
- First-launch behavior.
- Camera sensitivity configuration.
- Haptic feedback.
- Safe-area implementation.
- Back-navigation priority.
- Frame-rate fallback policy.
- Exact performance configuration values.
- Android build procedure.
- Actual automated verification results.
- Known limitations.
- Decisions made without explicit project-owner guidance.

CodeGuide.md must explain the new systems in straightforward language suitable for the owner's university presentation.

ConfigurationGuide.md must identify exact scene objects, asset locations, component names and Inspector field names.

Keep documentation synchronized with the actual implementation.

## 41. Git commit and push

Follow the previously approved automatic Git workflow.

Use the commit summary:

`feat: polish mobile UI and add settings and localization (M5)`

Write a concise and accurate commit description based on the actual completed implementation.

Use approximately two to four sentences or short paragraphs.

Describe:

- Visual theme and interface improvements.
- Persistent settings and bilingual localization.
- Mobile interaction and performance management.
- Actual automated verification results.

Do not claim successful Android builds or physical-device testing unless they occurred.

Stage only relevant milestone changes.

Preserve unrelated project-owner modifications.

Exclude APK files, generated logs, temporary captures, build artifacts and credentials.

Include required third-party asset licenses.

Push the successfully verified milestone commit to main.

Do not force-push or rewrite published history.

Verify that the remote commit hash matches the intended local commit.

If pushing fails, preserve the local commit and report the failure.

## 42. Required completion report

Provide a structured completion report containing:

1. Initial inspection findings.
2. Implemented functionality.
3. Important scripts, scenes, prefabs and assets created or modified.
4. Theme architecture and exact theme asset location.
5. Typography implementation and license information.
6. Campus interface improvements.
7. Building and floor interface improvements.
8. Navigation interface improvements.
9. Search interface improvements.
10. Settings architecture.
11. Persistent preference defaults and migration.
12. Camera sensitivity behavior and configuration.
13. Label visibility behavior.
14. Route appearance integration.
15. Haptic feedback implementation.
16. Localization architecture.
17. English and Turkish translation coverage.
18. First-launch language selection.
19. Language switching and metadata fallback.
20. Safe-area and portrait layout handling.
21. Android keyboard and system-bar behavior.
22. Back navigation and exit confirmation.
23. Frame-rate fallback algorithm and exact configuration values.
24. Code organization and maintainability.
25. Compilation results.
26. Existing and new automated test results.
27. Visual verification evidence.
28. Android APK build result and output path if successful.
29. Physical-device verification status.
30. Manual verification instructions.
31. Documentation locations.
32. Known limitations, warnings and blockers.
33. Decisions made without explicit project-owner guidance.
34. Git commit hash, summary and complete description.
35. Git push result.
36. Final milestone status.

Stop after completing M5.

Do not begin M6 without explicit project-owner approval.

Begin by inspecting the approved M4 implementation, existing UI architecture, persistent services and project documentation.