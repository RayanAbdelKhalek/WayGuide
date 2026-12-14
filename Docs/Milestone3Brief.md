# WayGuide — Milestone 3: Building Directory and Search

## 1. Authorization and project state

Milestone 2.1 has been manually verified and explicitly approved by the project owner.

Approved commit:

`e22f6163027a71becf5c5e73f92ac9d65b2950c1`

Previous verification:

- 29 EditMode tests passed.
- 26 PlayMode tests passed.
- 55 total passing tests.
- No C# compiler warnings or errors.
- Successfully pushed to main.

You are authorized to implement Milestone 3 only.

Read AGENTS.md and all relevant project documentation before implementation, including CodeGuide.md and ConfigurationGuide.md.

Preserve all approved M0, M1, M2 and M2.1 functionality.

Follow the permanent code readability, commenting, configuration discoverability, documentation and Git workflow requirements.

Do not begin M4 without explicit approval.

## 2. Milestone objectives

Implement the permanent building directory architecture and fully offline destination search.

At the end of M3, users must be able to:

- Search buildings, rooms and professors from campus.
- Search rooms and professors within the current building.
- Search using room codes, names, aliases and relevant category terms.
- Search using English or Turkish regardless of the application language.
- Receive live ranked search results.
- Filter results by category.
- Inspect and confirm a search result.
- Enter a supported building directly from campus search.
- Preserve the selected destination through asynchronous building transitions.
- Select a known-room origin using building search.
- Calculate routes using the existing M2 navigation system.

All metadata must remain editable without modifying source code.

The complete Building Manager and CSV tools are deferred to M4.

## 3. Initial inspection

Before implementation:

- Verify the repository state and approved M2.1 commit.
- Inspect existing building and floor definitions.
- Inspect the fifteen existing physical POI bindings.
- Inspect stable identifiers and existing room metadata.
- Inspect entrance and collider configuration.
- Inspect navigation session management.
- Inspect campus and building UI.
- Inspect asynchronous scene transitions.
- Inspect existing room selection and destination confirmation.
- Inspect the test suite.
- Identify any conflicts between temporary M2 metadata and the approved permanent directory architecture.

Preserve unrelated project-owner changes, including the Android compression setting and any intentional local camera configuration changes.

Do not overwrite user settings simply to obtain a clean working tree.

Do not add new packages.

## 4. Building directory architecture

Implement one primary ScriptableObject directory asset per supported building.

Each building directory must contain the building's searchable POI metadata.

Use the existing building definitions to associate a building with its directory.

Do not create a separate competing building registry if the existing architecture can be extended.

Directory metadata must be independent of scene geometry.

Campus-wide search must be possible without loading individual building scenes.

Use explicit serialized references or another straightforward offline approach compatible with the existing architecture.

Do not introduce a database server, external API, cloud service or Addressables-based architecture.

### Building metadata

Support:

- Stable building identifier.
- Display name.
- English and Turkish names where available.
- Search aliases.
- Supported or unsupported status.
- Directory reference where applicable.

Unsupported buildings must remain discoverable through campus search.

Do not invent room directories for unsupported buildings.

### POI metadata

Each directory entry must support:

- Stable POI identifier.
- Associated floor identifier.
- Display name.
- Optional English and Turkish display names.
- Optional room number or room code.
- Category reference.
- Multiple search aliases.
- Multiple associated professors.
- Optional description.
- Searchable status.

Additional optional metadata may be included only where consistent with approved requirements.

Do not require every room to have a room number, professor or description.

Duplicate display names are permitted.

Stable identifiers must be unique within their building.

Use building identifier and POI identifier together when globally identifying a POI.

Do not use display names, hierarchy paths or mutable room codes as permanent identity.

### Professor metadata

Support multiple professors associated with one room.

Support the same professor being associated with multiple rooms.

Support:

- Display name.
- Optional academic title.
- Optional search aliases.

Professor search results must identify the associated room and floor.

Do not create a separate professor-management system beyond what is necessary for the approved directory functionality.

## 5. Physical POI integration

Reuse and extend the existing M2 physical POI components.

Physical scene bindings must remain responsible for:

- Stable POI identifier.
- Physical floor association.
- Selection colliders.
- Entrance transforms.
- Label anchor.
- Publicly traversable configuration.
- Existing navigation-related references.

