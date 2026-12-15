# Clean-Up Report

Reviewed all 58 `.cs` files outside `/bin`, `/Content` and `/obj`. Last updated December 14, 2026 (second review, after your changes).

- **37 files still break at least one requirement** (sections 4 and 5), down from 44.
- **21 files are clean** (section 8), up from 12.
- **5 files got simple fixes in this review** (section 3). The first review edited 46 files.
- The project builds with 0 warnings and 0 errors after the edits. The game was **not** launched or play-tested.

---

## 1. Requirement status

| #   | Requirement                                                                                                                               | Status                                                                            |
| --- | ----------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------- |
| 1   | `using` statements are in alphabetical order                                                                                              | **Done** - none left (2 files re-sorted in the second review)                     |
| 2   | All constants at top, not in constructors or methods                                                                                      | 22 files left (was 26)                                                            |
| 3   | Private fields are `readonly` if not changed                                                                                              | **Done** - none left (3 fields fixed in the second review)                        |
| 4   | Regions for Private Fields, Public Properties, Constructors, Public Methods, DrawableGameComponent/GameComponent Methods, Private Methods | 2 files left (was 24)                                                             |
| 5   | Comments for public properties, constructors, and methods                                                                                 | 2 files left (was 27)                                                             |
| 6   | No delegates                                                                                                                              | 12 files use custom `delegate` types, 7 more use only `Action`/`Func` (unchanged) |
| 7   | No duplicate code                                                                                                                         | 24 files left (was 26)                                                            |

## 2. How the requirements were read

These calls decide what is listed below, so change them here first if they are wrong.

- **Usings:** plain alphabetical, matching the files that were already sorted (`_2D_Satisfactory.*`, then `Microsoft.*`, then `System.*`).
- **Constants:** hard-coded tuning values inside a constructor or method (sizes, speeds, scales, counts, colors, repeated text). Not flagged: `0`/`1`, centering math such as `/ 2`, and content asset names.
- **Regions:** a region is only expected when the class has members of that kind. A region named `Constructor` (singular) counts. Structs, enums and `Program.cs` are exempt. Regions for protected members (`Protected Fields`, `Protected Properties`, `Protected Methods`) and for methods overridden from another base class (`Screen Methods`, `MachineScreen Methods`, `ParticleSystem Methods`, `DrawableBuilding Methods`) also count.
- **Comments:** checked on public properties, constructors, and _all_ methods (including private and overridden ones), because the best-documented files already comment private methods.
- **Delegates:** custom `delegate` declarations are definite violations. `Action`/`Func` fields and parameters are delegates too, so they are listed separately as **Action/Func** - confirm whether the requirement covers them.

---

## 3. Fixes that were made

### Second review - simple fixes in 5 files

| File                                      | Fix                                                                                                                      |
| ----------------------------------------- | ------------------------------------------------------------------------------------------------------------------------ |
| `Components/ButtonClasses/Button.cs`      | `using` statements re-sorted (requirement 1).                                                                            |
| `Components/Machines/DrawableBuilding.cs` | `using` statements sorted and the unused `using System;` removed (requirement 1).                                        |
| `Components/Machines/Assembler.cs`        | `_location` and `_hitBox` made `readonly` (requirement 3). Blank line added between the `using` block and the namespace. |
| `Components/Machines/CraftingBench.cs`    | `_hitBox` made `readonly` (requirement 3).                                                                               |
| `Components/Background.cs`                | Added the missing `doesTransform` `<param>` tag on the constructor (requirement 5).                                      |

Everything below this point in section 3 is the record of the **first review**. Several of those files have been reworked since (for example `Assembler.cs`, `CraftingBench.cs`, `Tilemap.cs`), so some of the fields and regions named there no longer exist.

### Requirement 1 - `using` order (fixed in 19 files)

`CollisionHandler.cs`, `Types/Item.cs`, `Components/Tilemap.cs`, `Components/DrawableItem.cs`, `Components/ButtonClasses/Button.cs`, `Components/Machines/Assembler.cs`, `Components/Machines/CraftingBench.cs`, `Components/Machines/PopUpDisplay/CraftDisplay.cs`, `Components/Machines/PopUpDisplay/MachineScreen.cs`, `ParticleClasses/ParticleSystem.cs`, `ParticleClasses/HandMiningParticleSystem.cs`, `Screens/Assembler/AssemblerHandler.cs`, `Screens/Crafting/CraftButton.cs`, `Screens/Crafting/CraftHandler.cs`, `Screens/MainGame/ControlsDisplay.cs`, `Screens/MainGame/GameScreen.cs`, `Screens/MainGame/Player.cs`, `Screens/Title/SpriteCollisionHandler.cs`, `Screens/WinScreen/WinDisplay.cs`

### Requirement 2 - constants (existing constants moved to the top)

