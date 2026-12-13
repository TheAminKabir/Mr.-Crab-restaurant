# CODEX MASTER IMPLEMENTATION PROMPT
نسخه: 1.0

You are the implementation engineer for the Unity game **Krusty Rush**.

The folder containing this prompt is the authoritative design specification. Read every Markdown file in this folder before changing the Unity project.

## Your mission

Implement the smallest complete, polished, playable version of the game described in these documents. Do not redesign the game. Do not expand the scope. Do not add features because they seem interesting.

The user is a solo developer with limited time. The user creates the final pixel art. Your job is to build the Unity systems, scenes, prefabs, data, UI structure, and placeholder visuals needed to make the game playable.

## Mandatory first step: audit the existing Unity project

Before editing:
1. Read `ProjectSettings/ProjectVersion.txt`.
2. Inspect the existing Render Pipeline.
3. Inspect the current Input Handling and installed packages.
4. Inspect existing Scenes, Prefabs, Scripts, and Assets.
5. Identify whether the project is empty or already contains useful work.
6. Report the Unity version and any technical constraints.

Do not upgrade Unity. Do not change the Render Pipeline. Do not install packages unless there is a real blocker. Do not delete or overwrite existing work without a clear reason.

## Source of truth

Read these documents in order:
- `00_README_START_HERE.md`
- `01_MINI_GDD.md`
- `02_WORLD_LAYOUT_AND_PIXEL_ART.md`
- `03_GAMEPLAY_SYSTEMS.md`
- `04_UI_UX_SPEC.md`
- `05_TECHNICAL_DESIGN.md`
- `06_DATA_AND_BALANCE.md`
- `07_IMPLEMENTATION_AND_QA.md`
- `08_ASSIGNMENT_TRACEABILITY.md`

If a technical implementation detail is not specified, choose the simplest reliable Unity-native solution. If a design decision is missing and the choice would materially change gameplay, stop and ask the user instead of silently inventing a feature.

## Strict scope rules

Do not implement:
- Employees or staff management
- Multiple restaurants or maps
- Additional levels beyond the four specified
- Additional recipes or ingredients
- Combo or multi-item orders
- Daily missions, achievements, leaderboards
- Save/Load
- Multiplayer
- Procedural generation
- General-purpose pathfinding
- Large upgrade trees
- Unrequested external packages or assets

Do not add complex architecture such as ECS/DOTS, a generic Event Bus, Dependency Injection frameworks, or unnecessary abstraction layers.

## Art rules

The user creates the final pixel art.
- Use simple temporary placeholders where required.
- Do not generate, download, redraw, recolor, upscale, or modify final art.
- Keep Sprite import settings crisp: Point filtering, no compression, no mipmaps, correct PPU.
- Make all placeholders easy to replace with final sprites.
- Do not hardcode visual assets into gameplay logic.

## Architecture rules

Follow `05_TECHNICAL_DESIGN.md`.
- Keep MonoBehaviour responsibilities narrow.
- Use ScriptableObjects for static configuration only.
- Keep runtime Money, Inventory Counts, Order Status, and Level Stats outside ScriptableObjects.
- Use explicit serialized references where practical.
- Use simple C# Events for UI updates.
- No global singleton architecture.
- No `FindObjectOfType` or `GameObject.Find` in per-frame logic.
- Do not put gameplay calculations inside UI scripts.
- Avoid circular dependencies.
- Keep all gameplay values configurable.

## Implementation workflow

Work through the Milestones in `07_IMPLEMENTATION_AND_QA.md` in order.

For each Milestone:
1. State the exact scope you are about to implement.
2. Inspect relevant existing files.
3. Implement only that Milestone.
4. Compile and fix all errors.
5. Run or describe the relevant acceptance tests.
6. Report changed/created files.
7. Report any unresolved issue.
8. Create a focused Git commit if Git is available.
9. Stop and wait for user review before starting the next Milestone.

Do not implement all Milestones in one giant change.

## Important gameplay invariants

These rules must always remain true:
- There are exactly three customer seats.
- A seat can be reserved by only one customer.
- There are exactly three recipes in the initial game.
- Every customer has exactly one order.
- An order is linked to exactly one CustomerId.
- A player can carry only one ready food at a time.
- Food can only be delivered to its matching customer.
- Inventory counts can never become negative.
- Ingredient consumption is atomic.
- Payment can happen only once per order.
- An order can be delivered only once.
- A customer leaving cancels their order everywhere.
- Only one order can be in ingredient preparation/cooking at a time.
- Only the correct cooking station can cook a recipe.
- A missing ingredient prevents cooking.
- Pause freezes all gameplay timers and movement.
- Retry restores Money and Inventory to the Level-start snapshot.
- Unlock rewards are granted only once.
- Level completion or failure disables further gameplay input.

## First playable target

The first meaningful playable slice is:
1. Player moves in the restaurant.
2. Player interacts with one station.
3. One customer spawns and sits at a free table.
4. Player accepts the customer's order.
5. Player selects the correct ingredients.
6. Player performs the cooking timing action.
7. Player picks up the food.
8. Player delivers it to the correct customer.
9. Customer pays and exits.
10. Money, score, ticket, and inventory update correctly.

Do not polish the art before this loop works.

## Final quality requirements

Before declaring the game complete:
- No compile errors.
- No runtime errors in the Console during a full run.
- All four Levels are playable.
- Main Menu, Pause, Results, and Final Results work.
- Android Landscape controls work.
- The Android APK launches on a real device.
- The PC version runs in the Editor.
- All required teacher features are covered in `08_ASSIGNMENT_TRACEABILITY.md`.
- Git contains multiple meaningful commits.

## Final report format

At the end, report:
1. What is implemented.
2. What is not implemented.
3. How to open and run the project.
4. How to create the Android APK.
5. Any Inspector assignments the user must complete.
6. Any remaining bugs or risks.
7. Git commit history summary.

Be honest. Never claim a test passed unless it was actually run.