Directory assets must remain responsible for descriptive and searchable metadata.

Migrate the existing fifteen prototype POIs into the permanent directory architecture.

Preserve existing stable identifiers, entrance transforms, colliders and navigation behavior.

Do not recreate the existing rooms unnecessarily.

Remove redundant temporary metadata only after safely migrating its values.

Do not maintain two competing sources of truth for room names, categories or professor information.

Existing navigation and room-selection systems must resolve metadata through the new directory architecture.

Directory assets must not contain direct references to scene-only objects.

Resolve physical bindings after the appropriate building scene loads.

### Selectability and searchability

Support selectable but non-searchable POIs.

Such POIs may be selected directly in the scene but must not appear in search results.

Searchable-only POIs without physical selectable bindings are not permitted.

If a directory entry cannot resolve to a valid physical binding, handle the error gracefully and report the invalid configuration.

Do not silently navigate to an unrelated room.

Provide basic validation for:

- Duplicate identifiers.
- Missing identifiers.
- Missing directory entries.
- Missing physical bindings.
- Invalid floor references.
- Invalid category references.
- Searchable entries without valid physical bindings.

The complete Editor validation workflow remains deferred to M4.

## 6. POI categories

Implement editable reusable category definitions compatible with the future Building Manager.

Each category must support:

- Stable category identifier.
- Display name.
- Optional English and Turkish names.
- Configurable display color.
- Optional icon.
- Search aliases or synonyms.

Configure provisional categories for the prototype, including:

- Classroom.
- Office.
- Laboratory.
- Restroom.
- Public facility.

Do not hardcode the category list into search logic.

Adding a category should not require modifying source code.

Use saved editable category assets or the existing approved equivalent.

Category colors and icons must remain independently configurable from the future application theme.

## 7. Offline search engine

Implement a straightforward, testable local search engine.

Separate search logic from Unity UI and navigation behavior.

The search engine must not depend on loading a building scene.

Avoid unnecessary search frameworks and external dependencies.

Keep the implementation understandable to the project owner.

Use a cached or preprocessed searchable representation where appropriate.

Do not repeatedly normalize every metadata field on every frame.

Search should execute in response to query or filter changes.

## 8. Search normalization

Normalize user input and searchable metadata consistently.

Support:

- Case-insensitive matching.
- Leading and trailing whitespace removal.
- Repeated whitespace normalization.
- Common punctuation and separator handling.
- Turkish character normalization.
- Room-code separator normalization.
- Professor-title handling.

Turkish normalization must correctly handle:

- I, İ, ı and i.
- Ç and ç.
- Ğ and ğ.
- Ö and ö.
- Ş and ş.
- Ü and ü.

English and Turkish searches must work regardless of the currently selected application language.

Preserve original metadata for display.

Normalization must affect matching, not permanently alter stored room names or professor names.

Ignore common professor titles during relevant person-name searches.

Examples include Prof., Professor, Dr. and relevant Turkish academic title variants.

Do not indiscriminately remove title-like substrings from unrelated words.

Document the exact normalization strategy and important edge cases.

## 9. Searchable fields

Support matching against:

- Building names.
- Building aliases.
- Room names.
- Room numbers and codes.
- POI aliases.
- Professor names.
- Professor aliases.
- Category names.
- Category aliases and synonyms.

Optional descriptions should not dominate result relevance.

Avoid matching arbitrary metadata that is unlikely to represent a destination.

Search aliases must remain editable in the Inspector.

Use the same directory metadata for both campus and building search.

Do not duplicate search data into separate manually maintained lists.

## 10. Ranking and matching

Implement deterministic ranked search results.

Follow the approved relevance order:

1. Exact matches.
2. Exact alias matches.
3. Prefix matches.
4. Partial matches.
5. Token-based matches.
6. Common character-confusion matches.
7. Fuzzy matches.

Within appropriate ranking tiers, prioritize meaningful room-code and destination-name matches.

Use deterministic tie-breaking.

Do not allow weak fuzzy matches to outrank exact destination matches.

Document the actual ranking strategy and why it was chosen.

### Token matching

Support multi-word queries.

Allow meaningful matches when users enter different word orders.

Support queries containing a professor title and name.

Avoid requiring every query to exactly match the complete stored display name.

### Typographical errors

Support common typing mistakes:

- Character insertion.
- Character deletion.
- Character substitution.
- Adjacent-character transposition.

Use a straightforward edit-distance algorithm or equivalent implementation.

Document the algorithm and its complexity in CodeGuide.md.

Use conservative fuzzy matching thresholds.

Avoid producing large numbers of irrelevant results for short queries.

### Common character confusion

Support controlled matching for:

- O and 0.
- I, l and 1 where appropriate.

Do not globally replace these characters in every name.

Apply confusion handling in relevant contexts, particularly room-code matching.

Exact codes must always outrank confusion-based matches.

### Room-code safety

Treat room-code queries more strictly than ordinary text queries.

Do not silently interpret an unrelated room code as the intended destination.

Avoid broad fuzzy matching between different valid room numbers.

For example, searching D101 must not cause D102 to be automatically selected.

If a non-exact code match is offered, the user must explicitly inspect and confirm the result.

The search engine must never automatically initiate navigation based on a guessed room code.

## 11. Search scopes

Implement two search scopes using the same underlying search engine.

### Campus search

Search across:

- All registered campus buildings.
- All available supported building directories.
- Rooms and professors in those directories.

Campus search must not require loading building scenes.

Unsupported buildings may appear as building results.

Selecting an unsupported building must use the existing unsupported-building feedback.

### Building search

Search only the currently loaded building's directory.

Support destination selection.

Support known-room origin selection when the user is explicitly selecting an origin.

Do not display unrelated rooms from other buildings.

The current search purpose must be explicit so selecting an origin cannot accidentally replace the destination.

## 12. Search results

Display relevant information for each result.

Room results should display:

- Room display name.
- Room code where available.
- Building name.
- Floor name.
- Category.
- Associated professor information where relevant to the match.

Professor-related results must clearly identify the associated room.

Building results must clearly identify the building and supported status where appropriate.

Duplicate room names must remain distinguishable through building, floor and room-code information.

Do not collapse different rooms simply because they have identical display names.

Avoid displaying the same room repeatedly when multiple fields match the query.

Where multiple professors or aliases match the same room, present useful match context without unnecessarily duplicating the destination.

## 13. Search UI

Implement functional search interfaces using saved editable Unity Canvas objects.

Use the existing uGUI and TextMeshPro architecture.

Provide:

- Search input field.
- Clear-query control.
- Scrollable result list.
- Reusable result-entry prefab.
- Category filter controls.
- Empty-query state.
- No-results state.
- Result information and confirmation controls.
- Close or return control.

Use dynamic instantiation of saved result-entry prefabs where appropriate.

Do not generate static search interface elements from code.

Use the approved provisional palette.

Final visual styling remains scheduled for M5.

### Live search

Update results when the query changes.

Update results when category filters change.

Do not require a separate Search button.

An empty or whitespace-only query must not display all available destinations.

Do not implement search history, recent searches or favorites.

Keep result scrolling independent from map-camera movement.

Ensure search UI interactions do not trigger room selection, panning, zooming or camera rotation.

### Category filtering

Provide an All option and available relevant POI categories.

Category options must reflect configured category definitions.

Do not hardcode categories into the UI logic.

Category filtering must combine correctly with text matching.

Building results should be handled consistently when a POI-specific category filter is active.

Document the selected behavior.

### Mobile considerations

Ensure search works with portrait phone and tablet layouts.

Account for the Android software keyboard where practical.

Prevent the keyboard from making essential search or confirmation controls inaccessible.

Preserve existing safe-area behavior.

Do not claim physical keyboard behavior has been verified unless tested on an actual Android device.

## 14. Result selection and confirmation

Search result selection must not automatically calculate a navigation route.

Selecting a result should allow the user to inspect the relevant destination information.

Require explicit confirmation before committing a search-selected endpoint.

Reuse the existing destination and origin confirmation architecture where possible.

Avoid creating a separate navigation session for search.

Preserve existing map-based room selection.

Ensure the user can cancel a pending search selection without unintentionally modifying confirmed endpoints.

Changing a confirmed endpoint must invalidate an outdated route according to the existing M2 behavior.

The separate Navigate action remains mandatory.

## 15. Campus-to-building destination flow

Implement the complete approved cross-scene workflow.

When a user searches for a room or professor from campus:

1. Search the registered directory metadata.
2. Display matching destinations.
3. Allow the user to select a result.
4. Display relevant destination information.
5. Require explicit confirmation.
6. Enter the associated supported building using the existing asynchronous scene transition.
7. Resolve the physical POI using stable identifiers after the scene loads.
8. Preserve the selected destination in the building navigation session.
9. Ask the user to select and confirm their starting position.
10. Calculate a route only after the user presses Navigate.

Use a small explicit transition context or equivalent compatible with the existing architecture.

Do not pass scene-object references across unloaded scenes.

Do not use static global variables as an uncontrolled collection of transition state.

The pending destination must survive successful asynchronous loading.

Clear consumed transition data.

Clear stale transition data on failure or cancellation.

Prevent an old search destination from appearing during a later unrelated building entry.

Preserve existing campus camera restoration behavior.

### Building-only results

Selecting a supported building result should use the existing building-entry behavior without creating a room destination.

Selecting an unsupported building result must display the existing unsupported-building feedback.

### Failure handling

If the target building fails to load or the physical POI cannot be resolved:

- Display a clear error.
- Do not create a fabricated destination.
- Do not leave a partially initialized navigation session.
- Preserve or restore a usable exploration state.

## 16. Building search integration

Within a supported building, users must be able to search for destinations and known-room origins.

### Destination search

- Preserve the confirmed origin.
- Select and confirm a new destination.
- Invalidate any outdated route when the destination changes.
- Require a new Navigate action.
- Allow selecting destinations on any floor of the current building.

### Origin search

- Only activate origin search through the explicit origin-selection workflow.
- Select a known room.
- Resolve its existing valid entrance candidates.
- Require explicit confirmation.
- Preserve the confirmed destination.
- Invalidate any outdated route when the origin changes.

Do not replace the existing manual walkable-position placement feature.

Search is an additional endpoint-selection method.

### Floor presentation

Ensure search-selected rooms can be inspected on their associated floor.

Use existing floor-switching functionality rather than creating a second floor controller.

Preserve navigation state during floor changes.

Do not introduce automatic route framing.

## 17. Room labels and metadata display

Integrate the new directory metadata into existing room information and relevant room labels.

Room labels must use saved editable label objects or existing reusable prefabs.

Do not create a separate source of room display names.

Preserve the approved distinction between individual floor mode and overview mode.

The floor overview must continue to display floor names and route-related information rather than a cluttered collection of room labels.

Keep room-label visibility compatible with the future M5 settings system.

Do not implement the complete final settings interface.

## 18. Prototype data

Populate the existing supported prototype building directory with all fifteen existing physical POIs.

Use clearly identified provisional metadata.

Include representative examples covering:

- Multiple room categories.
- Room codes.
- English names.
- Turkish names or aliases.
- Multiple professors associated with one room.
- A professor associated with multiple rooms.
- Duplicate room display names with different identifiers.
- A selectable but non-searchable POI.
- Multiple aliases.
- Optional missing metadata.
- Turkish characters.
- Common room-code confusion cases.

Do not present invented professor names or room assignments as verified real university information.

Keep the supported Eğitim Sarayı and unsupported Library building configuration.

Real building directory population remains part of later integration work.

## 19. Code maintainability

Follow the permanent standards introduced in M2.1.

Organize directory and search scripts by clear feature responsibilities.

Keep data definitions, search algorithms, UI controllers and navigation integration logically separated.

Do not introduce unnecessary repositories, service locators, generic frameworks or abstraction layers.

Do not place the entire search implementation into one oversized UI script.

Use descriptive class, method and variable names.

Add useful comments explaining:

- Stable identifier resolution.
- Directory and scene-binding separation.
- Turkish normalization.
- Room-code matching.
- Ranking decisions.
- Edit-distance calculations.
- Search indexing and caching.
- Cross-scene destination transfer.
- Search-result confirmation.
- Navigation session integration.

Explain important algorithms in straightforward language suitable for the owner's university presentation.

Expose frequently adjusted search configuration through appropriate Inspector fields or configuration assets.

Document meaningful configuration values and their effects.

Preserve serialized references and asset GUIDs when migrating existing components.

## 20. Performance requirements

The application must remain fully offline and suitable for mobile devices.

Avoid:

- Loading building scenes to search their metadata.
- Searching every frame.
- Repeated unnecessary metadata normalization.
- Excessive temporary allocations.
- Recreating all UI objects unnecessarily.
- Unbounded fuzzy matching for very short queries.
- Unnecessary global object searches.

Use a practical approach appropriate for the current prototype and future campus expansion.

Do not introduce complex optimization infrastructure without a demonstrated need.

If result limits or fuzzy matching thresholds are used, make them understandable and configurable where appropriate.

Measure relevant search performance where practical.

Do not claim physical-device performance without actual testing.

## 21. Inspector and authoring workflow

The project owner must be able to edit directory information using Unity's Inspector.

Document how to:

- Locate a building directory.
- Add a directory entry.
- Assign a stable POI identifier.
- Associate an entry with a physical room.
- Edit room names and codes.
- Add English and Turkish aliases.
- Assign professors.
- Add or modify categories.
- Change category colors and icons.
- Mark a POI as non-searchable.
- Diagnose missing physical bindings.
- Register a new supported building directory.

Provide basic validation and clear diagnostic messages.

Do not implement the full Building Manager window.

Do not implement CSV import or export.

Do not build disposable Editor tools that will immediately be replaced during M4.

## 22. Automated testing

Preserve and rerun all 55 existing M0 through M2.1 tests.

Add appropriate EditMode and PlayMode tests.

### EditMode coverage

Test:

- Directory lookup using stable identifiers.
- Duplicate identifier validation.
- Optional metadata handling.
- Duplicate display names.
- Multiple professor associations.
- Category configuration.
- Selectable but non-searchable entries.
- Exact room-code matching.
- Case-insensitive matching.
- Separator normalization.
- Turkish character normalization.
- English and Turkish aliases.
- Professor-title handling.
- Prefix matching.
- Partial matching.
- Multi-token matching.
- Character insertion, deletion and substitution.
- Adjacent-character transposition.
- Controlled O/0 and I/1 confusion.
- Strict room-code handling.
- Ranking precedence.
- Deterministic equal-score ordering.
- Category filtering.
- Campus versus building scope.
- Empty and whitespace-only queries.
- Duplicate result prevention.
- Conservative handling of short queries.
- Invalid directory references.

### PlayMode coverage

Test actual application integration, including:

- Search metadata is available without loading building scenes.
- Campus search returns building and room results.
- Building search excludes unrelated buildings.
- Live query updates.
- Category filter updates.
- Search UI blocks map input.
- Search result selection requires confirmation.
- Unsupported building search feedback.
- Supported building search entry.
- Campus room search preserves the destination through scene loading.
- Physical POI resolution after scene loading.
- Destination confirmation and origin-selection workflow.
- Known-room origin selection through search.
- Existing origin preserved when changing destination.
- Existing destination preserved when changing origin.
- Outdated route invalidation.
- Navigation begins only after Navigate.
- Search-selected destinations produce valid existing M2 routes.
- Cross-floor destination selection.
- Missing physical binding failure handling.
- Transition context cleanup.
- Returning to campus clears navigation state.
- Existing map-based room selection remains functional.
- Existing camera rotation and gesture behavior remains functional.

Use deterministic fixtures.

Do not weaken, remove or skip existing tests merely to obtain passing results.

Report actual test counts and failures transparently.

## 23. Visual and manual verification

Provide Unity-rendered verification evidence where practical.

Include:

- Campus search results.
- Building search results.
- Professor search.
- Category filtering.
- A no-results state.
- Search result confirmation.
- A campus-selected room retained after building entry.
- Known-room origin selection.
- A successfully calculated route using search-selected endpoints.

Provide clear manual verification instructions.

Include representative search queries and their expected results.

Identify which metadata is fictional placeholder data.

Distinguish automated tests, Unity-rendered captures and actual physical Android testing.

## 24. Explicitly excluded from M3

Do not implement:

- Complete Building Manager Editor window.
- Scene-click POI creation tools.
- CSV import or export.
- Advanced collider generation utilities.
- Complete Editor validation dashboard.
- Final theme and typography.
- Complete application localization.
- Final settings interface.
- First-launch language selection.
- Search history.
- Recent searches.
- Favorites.
- Online search.
- Cloud synchronization.
- Database servers.
- GPS or indoor positioning.
- Alternative route suggestions.
- Route smoothing.
- Final campus or building models.