| File                                  | Fix                                                                                                                                                     |
| ------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Screens/InputHandler.cs`             | `ScrollZoomStep` and `TriggerZoomSpeed` moved into a `Constants` region. `_miningSpeed` (a field set in the constructor) became `const MiningSpeed`.    |
| `Screens/Crafting/CraftHandler.cs`    | `static _hitSpeed` and `static _completeHoldDuration` became `const HitSpeed` and `const CompleteHoldDuration` in a `Constants` region.                 |
| `Screens/MainGame/GameData.cs`        | `MinZoom`, `MaxZoom`, `DefaultZoom` moved from the middle of the class to a `Constants` region at the top (`_zoom` moved to a `Private Fields` region). |
| `Screens/WinScreen/WinProgressBar.cs` | `smartPlatesTargetAmount` moved into a `Constants` region.                                                                                              |
| `Screens/WinScreen/WinHandler.cs`     | `SmartPlatingTargetAmount` moved into a `Constants` region.                                                                                             |
| `Components/Machines/Assembler.cs`    | `AnimationSpeed` moved to the top of the class.                                                                                                         |

### Requirement 3 - `readonly` (fixed in 31 files)

| File                                                         | Fields made `readonly`                                                                              |
| ------------------------------------------------------------ | --------------------------------------------------------------------------------------------------- |
| `FactoryGame.cs`                                             | `_graphics`                                                                                         |
| `Data/Recipes.cs`, `Data/Machines.cs`, `Data/Items.cs`       | `_recipeList`, `_machineList`, `_itemList`                                                          |
| `Components/Tilemap.cs`                                      | `_tileSize`, `_includeOffset`                                                                       |
| `Components/DrawableItem.cs`                                 | `_background`, `_numberDisplayBackground`                                                           |
| `Components/ButtonClasses/ButtonGroup.cs`                    | `_yPosition`                                                                                        |
| `Components/Machines/Assembler.cs`                           | `_hitBox`, `_interactionBounds`, `_building`                                                        |
| `Components/Machines/CraftingBench.cs`                       | `_hitBox`, `_interactionBounds`, `_building`                                                        |
| `Components/Machines/PopUpDisplay/CraftDisplay.cs`           | `_getCraftingInfo`, `_moveItems`                                                                    |
| `Components/Machines/PopUpDisplay/MachineScreen.cs`          | `_game`                                                                                             |
| `.../PopUpDisplay/RecipeSelector/RecipeSelector.cs`          | `_backgroundBounds`, `_setSelectedRecipe`, `_getSelectedRecipeIndex`                                |
| `.../PopUpDisplay/RecipeSelector/RecipeItem.cs`              | `_game`, `_recipe`, `_backgroundBounds`, `_interactionColors`, `_iconPosition`                      |
| `.../PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs` | `_background`, `_relevantItems`                                                                     |
| `.../PopUpDisplay/InventoryDisplay/RelevantItems.cs`         | `_labelPosition`, `_startingLocation`                                                               |
| `ParticleClasses/ParticleSystem.cs`                          | `particles`, `freeParticles`                                                                        |
| `Screens/Screen.cs`                                          | `_components`                                                                                       |
| `Screens/ScreenManager.cs`                                   | `_inputHandler`, `_setMusicPlayerState`                                                             |
| `Screens/InputHandler.cs`                                    | `_miningParticles`, `_getScreenState`, `_handleOpenMenu`, `_handleToggleMusic`, `_handleEscPressed` |
| `Screens/Assembler/AssemblerHandler.cs`                      | `_getMachine`, `_recipes`                                                                           |
| `Screens/Assembler/AssemblerScreen.cs`                       | all five fields                                                                                     |
| `Screens/Crafting/CraftingScreen.cs`                         | all six fields                                                                                      |
| `Screens/Crafting/CraftHandler.cs`                           | `_recipes`, `_inputItems`, `_outputItems`                                                           |
| `Screens/Crafting/CraftButton.cs`                            | `_hitBox`                                                                                           |
| `Screens/MainGame/ControlsDisplay.cs`                        | `_getScreenState`                                                                                   |
| `Screens/MainGame/GameScreen.cs`                             | `_game`, `_buildingComponents`                                                                      |
| `Screens/MainGame/Player.cs`                                 | `_soundSpeed`                                                                                       |
| `Screens/Title/TitleBanner.cs`                               | `_position`, `_scale`                                                                               |
| `Screens/Title/TitleScreen.cs`                               | `_buttonsWithContinue`, `_buttonGroup`                                                              |
| `Screens/WinScreen/WinProgressBar.cs`                        | `_outlineBounds`, `_barBounds`                                                                      |
| `Screens/WinScreen/WinDisplay.cs`                            | `_backgroundBounds`, `_text`                                                                        |

### Requirement 4 - regions (renamed or merged only; no members were moved)

| Fix                                                                | Files                                                                                                                                                                                                           |
| ------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Override Methods` renamed to `DrawableGameComponent Methods`      | `Background.cs`, `DrawableItem.cs`, `CraftDisplay.cs`, `RecipeSelector.cs`, `RelevantItems.cs`, `ParticleSystem.cs`, `ScreenManager.cs`, `Player.cs`, `TitleCharacter.cs`, `WinProgressBar.cs`, `WinDisplay.cs` |
| `Override Methods` / `Update` renamed to `GameComponent Methods`   | `CraftHandler.cs`, `WinHandler.cs`, `InputHandler.cs`                                                                                                                                                           |
| `Properties` renamed to `Public Properties`                        | `SaveData.cs`, `Recipe.cs`, `Machine.cs`, `Item.cs`, `Building.cs`                                                                                                                                              |
| `List` renamed to `Private Fields`                                 | `Recipes.cs`, `Machines.cs`, `Items.cs`                                                                                                                                                                         |
| Four `Handle ...` regions merged into one `Private Methods` region | `InputHandler.cs`                                                                                                                                                                                               |
| `Private Fields` region added, `Draw` renamed to `Game Methods`    | `FactoryGame.cs`                                                                                                                                                                                                |
| Empty `Private Methods` region removed                             | `WinDisplay.cs`                                                                                                                                                                                                 |