Do not introduce new packages.

Do not begin M4.

## 25. Acceptance criteria

M3 is complete only when:

- All approved previous functionality remains operational.
- One permanent directory asset is configured per supported building.
- All fifteen existing prototype POIs are migrated.
- Directory metadata and physical scene bindings are separated.
- Stable identifiers resolve correctly.
- Duplicate room names are supported.
- Multiple professors and aliases are supported.
- Editable category definitions are functional.
- Selectable but non-searchable POIs are supported.
- Campus search works without loading building scenes.
- Building search is restricted to the current building.
- English and Turkish search normalization works.
- Ranked exact, prefix, partial, token, confusion and fuzzy matching works.
- Exact room-code matches receive appropriate priority.
- Search results update as the user types.
- Category filtering works.
- Empty queries do not display all destinations.
- Search results contain sufficient identifying information.
- Search-selected endpoints require confirmation.
- Campus-selected destinations survive successful scene transitions.
- Known-room origins can be selected through search.
- Existing map-based selection remains functional.
- Existing navigation session rules remain intact.
- Existing Dijkstra routing remains functional.
- Static UI remains saved and editable.
- Directory metadata is editable through the Inspector.
- Existing and new automated tests pass.
- Code remains understandable and documented.
- No unapproved packages or later milestone functionality are introduced.

If critical requirements cannot be verified, report the milestone as Awaiting Verification or Blocked.

## 26. Documentation

Update relevant existing documentation:

- AGENTS.md, only if permanent instructions require clarification.
- Architecture.md.
- TechnicalDecisions.md.
- DevelopmentRoadmap.md.
- DevelopmentLog.md.
- Testing.md.
- IntegrationGuide.md.
- CodeGuide.md.
- ConfigurationGuide.md.

Document:

- Directory architecture.
- Stable identifier strategy.
- Physical POI migration.
- Category configuration.
- Search normalization.
- Search ranking.
- Fuzzy matching algorithm.
- Room-code safety.
- Search indexing and caching.
- Campus and building search scopes.
- Cross-scene destination transfer.
- Navigation session integration.
- Inspector authoring workflow.
- Important script locations.
- Important configuration fields.
- Actual automated test results.
- Known limitations.
- Decisions made without explicit project-owner guidance.

Keep documentation synchronized with the actual implementation.

CodeGuide.md must explain the search engine and directory architecture in language suitable for the owner's university presentation.

ConfigurationGuide.md must identify exact asset locations, component names and Inspector field names.

## 27. Git commit and push

Follow the previously approved automatic Git workflow.

Use the commit summary:

`feat: implement building directories and destination search (M3)`

Write a concise and accurate commit description based on the actual completed implementation.

Use approximately two to four sentences or short paragraphs.

Describe:

- Directory architecture and physical POI integration.
- Search capabilities.
- Campus and building navigation integration.
- Significant verification results using actual test counts.

Do not include fabricated or unverified claims.

Review staged changes before committing.

Preserve unrelated project-owner modifications.

Exclude generated files, build artifacts and credentials.

Push the successfully verified milestone commit to main.

Do not force-push or rewrite published history.

Verify the remote commit hash.

If pushing fails, preserve the local commit and report the failure.

## 28. Required completion report

Provide a structured report containing:

1. Initial inspection findings.
2. Implemented functionality.
3. Important files, scenes, prefabs and assets created or modified.
4. Directory architecture.
5. Existing POI migration results.
6. Stable identifier and physical binding strategy.
7. Category and professor metadata configuration.
8. Search normalization implementation.
9. Ranking and fuzzy matching implementation.
10. Room-code matching safeguards.
11. Campus and building search behavior.
12. Cross-scene destination transfer.
13. Origin and destination search integration.
14. Exact Inspector locations for editing directory metadata and search settings.
15. Code readability and documentation improvements.
16. Compilation results.
17. EditMode and PlayMode test counts and results.
18. Visual verification evidence.
19. Manual verification instructions and example search queries.
20. Performance considerations.
21. Known limitations, warnings and blockers.
22. Decisions made without explicit project-owner guidance.
23. Git commit hash, summary and complete description.
24. Git push result.
25. Final milestone status.

Stop after completing M3.

Do not begin M4 without explicit approval.

Begin by inspecting the approved M2.1 implementation and existing documentation.