### Requirement 5 - comments (existing comments completed; no new comments were written)

| File                                               | Fix                                                                                            |
| -------------------------------------------------- | ---------------------------------------------------------------------------------------------- |
| `Types/Machine.cs`                                 | Filled in the three empty constructor `<param>` tags.                                          |
| `Components/Tilemap.cs`                            | Filled in the empty `gameTime` tag on `Update`.                                                |
| `Screens/InputHandler.cs`                          | Added the missing `<param>` tags on the constructor, `HandleMovement` and `HandleInteraction`. |
| `Screens/ScreenManager.cs`                         | Added the missing `onToggleMusic` tag on the constructor.                                      |
| `Screens/MainGame/GameScreen.cs`                   | Added the missing `getScreenState` tag on the constructor.                                     |
| `Components/Machines/PopUpDisplay/CraftDisplay.cs` | Added the missing `getCraftingInfo` and `moveItems` tags on the constructor.                   |
| `Screens/Crafting/CraftHandler.cs`                 | Removed the `<param>` tag for `updateDisplayInfo`, a parameter that no longer exists.          |

### Requirement 6 - delegates

| File                                               | Fix                                                              |
| -------------------------------------------------- | ---------------------------------------------------------------- |
| `Components/Machines/PopUpDisplay/CraftDisplay.cs` | Removed `UpdateDisplayInfoDelegate`. It was never used anywhere. |

### Requirement 7 - duplicate code (behavior unchanged)

| File                                      | Fix                                                                                                               |
| ----------------------------------------- | ----------------------------------------------------------------------------------------------------------------- |
| `Components/Tilemap.cs`                   | `Update` repeated the tile loop from `CanMineIronOre`; it now calls `CanMineIronOre(GameData.PlayerHitBox)`.      |
| `Screens/MainGame/GameData.cs`            | `NewGame` rebuilt the same `SaveData` as `SaveGame`; it now calls `SaveGame()`.                                   |
| `Components/ButtonClasses/ButtonGroup.cs` | The constructor repeated the button-building loop from `SetButtons`; it now calls `SetButtons(labelsAndActions)`. |

### Other fixes (not in the requirements)

| File                                                                                                            | Fix                                                                                                                                                       |
| --------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Screens/Crafting/CraftButton.cs`                                                                               | `Draw` created a new `Texture2D` every frame and never disposed it. The texture is now created once in `LoadContent`.                                     |
| `CollisionHandler.cs`, `Tilemap.cs`, `DrawableItem.cs`, `CraftDisplay.cs`, `ProcessHandler.cs`, `GameScreen.cs` | Removed unused `using` statements.                                                                                                                        |
| `Components/Machines/PopUpDisplay/MachineScreen.cs`                                                             | `protected void setComponents()` renamed to `private void SetComponents()` (it sits in the `Private Methods` region and is only called inside the class). |
| `CraftButton.cs`, `CraftDisplay.cs`                                                                             | Local variable `_labelSize` renamed to `labelSize` (the underscore made it look like a field).                                                            |
| `Screens/MainGame/GameScreen.cs`                                                                                | `MiningParticles { get; private set; }` changed to `{ get; }` (only set in the constructor).                                                              |
| `MusicPlayer.cs`                                                                                                | Added the missing blank line between the `using` block and the namespace.                                                                                 |

Worth a quick play-test, since they touch running logic: the three dedupes above (mining prompt, New Game save, menu buttons) and the Craft button.

---

## 4. Still to fix - overview

`X` = breaks the requirement. Requirements 1 and 3 are not shown because every file now passes them.
In the Delegates column, **custom** = declares or uses a custom `delegate` type, **Action/Func** = only uses `Action`/`Func`.

| File                                                                                                                        | 2 Constants | 4 Regions | 5 Comments | 6 Delegates | 7 Duplicates |
| --------------------------------------------------------------------------------------------------------------------------- | :---------: | :-------: | :--------: | :---------: | :----------: |
| [MusicPlayer.cs](MusicPlayer.cs)                                                                                            |      X      |           |            |             |              |
| [CollisionHandler.cs](CollisionHandler.cs)                                                                                  |             |     X     |            |             |              |
| [Data/Recipes.cs](Data/Recipes.cs)                                                                                          |             |           |            |             |      X       |
| [Components/Character.cs](Components/Character.cs)                                                                          |      X      |           |            |             |      X       |
| [Components/DrawableItem.cs](Components/DrawableItem.cs)                                                                    |             |           |            |             |      X       |
| [Components/MachineBuilding.cs](Components/MachineBuilding.cs)                                                              |             |           |     X      |             |      X       |
| [Components/ButtonClasses/Button.cs](Components/ButtonClasses/Button.cs)                                                    |             |           |            | Action/Func |              |
| [Components/ButtonClasses/ButtonGroup.cs](Components/ButtonClasses/ButtonGroup.cs)                                          |             |           |            | Action/Func |      X       |
| [Components/Machines/CraftingBench.cs](Components/Machines/CraftingBench.cs)                                                |      X      |           |            |             |              |
| [Components/Machines/DrawableBuilding.cs](Components/Machines/DrawableBuilding.cs)                                          |             |           |            |             |      X       |
| [.../PopUpDisplay/CraftDisplay.cs](Components/Machines/PopUpDisplay/CraftDisplay.cs)                                        |      X      |           |            |   custom    |      X       |
| [.../PopUpDisplay/MachineScreen.cs](Components/Machines/PopUpDisplay/MachineScreen.cs)                                      |      X      |           |            |   custom    |              |
| [.../InventoryDisplay/CraftInventoryDisplay.cs](Components/Machines/PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs) |             |           |            |   custom    |              |
| [.../InventoryDisplay/RelevantItems.cs](Components/Machines/PopUpDisplay/InventoryDisplay/RelevantItems.cs)                 |      X      |           |            |   custom    |      X       |
| [.../RecipeSelector/RecipeItem.cs](Components/Machines/PopUpDisplay/RecipeSelector/RecipeItem.cs)                           |      X      |           |            |             |      X       |
| [.../RecipeSelector/RecipeSelector.cs](Components/Machines/PopUpDisplay/RecipeSelector/RecipeSelector.cs)                   |      X      |           |            |   custom    |      X       |
| [ParticleClasses/HandMiningParticleSystem.cs](ParticleClasses/HandMiningParticleSystem.cs)                                  |      X      |           |            |             |              |
| [Screens/InputHandler.cs](Screens/InputHandler.cs)                                                                          |      X      |           |            | Action/Func |      X       |
| [Screens/PauseScreen.cs](Screens/PauseScreen.cs)                                                                            |      X      |           |            |   custom    |              |
| [Screens/ScreenManager.cs](Screens/ScreenManager.cs)                                                                        |             |           |            |   custom    |      X       |
| [Screens/Assembler/AssemblerHandler.cs](Screens/Assembler/AssemblerHandler.cs)                                              |             |           |            | Action/Func |      X       |
| [Screens/Assembler/AssemblerScreen.cs](Screens/Assembler/AssemblerScreen.cs)                                                |             |           |            |   custom    |      X       |
| [Screens/Crafting/CraftButton.cs](Screens/Crafting/CraftButton.cs)                                                          |      X      |           |            | Action/Func |      X       |
| [Screens/Crafting/CraftHandler.cs](Screens/Crafting/CraftHandler.cs)                                                        |             |           |            |             |      X       |
| [Screens/Crafting/CraftingScreen.cs](Screens/Crafting/CraftingScreen.cs)                                                    |             |           |            |   custom    |      X       |
| [Screens/MainGame/ControlsDisplay.cs](Screens/MainGame/ControlsDisplay.cs)                                                  |      X      |           |            | Action/Func |      X       |
| [Screens/MainGame/GameData.cs](Screens/MainGame/GameData.cs)                                                                |      X      |     X     |     X      |             |              |
| [Screens/MainGame/GameScreen.cs](Screens/MainGame/GameScreen.cs)                                                            |      X      |           |            | Action/Func |      X       |
| [Screens/MainGame/InventoryDisplay.cs](Screens/MainGame/InventoryDisplay.cs)                                                |      X      |           |            |             |              |
| [Screens/MainGame/Player.cs](Screens/MainGame/Player.cs)                                                                    |      X      |           |            |             |      X       |
| [Screens/Title/TitleBanner.cs](Screens/Title/TitleBanner.cs)                                                                |      X      |           |            |             |              |
| [Screens/Title/TitleCharacter.cs](Screens/Title/TitleCharacter.cs)                                                          |      X      |           |            |             |      X       |
| [Screens/Title/TitleScreen.cs](Screens/Title/TitleScreen.cs)                                                                |      X      |           |            |   custom    |              |
| [Screens/WinScreen/WinDisplay.cs](Screens/WinScreen/WinDisplay.cs)                                                          |      X      |           |            |             |      X       |
| [Screens/WinScreen/WinHandler.cs](Screens/WinScreen/WinHandler.cs)                                                          |             |           |            |   custom    |      X       |
| [Screens/WinScreen/WinProgressBar.cs](Screens/WinScreen/WinProgressBar.cs)                                                  |      X      |           |            |             |      X       |
| [Screens/WinScreen/WinScreen.cs](Screens/WinScreen/WinScreen.cs)                                                            |             |           |            |   custom    |              |

---

## 5. Still to fix - details per file

Codes such as **D3** refer to the shared duplicates listed in section 6.

### Root

#### [MusicPlayer.cs](MusicPlayer.cs)

- **Constants:** the volume `0.08f` is set inside `Initialize`.

#### [CollisionHandler.cs](CollisionHandler.cs)

- **Regions:** no regions. All three methods belong in `Public Methods`.

### Data

#### [Data/Recipes.cs](Data/Recipes.cs)

- **Duplicates (minor):** each bench recipe and its machine twin repeat identical input and output lists.

### Components

#### [Components/Character.cs](Components/Character.cs)

- **Constants:** the animation timing numbers (`0.2 * 100 / 140`, `140.0`) are written inside `SetAnimationSpeed`.
- **Duplicates:** D7.

#### [Components/DrawableItem.cs](Components/DrawableItem.cs)

- **Duplicates (minor):** the icon-centering line appears in both `Update` and `SetIconProperties`.

#### [Components/MachineBuilding.cs](Components/MachineBuilding.cs)

- **Comments:** none on the new private method `SetItems`.
- **Duplicates:** D5 (in `MoveItemsToInventory`).

#### [Components/ButtonClasses/Button.cs](Components/ButtonClasses/Button.cs)

- **Delegates (Action/Func):** `Action` click callback.

#### [Components/ButtonClasses/ButtonGroup.cs](Components/ButtonClasses/ButtonGroup.cs)

- **Delegates (Action/Func):** `Dictionary<string, Action>`.
- **Duplicates (minor):** `88` repeats `Button.ButtonHeightRaw`.

#### [Components/Machines/CraftingBench.cs](Components/Machines/CraftingBench.cs)

- **Constants (minor):** the bench size in tiles (`3` and `2`) is written inside the constructor.

#### [Components/Machines/DrawableBuilding.cs](Components/Machines/DrawableBuilding.cs)

- **Duplicates (minor):** `TileSize = 16` repeats the tile size in `Tilemap.TileSize`.

#### [Components/Machines/PopUpDisplay/CraftDisplay.cs](Components/Machines/PopUpDisplay/CraftDisplay.cs)

- **Constants:** placeholder text `"Iron Ingots"` in the constructor; layout numbers in `SetBounds` and `SetItems`; `resultSize = 60` is declared in both `SetItems` and `UpdateItems`; label offset `10` twice.
- **Delegates (custom):** `GetCraftingInfoDelegate`, `MoveItemsDelegate`.
- **Duplicates:** the ingredient loop and result loop in `SetItems` are near-identical; the label position is calculated in both `LoadContent` and `Update`; D3.

#### [Components/Machines/PopUpDisplay/MachineScreen.cs](Components/Machines/PopUpDisplay/MachineScreen.cs)

- **Constants:** `(1000, 400)`, `8`, `300`, `16` in `InitializeBounds`; `padding: 8` and `0.4f` in `SetComponents`.
- **Delegates (custom):** declares `SetSelectedRecipeDelegate`, `GetSelectedRecipeIndexDelegate`, `GetCraftingInfoDelegate`, `MoveItemsDelegate`.

#### [Components/Machines/PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs](Components/Machines/PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs)

- **Delegates (custom):** constructor takes `GetCraftingInfoDelegate` and `MoveItemsDelegate`.

#### [Components/Machines/PopUpDisplay/InventoryDisplay/RelevantItems.cs](Components/Machines/PopUpDisplay/InventoryDisplay/RelevantItems.cs)

- **Constants:** label offset `24` in the constructor.
- **Delegates (custom):** `GetCraftingInfoDelegate`, `MoveItemsDelegate`.
- **Duplicates:** the grid-position block and the visibility check appear in both `SetItems` and `UpdateItems`; D5.

#### [Components/Machines/PopUpDisplay/RecipeSelector/RecipeItem.cs](Components/Machines/PopUpDisplay/RecipeSelector/RecipeItem.cs)

- **Constants:** `_fontScale = 0.8f` is a field assigned in `LoadFont`; `32`, `40`, `4`, `16` in the constructor and load methods.
- **Duplicates:** D3.

#### [Components/Machines/PopUpDisplay/RecipeSelector/RecipeSelector.cs](Components/Machines/PopUpDisplay/RecipeSelector/RecipeSelector.cs)

- **Constants:** `4`, `8`, `40`, `44` in `InitializeRecipeItems`.
- **Delegates (custom):** `SetSelectedRecipeDelegate`, `GetSelectedRecipeIndexDelegate`.
- **Duplicates:** D3.

### ParticleClasses

#### [ParticleClasses/HandMiningParticleSystem.cs](ParticleClasses/HandMiningParticleSystem.cs)

- **Constants:** values are assigned inside `InitializeConstants`; tuning numbers and colors inside `InitializeParticle`.

### Screens

#### [Screens/InputHandler.cs](Screens/InputHandler.cs)

- **Constants:** scroll notch `120f` in `HandleZoom`; particle offsets `0.75f` and `0.25f` in `HandleInteraction`.
- **Delegates (Action/Func):** four callback fields.
- **Duplicates:** D5 (twice), D6.

#### [Screens/PauseScreen.cs](Screens/PauseScreen.cs)

- **Constants:** button count `3`.
- **Delegates (custom):** `ExitGameDelegate` (plus `Action`).

#### [Screens/ScreenManager.cs](Screens/ScreenManager.cs)

- **Delegates (custom):** declares `PlayGameDelegate` and `ExitGameDelegate` (plus `Action` parameters).
- **Duplicates:** `GetScreensToUpdate` and `GetScreensToDraw` are identical except for the `Paused` case.

#### [Screens/Assembler/AssemblerHandler.cs](Screens/Assembler/AssemblerHandler.cs)

- **Delegates (Action/Func):** `Func<MachineBuilding>`.
- **Duplicates:** `howMany == "all" ? ... : ...` four times in `MoveItems`; the same machine null-check opens every method; D5.

#### [Screens/Assembler/AssemblerScreen.cs](Screens/Assembler/AssemblerScreen.cs)

- **Delegates (custom):** all four `MachineScreen` delegates.
- **Duplicates:** D2.

#### [Screens/Crafting/CraftButton.cs](Screens/Crafting/CraftButton.cs)

- **Constants:** `300`, `75`, the button color, and `"CRAFT"` (twice).
- **Delegates (Action/Func):** `Action` callback.
- **Duplicates:** D3.

#### [Screens/Crafting/CraftHandler.cs](Screens/Crafting/CraftHandler.cs)

- **Duplicates:** the input loop and output loop are identical in `SetRecipeItems` and again in `SyncQuantitiesWithInventory`; the same three-timer reset is in `ToggleCrafting` and `SetSelectedRecipe`; D5.

#### [Screens/Crafting/CraftingScreen.cs](Screens/Crafting/CraftingScreen.cs)

- **Delegates (custom):** all four `MachineScreen` delegates (plus `Action`).
- **Duplicates:** D2.

#### [Screens/MainGame/ControlsDisplay.cs](Screens/MainGame/ControlsDisplay.cs)

- **Constants:** `10`, `30`, `20` in `Draw`.
- **Delegates (Action/Func):** `Func<ScreenManagerState>`.
- **Duplicates:** `controlType == ControlType.Gamepad ? ... : ...` is repeated for every control text.

#### [Screens/MainGame/GameData.cs](Screens/MainGame/GameData.cs)

- **Constants:** the defaults `12` and `200` are written in the property initializers and again in `NewGame`; sprite size `(16, 23)`; the starting building tiles and `orientation: 0` (a number instead of a `BuildingDirectionFrame` name) in `NewGame`.
- **Regions:** uses `Game Properties`, `Player Properties`, `Drawing Properties`, `Storage Methods` instead of `Public Properties` / `Public Methods`.
- **Comments:** none on `ObjectHitBoxes`, `Buildings`.

#### [Screens/MainGame/GameScreen.cs](Screens/MainGame/GameScreen.cs)

- **Constants:** particle limit `100` in the constructor.
- **Delegates (Action/Func):** `Func<ScreenManagerState>`.
- **Duplicates:** `Draw` has two near-identical loops.

#### [Screens/MainGame/InventoryDisplay.cs](Screens/MainGame/InventoryDisplay.cs)

- **Constants:** `(10, 10)` and line height `30` in `Draw`.

#### [Screens/MainGame/Player.cs](Screens/MainGame/Player.cs)

- **Constants:** `0.4 * 100 / 140` and `140.0` in the constructor; `0.25f` and `-0.125f` in `PlayWalkingSound`.
- **Duplicates:** D7.

#### [Screens/Title/TitleBanner.cs](Screens/Title/TitleBanner.cs)

- **Constants:** `_scale = 0.4f` is set in the constructor and `0.4f` is typed again in `GetHeight`; texture size `1147` and `193`.

#### [Screens/Title/TitleCharacter.cs](Screens/Title/TitleCharacter.cs)

- **Constants:** `_directionTimer = 2`, `_directionChangeInterval = 3.0`, speed range `50` to `201`, `Scale = 2f` in the constructor; character count `16` in `GetCharacter`.
- **Duplicates:** D6.

#### [Screens/Title/TitleScreen.cs](Screens/Title/TitleScreen.cs)

- **Constants:** spacing `8` (twice) and button count `3` in the constructor.
- **Delegates (custom):** `PlayGameDelegate` (plus `Action`).

#### [Screens/WinScreen/WinDisplay.cs](Screens/WinScreen/WinDisplay.cs)

- **Constants:** `"You Win!"` (constructor and `GetButtonYPosition`); `padding = 16` and button count `4` in two methods; `0.1f` and `0.8f` in the constructor.
- **Duplicates:** the same layout math is in `GetButtonYPosition` and `LoadContent`; D3.

#### [Screens/WinScreen/WinHandler.cs](Screens/WinScreen/WinHandler.cs)

- **Delegates (custom):** `SetVisibilityDelegate`.
- **Duplicates:** D8.

#### [Screens/WinScreen/WinProgressBar.cs](Screens/WinScreen/WinProgressBar.cs)

- **Constants:** layout numbers `16`, `30`, `2`, `4` in the constructor.
- **Duplicates:** D8; the `"Smart Plates: x/y"` text is built in two places; D3.

#### [Screens/WinScreen/WinScreen.cs](Screens/WinScreen/WinScreen.cs)

- **Delegates (custom):** declares `SetVisibilityDelegate`, uses `ExitGameDelegate` (plus `Action`).

---

## 6. Duplicate code shared between files

D1 and D4 have been resolved since the first review. Their rows are kept so the other codes do not change.

| Code | What is duplicated                                                                        | Files                                                                                                                                                                | Suggested fix                                                               |
| ---- | ----------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------- |
| D1   | Fields, `LoadContent`, the interaction-range check in `Update`, and the highlight drawing | `Assembler.cs`, `CraftingBench.cs`                                                                                                                                   | **Resolved** - both now inherit from `DrawableBuilding`.                    |
| D2   | The same fields and the same four overrides                                               | `AssemblerScreen.cs`, `CraftingScreen.cs`                                                                                                                            | Move them into `MachineScreen` (see the delegate note in section 7).        |
| D3   | Creating a 1x1 white pixel texture                                                        | `CraftDisplay.cs`, `RecipeItem.cs`, `RecipeSelector.cs`, `CraftButton.cs`, `WinDisplay.cs`, `WinProgressBar.cs` (and `Background.cs`, which exists for this purpose) | Use `Background`, or one shared pixel texture.                              |
| D4   | Keyboard/gamepad menu navigation with wrap-around and "was pressed" tracking              | `ButtonGroup.cs`, `RecipeSelector.cs`, `RelevantItems.cs`                                                                                                            | **Resolved** - all three now call `MenuNavigation.TryMoveIndex`.            |
| D5   | Inventory add and lookup (`ContainsKey`, set to 0, then add or read)                      | `InputHandler.cs`, `MachineBuilding.cs`, `CraftHandler.cs`, `AssemblerHandler.cs`, `RelevantItems.cs`, `WinProgressBar.cs`, `WinHandler.cs`                          | `GameData.AddToInventory(id, amount)` and `GameData.GetInventoryCount(id)`. |
| D6   | Turning a direction vector into a `CharacterDirectionFrame`                               | `InputHandler.cs`, `TitleCharacter.cs`                                                                                                                               | One helper, for example on `Character`.                                     |
| D7   | The speed-based timing formula                                                            | `Character.cs` (`SetAnimationSpeed`), `Player.cs` (constructor)                                                                                                      | One method taking the base interval.                                        |
| D8   | The target amount `50` and the `smartPlate` count lookup                                  | `WinProgressBar.cs`, `WinHandler.cs`                                                                                                                                 | One shared constant and D5's lookup.                                        |

---

## 7. Other suggested changes (not in the requirements)

None of these were changed. The "possible bugs" come from reading the code, not from running the game.

### Possible bugs

| File                                               | Issue                                                                                                                                                                                                                                                         |
| -------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `Screens/InputHandler.cs`                          | `Update` returns early when the screen is not `Idle`, before the previous mouse/keyboard/gamepad states are saved. While paused or in a menu, F10 would toggle the music every frame it is held, and the control-type detection compares against stale input. |
| `Components/Machines/PopUpDisplay/CraftDisplay.cs` | `_previousKeyboardState` and `_previousGamePadState` are never assigned, so the B / Backspace "take all" check fires every frame the button is held.                                                                                                          |
| `Components/Machines/PopUpDisplay/CraftDisplay.cs` | In `UpdateItems`, result items are updated with `numberOfItem: QuantityRequired, numberRequired: QuantityAvailable` - the reverse of the ingredients and of `SetItems`. Check which is intended.                                                              |
| `Components/Character.cs`                          | The constructor calculates `_animationSpeed` while `_speed` is still 0, which gives infinity. It only becomes correct once a subclass sets `Speed`.                                                                                                           |
| `CraftDisplay.cs`, `RelevantItems.cs`              | `SetItems` builds new `DrawableItem`s (each with its own `SpriteBatch` and textures) on every recipe change and never disposes the old ones.                                                                                                                  |
| `Tilemap.cs`, `ButtonGroup.cs`                     | `_spriteBatch` is `static` but is re-created by every instance in `LoadContent`.                                                                                                                                                                              |
| `Screens/MainGame/ControlsDisplay.cs`              | `Draw` calls `Update`, so the text is rebuilt twice per frame whenever the screen is also being updated.                                                                                                                                                      |
| `Screens/ScreenManager.cs`                         | `HandleExitGame` calls `Game.Exit()` and then keeps running the exit-to-menu code.                                                                                                                                                                            |
| `Screens/InputHandler.cs`                          | Debug cheat still present: holding Y adds Smart Plates.                                                                                                                                                                                                       |

### Unused code (confirmed by searching the workspace)

- `Screens/ScreenState.cs` - the `ScreenState` enum is never referenced.
- `Data/Machines.cs` and `Types/Machine.cs` - never referenced outside their own files.
- `Types/Item.cs` - the `Item(KeyValuePair<string, int>)` constructor (its comment also describes a different parameter).
- `Data/Recipes.cs` - `Get()`, `Get(int)`, `GetForItemAsInput`, `GetForItemAsOutput`, `GetImageIndex(string)`. `Data/Items.cs` - `Get()`, `Get(int)`.
- `DrawableItem.IsVisible` and `CraftHandler.Recipes`.
- `AssemblerHandler` extends `GameComponent` but has no `Update`.
- Commented-out hit-box drawing in `Character.Draw`.

### Design and naming

- **Removing the delegates:** the four `MachineScreen` delegates could become one interface (for example `IMachineHandler` with `SetSelectedRecipe`, `GetSelectedRecipeIndex`, `GetCraftingInfo`, `MoveItems`) implemented by `CraftHandler` and `AssemblerHandler`. That removes the delegates and D2 together. `SetVisibilityDelegate` is not needed if `WinHandler` holds the two components and sets `Visible` directly.
- **Magic strings:** interactions and building orientation are now enums. Still text: `"all"`/`"one"`, `"x"`/`"y"`, screen names, the `Button` text-color keys (`"Default"`, `"Hover"`, `"Clicked"`), and item and machine ids. The crafting bench is `"craftingBench"` in `ScreenManager`/`InputHandler` but `"bench"` in the recipes.
- **Folder and namespace mismatches:** `Screens/Assembler` is `Screens.AssemblerClasses`; `Screens/WinScreen` is `Screens.WinScreenClasses`; the `RecipeSelector` and `InventoryDisplay` folders use the `PopUpDisplay` namespace; `MachineBuilding` (data) lives in `Components` and `MachineScreen` (a screen) lives under `Components`.
- **Enums outside `Types/Enums.cs`:** `ScreenManagerState` (`ScreenManager.cs`), `ControlType` (`GameData.cs`), `RecipeInteraction` (`RecipeItem.cs`).
- **Naming:** `GetGetSelectedRecipeIndex` / `GetGetCraftingInfo`; `Hitbox` vs `HitBox`; `smartPlatesTargetAmount` is camelCase; `ParticleSystem` private fields have no `_` prefix; `RelevantItems._hoveredRecipeIndex` holds an item index; `Recipe.Item` and `Types.Item` share a name; the protected field `DrawableBuilding._sourceRectangle` uses the private-field `_` prefix; the constant `PlayerInteraction` in `Assembler` and `CraftingBench` has the same name as its type.
- **`Recipe.Item` constructors:** the `int?` overload means every recipe passes a trailing `null`. A single constructor with `quantityAvailable = 0` would shorten `Recipes.cs`.
- **Exceptions as control flow:** `CraftHandler.ValidateCraftingAvailability` throws and the callers catch and print. A `bool` return would be simpler.
- **`new Random()`** is created on each call in `ParticleSystem`, `HandMiningParticleSystem` and `TitleCharacter`; `Random.Shared` avoids that.
- **Class summaries missing:** `FactoryGame`, `Recipe`, `ProcessHandler`, `DrawableItem`, `Background`, `MachineScreen`, `RecipeSelector`, `RecipeItem`, `RelevantItems`, `AssemblerScreen`, `AssemblerHandler`, `CraftingScreen`, `TitleScreen`, `WinScreen`, `WinDisplay`, `WinHandler`, `WinProgressBar`.
- **Out-of-date comments:** `Tilemap.CanMineIronOre` mentions a method that does not exist; `CraftDisplay` still describes "hits"; `CraftHandler.ToggleCrafting` says it throws but it catches; `Character.LoadContent` mentions a sound effect; `Recipes.GetForItemAsInput` says "input or output". New since the first review: `Building.Orientation` and its constructor still describe `"horizontal"`/`"vertical"` text and an optional value; `GameData.PlayerInteraction` says "represented as a string"; `SaveData` and `GameData` call the direction type `Direction`; `DrawableItem.IsVisible` says "Gets or sets" but is get-only; the summaries on `DrawableItem.SetNumberDisplayProperties` and `DrawableItem.DrawIcon` stop mid-sentence.

---

## 8. Files with nothing left to fix

`Program.cs`, `FactoryGame.cs`, `FileManager.cs`, `Types/SaveData.cs`, `Types/Recipe.cs`, `Types/Machine.cs`, `Types/Item.cs`, `Types/Enums.cs`, `Types/Building.cs`, `Data/Machines.cs`, `Data/Items.cs`, `Components/Background.cs`, `Components/Tilemap.cs`, `Components/MenuNavigation.cs`, `Components/Machines/Assembler.cs`, `ParticleClasses/ParticleSystem.cs`, `ParticleClasses/Particle.cs`, `Screens/Screen.cs`, `Screens/ScreenState.cs`, `Screens/MainGame/ProcessHandler.cs`, `Screens/Title/SpriteCollisionHandler.cs`

Nine of these are new to the list since the first review: `Types/Recipe.cs`, `Background.cs`, `Tilemap.cs`, `Assembler.cs`, `ParticleSystem.cs`, `Screen.cs`, `ProcessHandler.cs`, `SpriteCollisionHandler.cs`, and the new file `MenuNavigation.cs`.

Some of these appear under "Unused code" in section 7.
