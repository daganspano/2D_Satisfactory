# 2D_Satisfactory

As Satisfactory is a 3D rendition of Factorio, it has some differing game mechanics that would be fun to experiment with in 2D.

## Instructions

The game runs in borderless full screen at your display's resolution. While in a game, the controls you can currently use are listed in the bottom left of the screen. The list changes with the screen you are on and the input device you last used (mouse, keyboard, or gamepad).

### Exiting

- Title Screen: click the "Exit" `Button`.
- Main Game: press `Esc` on the keyboard or `Start` on the gamepad, then click the "Exit to Desktop" `Button`.

### Title Screen

- Click the "Continue" `Button` to continue your previous game.
- Click the "Start" or "Restart" `Button` to begin a new game (Will remove the previous game save).
- Click the "Exit" `Button` to close the game.
- Watch the `TitleCharacter`s bounce around the screen and collide with one another and the screen borders.

### Game Screen

- Stand on the iron ore deposit and hold the interact button to collect iron ore.
- Stand next to the crafting bench or the assembler and press the interact button to open its menu. The area around a machine is highlighted when you are in range.
- Craft 50 Smart Plates to win. The progress bar at the top of the screen shows your progress.
- The game keeps running while the inventory or a machine menu is open. Only the pause menu pauses it.

| Action                              | Mouse                  | Keyboard           | Gamepad                      |
| ----------------------------------- | ---------------------- | ------------------ | ---------------------------- |
| Move                                |                        | WASD or Arrow Keys | Left Stick                   |
| Zoom in / out                       | Scroll Wheel Up / Down |                    | Right Trigger / Left Trigger |
| Mine iron ore                       |                        | E (Hold)           | X (Hold)                     |
| Open a machine menu                 |                        | E                  | X                            |
| Open the inventory                  |                        | Tab                | Back/View                    |
| Open the pause menu                 |                        | Esc                | Start                        |
| Pause / resume the music            |                        | F10                |                              |
| Add Smart Plates (testing shortcut) |                        | Y (Hold)           |                              |

### Inventory Screen

- Shows every item in the player's inventory and how many of each there are.
- Keep an item selected for half a second to see its name.

| Action         | Mouse         | Keyboard           | Gamepad                                        |
| -------------- | ------------- | ------------------ | ---------------------------------------------- |
| Select an item | Hovering Over | Left / Right Arrow | D-Pad Left / Right or Right Stick Left / Right |
| Close          |               | Tab or Esc         | Back/View or Start                             |

### Crafting Screen

- The crafting bench's recipes are listed on the left and the selected recipe is shown in the center.
- Crafting will not start if there aren't enough ingredients in the players inventory.
- The panel on the right shows the "Relevant Items" (the items in the players inventory used by the selected recipe) and "All Items" (the whole inventory). Hover over an item for half a second to see its name.

| Action                | Mouse                         | Keyboard                        | Gamepad                                 |
| --------------------- | ----------------------------- | ------------------------------- | --------------------------------------- |
| Change recipe         | Left Click a recipe           | W / S or Left-Shift + Tab / Tab | D-Pad Up / Down or Left Stick Up / Down |
| Start / stop crafting | Left Click the "CRAFT" button | Space                           | A                                       |
| Close                 |                               | Esc                             | Start                                   |

### Assembler Screen

- The layout is the same as the crafting screen, without the "CRAFT" button.
- Selecting a different recipe returns any items in the assembler to the players inventory.
- The assembler crafts automatically while it has enough ingredients, even while the menu is closed. Its sprite is animated while it is crafting.

| Action                                     | Mouse                  | Keyboard                        | Gamepad                                        |
| ------------------------------------------ | ---------------------- | ------------------------------- | ---------------------------------------------- |
| Change recipe                              | Left Click a recipe    | W / S or Left-Shift + Tab / Tab | D-Pad Up / Down or Left Stick Up / Down        |
| Select a relevant item                     | Hovering Over          | Left / Right Arrow              | D-Pad Left / Right or Right Stick Left / Right |
| Move all of the item into the assembler    | Left Click the item    | Enter                           | Y                                              |
| Move one of the item into the assembler    | Right Click the item   | Space                           | RB                                             |
| Take all of the results from the assembler | Left Click the result  | Backspace                       | B                                              |
| Take one result from the assembler         | Right Click the result |                                 |                                                |
| Close                                      |                        | Esc                             | Start                                          |

### Win Screen

- Shown once there are 50 Smart Plates in the players inventory.
- Click the "Continue" `Button` to close it and keep playing.
- Click the "Restart" `Button` to begin a new game (Will remove the previous game save).
- Click the "Exit to Menu" `Button` to return to the title screen.
- Click the "Exit to Desktop" `Button` to exit the game.

### Pause Menu

- Click the "Resume" `Button`, or press `Esc` on the keyboard or `Start` on the gamepad, to close the pause menu and continue playing.
- Click the "Exit to Menu" `Button` to return to the title screen.
- Click the "Exit to Desktop" `Button` to exit the game.

### Interacting with buttons

- Idle state: the button is not selected.
- Hover state: the button is selected.
- Pressed state: the button is clicked.

| Action     | Mouse         | Keyboard                     | Gamepad                       |
| ---------- | ------------- | ---------------------------- | ----------------------------- |
| Cycle up   | Hovering Over | Up Arrow or Left-Shift + Tab | Left Stick Up or D-Pad Up     |
| Cycle down | Hovering Over | Down Arrow or Tab            | Left Stick Down or D-Pad Down |
| Click      | Left Click    | Enter                        | A                             |

---

## 1.0.0 (Final Project)

### Assets Added / Removed

#### Sprites

- `assembler_atlas.png` (Added): The assembler, as 64x80 frames. One idle frame and the frames of its crafting animation.
- `crafting_bench_atlas.png` (Added): The crafting bench in each of its four orientations.

### Classes Modified / Added / Removed

During this project, `Data.cs` was split into the `Data` and `Types` folders, and a clean-up pass was made over most of the code.

- General clean-up (Most files): `using` statements are sorted, constants are at the top of each class, private fields are `readonly` where possible, each class is split into regions, and missing comments were added. `CleanUp.md` tracks what is left. Files that only had this clean-up are not listed below.
- `Data.cs` (Removed): Split into `Data/Items.cs`, `Data/Machines.cs`, `Data/Recipes.cs`, and the classes in `Types`.
- `FactoryGame.cs` (Modified):
  - The game is now borderless full screen at the display's resolution (Previously a 1280x720 window).
  - Now gives `ScreenManager` a callback for toggling the music.
- `FileManager.cs` (Modified): `SaveData` has been moved to `Types/SaveData.cs`.
- `MusicPlayer.cs` (Modified):
  - Added `ToggleMusic`, which pauses and resumes the music. It no longer reads the keyboard itself.
  - The music is now loaded in `Initialize` instead of the constructor.
  - `SongState` has been moved to `Types/Enums.cs` and `setMusicPlayerStateDelegate` has been removed.

#### Data

- `Items.cs` (Added): Holds the item definitions and `Get` methods to look them up (Previously in `Data.cs`).
- `Machines.cs` (Added): Holds the machine definitions and `Get` methods to look them up (Previously in `Data.cs`).
- `Recipes.cs` (Added): Holds the recipe definitions and the `Get`, `GetForMachine`, `GetForItemAsInput`, `GetForItemAsOutput`, and `GetImageIndex` methods (Previously in `Data.cs`).

#### Types

- `Building.cs` (Added): Moved from `Data.cs`. `Orientation` is now a `BuildingDirectionFrame` instead of text.
- `Enums.cs` (Added): Holds `SongState`, `PlayerInteraction`, `AnimationFrame`, `CharacterDirectionFrame` (Previously `DirectionFrame`), `BuildingDirectionFrame`, and `ScreenManagerState`.
- `Item.cs` (Added): Moved from `Data.cs`. Added a constructor that creates an item from its ID and quantities.
- `Machine.cs` (Added): Moved from `Data.cs`.
- `Recipe.cs` (Added): Moved from `Data.cs`.
- `SaveData.cs` (Added): Moved from `FileManager.cs`. Now also saves the `Zoom`.

#### Components

- `Background.cs` (Modified):
  - `Bounds` and `Color` are now settable properties (Previously `SetBounds` and `SetColor`).
  - Added a `doesTransform` option to draw the background in the game world instead of on the screen.
- `ButtonClasses/ButtonGroup.cs` (Modified): Keyboard and gamepad navigation now uses `MenuNavigation`.
- `Character.cs` (Modified):
  - Has been moved (Previously `CharacterClasses/Character.cs`).
  - Added `Scale`. The character is drawn scaled around its center.
  - Added `CharacterIndex` to get or set the character from the atlas.
- `CharacterClasses/FrameEnums.cs` (Removed): The enums have been moved to `Types/Enums.cs`.
- `DrawableItem.cs` (Modified):
  - Added a tooltip with the item's name, shown above the item after it has been hovered for half a second.
  - `Update` has been renamed to `UpdateState`. `Update` now times the tooltip.
  - Removed the visibility flag. Parents now only create the items they show.
- `ItemsDisplay.cs` (Added): A labeled grid of `DrawableItem`s. Shows the player's inventory by default. Items can be selected with the mouse, keyboard, or gamepad. Child classes can override `GetItems`, `HandleItemLeftClick`, and `HandleItemRightClick`.
- `MachineBuilding.cs` (Added): Moved from `Data.cs`. Added `IsProcessing`, which is true while the machine has enough ingredients to craft.
- `MenuNavigation.cs` (Added): Shared keyboard and gamepad navigation for vertical and horizontal lists, with wrap-around (`TryMoveIndex`).
- `Tilemap.cs` (Modified):
  - The map on the title screen is now drawn at twice the size.
  - Tiles are now drawn with point sampling so they stay sharp when zoomed.
  - `Update` now uses `CanMineIronOre` instead of repeating its loop.
- `Machines/DrawableBuilding.cs` (Added): An abstract base class for buildings in the game world. Loads the building's atlas, sets its hit box and interaction bounds, highlights the interaction bounds while the player is in range, and sets `GameData.InteractingBuilding` and `GameData.PlayerInteraction`.
- `Machines/Assembler.cs` (Modified): Is now a `DrawableBuilding` drawn from `assembler_atlas.png` (Previously colored hitboxes). It is animated while its machine is processing.
- `Machines/CraftingBench.cs` (Modified): Is now a `DrawableBuilding` drawn from `crafting_bench_atlas.png` (Previously colored hitboxes), using the sprite for its orientation.
- `Machines/PopUpDisplay/CraftDisplay.cs` (Modified):
  - Ingredients and results now show a hover state and tooltip.
  - Pressing `Backspace` (keyboard) or `B` (gamepad) takes all of the results.
  - Removed the unused `UpdateDisplayInfoDelegate`.
- `Machines/PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs` (Modified): Now shows an "All Items" `ItemsDisplay` below `RelevantItems`.
- `Machines/PopUpDisplay/InventoryDisplay/RelevantItems.cs` (Modified): Is now an `ItemsDisplay`, which adds keyboard and gamepad controls for selecting and moving items.
- `Machines/PopUpDisplay/RecipeSelector/RecipeSelector.cs` (Modified): Recipes can now be changed with the keyboard and gamepad through `MenuNavigation`.

#### Screens

- `InputHandler.cs` (Added):
  - Has been moved (Previously `MainGame/InputHandler.cs`) and is now owned by `ScreenManager`.
  - Now handles the basic inputs for every screen: `Esc` / `Start`, `Tab` / `Back`, and `F10`.
  - Added zooming with the scroll wheel and gamepad triggers.
  - Tracks the input device last used in `GameData.CurrentControlType`.
  - Movement, interaction, and zoom only run while no menu is open.
- `Inventory/InventoryScreen.cs` (Added): Represents the inventory screen. Shows the player's inventory in an `ItemsDisplay`.
- `Assembler/AssemblerHandler.cs` (Modified): Removed `Update`. `ProcessHandler` already updates every machine.
- `Crafting/CraftButton.cs` (Modified):
  - The gamepad button is now `A` (Previously `X`).
  - The button's texture is now created once instead of every frame.
- `Crafting/CraftHandler.cs` (Modified): Now syncs the displayed item quantities with the player's inventory every update (Bugfix).
- `MainGame/ControlsDisplay.cs` (Modified):
  - Controls are now a list in the bottom left, each with a background and the input highlighted in orange.
  - The list now changes with the open screen and the input device last used.
  - Added the zoom, inventory, pause, and machine menu controls.
- `MainGame/GameData.cs` (Modified):
  - Added `Zoom` (1x to 3x, 2x by default), which is saved and loaded. `TransformMatrix` now scales the world around the player.
  - Added `CurrentControlType` and the `ControlType` enum.
  - `PlayerInteraction` is now a `PlayerInteraction` enum instead of text.
  - `NewGame` now calls `SaveGame`.
- `MainGame/GameScreen.cs` (Modified):
  - No longer contains the `InputHandler` or `InventoryDisplay`.
  - Now exposes its `MiningParticles` for the `InputHandler`.
  - Now draws assemblers last so they are drawn over the player.
- `MainGame/InputHandler.cs` (Removed): Moved to `Screens/InputHandler.cs`.
- `MainGame/InventoryDisplay.cs` (Removed): Replaced by `Inventory/InventoryScreen.cs`.
- `MainGame/Player.cs` (Modified): The player is now scaled by `GameData.Zoom`.
- `Screen.cs` (Modified): Screens no longer have their own `ScreenState`.
- `ScreenManager.cs` (Modified):
  - Now has a single `State` (`ScreenManagerState`) that decides the screens that are updated and drawn.
  - Now owns the `InputHandler`, and has `HandleEscPressed` and `HandleTabPressed` to pause, open the inventory, and close menus.
  - Now has an `InventoryScreen`.
  - The game screen now keeps updating while the inventory or a machine menu is open.
- `ScreenState.cs` (Modified): Added `NoInput`. The enum is no longer used now that `ScreenManager` has its own state.
- `Title/TitleCharacter.cs` (Modified): Characters are now drawn at twice the size.

#### Particle Classes

- `ParticleSystem.cs` (Modified): Now draws with `GameData.TransformMatrix` so particles follow the zoom.

### UI Modifications

#### General

- The game is now borderless full screen at the display's resolution.
- Pressing `F10` now pauses and resumes the music (Previously stopped it).

#### Title Screen

- The map and the characters are now drawn at twice the size.

#### Game Screen

- The world can now be zoomed from 1x to 3x with the scroll wheel or the gamepad triggers.
- The crafting bench and assembler now have sprites instead of colored hitboxes. The area around a machine is highlighted while the player is in range.
- The assembler is animated while it is crafting.
- The controls are now a list in the bottom left that changes with the open screen and the input device last used.
- The inventory list in the top left has been removed. Use the inventory screen instead.
- The game no longer pauses while a machine menu is open.

#### Inventory Screen

- There is now an inventory screen showing every item in the player's inventory. Pressing `Tab` (keyboard) or `Back/View` (gamepad) opens and closes it.

#### Crafting Screen and Assembler Screen

- The panel on the right now also has an "All Items" display below "Relevant Items".
- Hovering over an item for half a second now shows its name.
- Recipes can now be changed, and relevant items selected and moved, with the keyboard and gamepad.
- On the crafting screen, the gamepad button to craft is now `A`.

---

## 0.7.0 (Game Project 6)

### Assets Added / Removed

#### Sprites

- `items_atlas.png` (Added): A 32x32 icon for each item.

### Classes Modified / Added / Removed

- `Data.cs` (Modified):
  - Added the Iron Plate, Iron Rod, Screws, Reinforced Iron Plate, Rotor, and Smart Plate items. Items now have an `IconIndex` into `items_atlas.png`.
  - Added the Portable Miner, Miner, Smelter, Constructor, and Assembler machines.
  - Added recipes for each item. Crafting bench recipes use hits, while automated machine recipes use time (seconds).
  - Added `Building`, which stores a building's ID, tile location, and orientation.
  - Added `MachineBuilding`, a `Building` that stores its selected recipe, input and output items, and crafting progress. Changing its recipe returns its items to the player's inventory.
  - Types now use constructors with read-only properties so they can be saved and loaded.
  - Added `GetRecipesForMachine`, `GetInputRecipesForItem`, `GetOutputRecipesForItem`, and `GetRecipeImageIndex`.
- `FactoryGame.cs` (Modified): Window size is now 1280x720.
- `FileManager.cs` (Modified):
  - `SaveData` is now a struct with a JSON constructor.
  - Now saves and loads the list of `Building`s (including machine items and progress).

#### Components

- `Background.cs` (Added): A reusable component that draws a solid color rectangle with settable bounds and color.
- `ButtonClasses/ButtonGroup.cs` (Modified):
  - Added `SetButtons` to replace the group's buttons at runtime.
  - No longer updates or draws when not `Visible`.
- `DrawableItem.cs` (Added): Draws an item slot with its icon from `items_atlas.png`, a hover state, and a quantity display (e.g. `3` or `3/6`).
- `map.csv` (Added): The tile layout of the map (now 80x45 tiles), written as one digit per tile. It is copied to the output directory on build.
- `Machines/Assembler.cs` (Added): Represents an assembler in the game world. It is currently just the interaction (blue) and collision (red) hitboxes.
- `Machines/CraftingBench.cs` (Modified):
  - Has been moved (Previously `Components/CraftingBench.cs`).
  - Is now created from `Building` data.
  - Sets `GameData.InteractingBuilding` when the player is in range.
- `Machines/PopUpDisplay/CraftDisplay.cs` (Modified):
  - Has been moved (Previously `Screens/Crafting/CraftDisplay.cs`).
  - Now shows the selected recipe's name, ingredient and result `DrawableItem`s with their quantities, and the progress bar.
  - Now gets its information from a `GetCraftingInfoDelegate` instead of being pushed updates.
  - Results can be clicked to move them into the player's inventory.
- `Machines/PopUpDisplay/MachineScreen.cs` (Added): An abstract `Screen` for machine menus. Lays out the `RecipeSelector` (left), `CraftDisplay` (center), an optional bottom display, and `CraftInventoryDisplay` (right). Child classes provide the recipes and handler delegates.
- `Machines/PopUpDisplay/InventoryDisplay/CraftInventoryDisplay.cs` (Added): The inventory panel on the right of a machine menu. Currently contains `RelevantItems`.
- `Machines/PopUpDisplay/InventoryDisplay/RelevantItems.cs` (Added): Displays the items in the player's inventory that are used by the selected recipe. Clicking an item moves it into the machine.
- `Machines/PopUpDisplay/RecipeSelector/RecipeItem.cs` (Added): A single recipe entry with an icon and name, and an idle, hover, and selected state.
- `Machines/PopUpDisplay/RecipeSelector/RecipeSelector.cs` (Added): Lists a machine's recipes and lets the player select one.
- `Tilemap.cs` (Modified):
  - Now loads the map from `map.csv` (one digit per tile or comma-separated values) instead of a hard-coded array.
  - Resets `GameData.InteractingBuilding` each update before buildings check for interaction.

#### Screens

- `Assembler/AssemblerHandler.cs` (Added): Handles the assembler menu logic, including selecting recipes, providing crafting information to the display, and moving items between the player's inventory and the assembler.
- `Assembler/AssemblerScreen.cs` (Added): Represents the assembler menu. A `MachineScreen` using `AssemblerHandler`.
- `Crafting/CraftDisplay.cs` (Removed): Moved to `Components/Machines/PopUpDisplay/CraftDisplay.cs`.
- `Crafting/CraftHandler.cs` (Modified):
  - Now supports selecting any crafting bench recipe.
  - Now provides crafting information through `GetCraftingInfo` instead of pushing it to the display.
  - The progress bar now briefly stays full when a craft completes.
- `Crafting/CraftingScreen.cs` (Modified): Is now a `MachineScreen` with the `CraftButton` as its bottom display.
- `Crafting/IronIngot.cs` (Removed): Replaced by the icons in `items_atlas.png`.
- `MainGame/ControlsDisplay.cs` (Modified): Added a case for opening the assembler menu.
- `MainGame/GameData.cs` (Modified):
  - Added a list of `Buildings` (new games start with a crafting bench and an assembler).
  - Added `InteractingBuilding`, the building the player is currently in range of.
  - Now saves and loads `Buildings`.
- `MainGame/GameScreen.cs` (Modified):
  - Added `LoadBuildings`, which creates the `CraftingBench` and `Assembler` components and their hitboxes from `GameData.Buildings`.
  - Now has a `ProcessHandler` in its components list.
  - Now takes a single `onOpenMenu` callback with the machine to open.
- `MainGame/InputHandler.cs` (Modified): Now has functionality for taking player input for opening the assembler menu.
- `MainGame/ProcessHandler.cs` (Added): Updates the crafting progress of every `MachineBuilding` so machines keep crafting while their menu is closed.
- `ScreenManager.cs` (Modified):
  - Now has an `AssemblerScreen` and `WinScreen`, and functionality to navigate to and from them.
  - Added `HandleOpenMenu` and `CloseMenu` to open and close any machine menu.
  - Now loads the buildings when a game is started.
  - The pause menu can no longer be opened from the title screen.
- `Title/TitleScreen.cs` (Modified): Added `UpdateButtonsWithContinue` so the "Continue" and "Restart" buttons are shown after exiting a game to the menu.
- `WinScreen/WinDisplay.cs` (Added): Displays the "You Win!" panel.
- `WinScreen/WinHandler.cs` (Added): Tracks whether the player has reached 50 Smart Plates and toggles between showing the progress bar and the win display.
- `WinScreen/WinProgressBar.cs` (Added): A progress bar at the top of the screen showing the number of Smart Plates out of 50.
- `WinScreen/WinScreen.cs` (Added): Contains the `WinProgressBar`, `WinDisplay`, `WinHandler`, and a `ButtonGroup` to continue, restart, or exit.

#### Particle Classes

- `ParticleSystem.cs` (Modified): Removed unneeded particle initialization in the constructor.

### UI Modifications

#### Title Screen

- After exiting a game to the menu, the buttons now update to show "Continue" and "Restart".

#### Game Screen

- The window is now 1280x720 and the map is larger (80x45 tiles). The iron ore deposit has been moved to the top left.
- There is now an assembler's interaction (blue) and collision (red) hitboxes. Overlapping the interaction hitbox will allow the player to press `E` to open the assembler menu.
- There is now a progress bar at the top of the screen tracking Smart Plates toward the goal of 50.

#### Crafting Screen

- The crafting menu now has the following below. Pressing `Esc` will exit the crafting menu.
  - A list of the crafting bench's recipes on the left. Clicking a recipe selects it.
  - A display of the selected recipe in the center, showing the ingredients (available / required), results, and a progress bar.
  - A "Relevant Items" display on the right, showing the items in the player's inventory used by the recipe.
  - The button to craft below the display.

#### Assembler Screen

- There is now an assembler menu with the same layout as the crafting menu (without the craft button). Pressing `Esc` will exit the assembler menu.
  - Left Clicking an item under "Relevant Items" moves all of it into the assembler. Right Clicking moves one.
  - Left Clicking a result moves all of it into the player's inventory. Right Clicking moves one.
  - The assembler crafts automatically while it has enough ingredients.

#### Win Screen

- Once the player has 50 Smart Plates, the progress bar is replaced by a "You Win!" panel with the following buttons:
  - Continue: closes the panel and continues the current game.
  - Restart: starts a new game.
  - Exit to Menu: returns to the title screen.
  - Exit to Desktop: exits the game.

---

## 0.6.0 (Game Project 5)

### Classes Modified / Added / Removed

- `CollisionHandler.cs` (Modified): Added `CheckCollisions` and `CheckObjectCollisions` so characters collide with object hitboxes (such as the crafting bench) in addition to the screen edges.
- `Data.cs` (Added): Holds the game's `Item`, `Machine`, and `Recipe` definitions and provides methods to look them up.
- `MusicPlayer.cs` (Modified):
  - Added a `setMusicPlayerStateDelegate` for setting the music player's state.
  - Pressing `F10` now stops the music.

#### Components

- `CraftingBench.cs` (Added): Represents a crafting bench in the game, allowing players to interact with it for crafting purposes. It is currently just the interaction (blue) and collision (red) hitboxes.

#### Screens

- `Crafting/CraftButton.cs` (Added): Represents a button in the crafting screen that allows players to initiate crafting actions. This class handles the rendering and interaction logic for the craft button, enabling players to trigger crafting when the button is pressed. It is currently the interaction hitbox (yellow).
- `Crafting/CraftDisplay.cs` (Added): Represents the display component in the crafting screen that shows the input items, output items, and progress of the crafting process.
- `Crafting/CraftHandler.cs` (Added): Handles the crafting logic for the game, including managing recipes, tracking crafting progress, and updating the display with relevant information.
- `Crafting/CraftingScreen.cs` (Added): Represents the crafting screen in the game.
- `Crafting/IronIngot.cs` (Added): A class representing an iron ingot (a rectangle composed of two triangles).
- `MainGame/ControlsDisplay.cs` (Modified): Added a case for opening the crafting menu.
- `MainGame/GameData.cs` (Modified): Added a list of object hit boxes (currently contains the crafting bench).
- `MainGame/GameScreen.cs` (Modified): Now has a `CraftingBench` in it's components list.
- `MainGame/InputHandler.cs` (Modified): Now has functionality for taking player input for opening the crafting menu.
- `ScreenManager.cs` (Modified): Now has a `CrafingScreen` and functionality to navigate to and from it.

### UI Modifications

- In the game screen, there is a crafting bench's interaction (blue) and collision (red) hitboxes. Overlapping the interaction hitbox will allow the player to press `E` to open the crafting menu.
- In the crafting menu, there is the following below. Pressing `Esc` will exit the crafting menu.
  - A display of the craft currently happening (only Iron Ingots for now). A progress bar shows the progress of the craft.
  - A button to craft. Clicking it or pressing space will toggle starting and stopping crafting.

---

## 0.5.0 (Game Project 4)

### Classes Modified / Added / Removed

During this project. Significant restructuring was done to improve maintainability and extensibility.

- `CollisionHandler.cs` (Modified):
  - Has been moved and renamed (Previously `Collision.cs`).
  - Unused functions were removed.
- `FactoryGame.cs` (Modified): Now has `ScreenManager`, which has most of the previous logic.
- `FactoryGameState.cs` (Removed)
- `FileManager.cs` (Added): Provides functionality for saving and loading game state to and from a JSON file.
- `GameDimensions.cs` (Removed)
- `Map.cs` (Removed)
- `MusicPlayer.cs` (Modified): Now has its own state for what songs to play.

#### Components

- `ButtonClasses/ButtonGroup.cs` (Modified):
  - Is now a `DrawableGameComponent`.
  - Now provides functionality to get the height for the number of buttons.
- `CharacterClasses/Character.cs` (Modified):
  - Is now an abstract `DrawableGameComponent` (Other character classes now inherit correctly).
  - Had a complete structural overhaul, along with child classes.
- `Tilemap.cs` (Modified): Moved and now contains contents of removed `Map.cs`.

#### Screens

- `MainGame/ControlsDisplay.cs` (Added): Displays the current controls available to the player in the game.
- `MainGame/GameData.cs` (Added): Holds game-related data and properties.
- `MainGame/GameScreen.cs` (Added): Manages the game's components and their interactions.
- `MainGame/InputHandler.cs` (Added): Handles player input for movement and interactions within the game.
- `MainGame/InventoryDisplay.cs` (Added): Displays the current inventory of the player in the game.
- `MainGame/Player.cs` (Modified):
  - Has been renamed (Previously `GameCharacter.cs`)
  - Now has functionality for a player controlled character and leaves the rest to the parent.
- `Title/SpriteCollisionHandler.cs` (Added): Handles collision detection and response between TitleCharacter sprites in the title screen.
- `Title/TitleBanner.cs` (Added): Represents the title banner displayed on the title screen of the game.
- `Title/TitleCharacter.cs` (Modified):
  - Has been moved and renamed (Previously `GameCharacter.cs`)
  - Now has functionality for a player controlled character and leaves the rest to the parent.
- `Title/TitleScreen.cs` (Modified):
  - Has been moved.
  - Now has functionality for a title screen character and leaves the rest to the parent.
- `PauseScreen.cs` (Added): Displays a `ButtonGroup` to resume or exit.
- `Screen.cs` (Added): Represents a screen in the game, managing its state and components.
- `ScreenManager.cs` (Added): Manages the different screens in the game, handling transitions and updates between them.
- `ScreenState.cs` (Added): Represents the state of a screen in the game.

#### Additional Classes Removed from file reorganization.

- `MainGame.cs`
- `MainGameState.cs`
- `TitleScreen.cs`

### UI Modifications

#### Title Screen

- Buttons are now:
  - `"Continue"`: Only shown if there is a save file. Will open the save a continue the game.
  - `"Start"` / `"Restart"`: Will create a new save file (removing the old one if it existed).
  - `"Exit"`: Exits the game.

#### Game Screen

- Additional Controls are shown.

#### Pause Screen

- Removed Options button (Will be added back when a options screen is added).

---

## 0.4.0 (Game Project 3)

### Assets Added / Removed

#### Sprites

- `background_atlas.png` (Added)
- `forest_background.png` (Removed)
- `iron_ore_deposit.png` (Removed)
- `particle.png` (Added)

### Classes Modified / Added / Removed

- `FactoryGame.cs` (Modified):
  - Changed background color.
  - Made changes for children's changed parameters.
- `GameDimensions.cs` (Modified): Added Center property.
- `Map.cs` (Added): Represents the map of the game, including its dimensions, tile size, and tile data. This class provides properties and methods to access the map's characteristics and check for collisions with specific tile types, such as iron ore deposits.
- `Tilemap.cs` (Added): Represents a tilemap component in the game, responsible for rendering the map's tiles and handling interactions with specific tile types, such as iron ore deposits. This class extends DrawableGameComponent and provides methods to load the map, update its offset, and draw the tiles on the screen.

#### Main Game Classes

- `GameCharacter.cs` (Modified): Added `FacingDirection` that gives the `Character`'s `FacingDirection`.
- `IronOreDeposit.cs` (Removed): Tilemap now has iron ore deposits built in.
- `MainGame.cs` (Modified):
  - Converted to be a `DrawableGameComponent`.
  - Removed background texture and `IronOreDeposit` and gave their logic to added `Tilemap`.
  - Added logic for offset transforming.
  - Added a `HandMiningParticleSystem` and the logic to have it function when hand mining.

#### Title Screen Classes

- `TitleScreen.cs` (Modified):
  - Converted to be a `DrawableGameComponent`.
  - Removed background texture and gave its logic to added `Tilemap`.

#### Particle Classes

- `HandMiningParticleSystem.cs` (Added): A particle system for hand mining effects, generating particles that simulate debris or dust when a player mines resources by hand.
- `Particle.cs` (Added): Represents a single particle in a particle system, encapsulating properties such as position, velocity, acceleration, color, rotation, scale, and lifetime. This struct is used to define the behavior and appearance of individual particles within a particle system.
- `ParticleSystem.cs` (Added): An abstract base class for particle systems, providing functionality to manage and render a collection of particles with properties such as position, velocity, acceleration, color, rotation, scale, and lifetime. Subclasses can define specific particle behaviors and appearances by overriding methods for initialization and updating.

#### Components / Character Classes

- `Character.cs` (Modified):
  - Changed scale from 1.8 to 1.0.
  - Added `FacingDirection` to give the current facing direction of the character based on its movement.
- `Collision.cs` (Modified): Removed 200px border on top of screen since the background with trees was removed.

### UI Modifications

### Title Screen

- Now uses a tile map instead of the old forest background.
- Now allows characters to run on the top of the screen.

### Main Game

- Now uses a tile map instead of the old forest background.
- Now allows character to run on the top of the screen.
- Now has the iron ore deposit built into the tile map. The functionality is still the same as the old deposit.

---

## 0.3.0 (Game Project 2)

### Assets Added

#### Sounds

- `AssemblyLineTrance.mp3`
- `AutomatedDawn.mp3`
- `ConveyorDawnHorizon.mp3`
- `grassFootSteps.wav`

#### Sprites

- `iron_ore_deposit.png`

### Classes Modified / Added

- `FactoryGame.cs` (Modified):
  - Added the new `MusicPlayer` component.
  - Now exposes the current `FactoryGameState` as a public `State` property so other components can react to it..
- `MusicPlayer.cs` (Added): A game component that manages background music for the game.

#### Main Game Classes

- `MainGame.cs` (Modified):
  - Added an `IronOreDeposit`
  - Now lets the player hand-mine iron ore by holding "E" on keyboard or "X" on the gamepad while colliding with the deposit
  - Now tracks a simple inventory
  - Now draws the inventory and contextual control hints to the screen.
- `GameCharacter.cs` (Modified): Now exposes the character's `HitBox` so other classes can perform collision checks against it.
- `IronOreDeposits.cs` (Added): Represents an iron ore deposit in the game world.
  - `OvalHitBox` (Added): Represents an oval-shaped hitbox for collision detection.

#### Title Screen Classes

- `TitleScreen.cs` (Modified): Minor cleanup.
- `TitleCharacter.cs` (Modified): Disables the new walking sound effect for title screen characters.

#### Components / Character Classes

- `Character.cs` (Modified):
  - Added a footstep sound effect that plays while the character moves (toggleable via a new constructor parameter)
  - Refactored the animation speed into a reusable field shared with the new sound timing logic.

### UI Modifications

#### Main Game

- There is now an iron ore deposit on the screen.
  - Standing on it (colliding with it) shows text at the bottom showing that "E" mines iron ore.
  - Standing on it and holding "E" adds an iron ore into the user's inventory every 0.5 seconds.
- There is now a temporary inventory display in the top left.

---

## 0.2.0 (Game Project 1)

### Classes Modified / Added

- `FactoryGame.cs` (Modified): Manages the top-level game loop, initializes both the title screen and main gameplay scene, tracks the current state, and updates/draws the active screen based on the current mode.
- `FactoryGameState.cs` (Added): Defines the game state enum used to switch between the title screen and the main game.
- `GameDimensions.cs` (Added): Stores the current screen dimensions so UI, characters, and collision logic can position themselves consistently across the game.

#### Main Game Classes

- `GameCharacter.cs` (Added): Handles the player-controlled character, including keyboard/gamepad movement input and boundary collision adjustments.
- `MainGame.cs` (Added): Represents the main gameplay state, including the background, player character, and pause menu with interactive buttons.
- `MainGameState.cs` (Added): Tracks whether the game is currently idle or paused.

#### Title Screen Classes

- `TitleCharacter.cs` (Modified and Renamed (previously `RunningSprite`)): Handles random direction changes, wall bounces, and sprite-to-sprite collision responses while delegating shared animation and movement logic to `Character`.
- `TitleScreen.cs` (Modified): Creates the title screen layout, initializes animated characters, loads the menu assets, and updates/draws the screen and button group.

#### Components / Button Classes

- `Button.cs` (Modified and Moved): Represents an individual UI button, manages its visual state, and triggers the associated click action when selected and activated.
- `ButtonGroup.cs` (Added): Manages a collection of buttons, handles keyboard/gamepad navigation, and supports mouse hover selection for the UI.

#### Components / Character Classes

- `Character.cs` (Added): Provides shared character functionality for animation, position, direction, movement, and rendering.
- `Collision.cs` (Added): Includes utility methods for detecting edge collisions and resolving overlaps between character hitboxes.
- `FrameEnums.cs` (Modified and Moved): Stores the animation and direction frame enumerations used by the character sprites.

### UI Modifications

#### Title Screen

- The "Start" `Button` now transitions from the title screen into the main game.
- The `TitleCharacter`s now bump into each other and react to screen boundaries.
- The buttons now support keyboard and gamepad navigation and activation.

| Action     | Mouse         | Keyboard         | Gamepad                       |
| ---------- | ------------- | ---------------- | ----------------------------- |
| Cycle up   | Hovering Over | Tab              | Left Stick Up or D-Pad Up     |
| Cycle down | Hovering Over | Left-Shift + Tab | Left Stick Down or D-Pad Down |
| Click      | Left Click    | Enter            | A                             |

#### Main Game

- Pressing "Esc" on the keyboard or "Start" on the gamepad toggles the pause menu on and off.
- The pause menu mirrors the title screen button flow and includes:
  - Resume: continues the current game session.
  - Options: currently has no functionality.
  - Exit to Menu: returns to the title screen.
  - Exit to Desktop: exits the game.
- The `GameCharacter` can be moved with WASD and the arrow keys on the keyboard, or with the left joystick on the gamepad.

---

## 0.1.0 (Game Project 0)

### Assets Added

- Orbitron Font
- Title Banner
- Button Atlas
- Construction Workers Atlas
- Forest Background

### Classes Modified / Added

- `FactoryGame.cs` (Modified): Initializes, loads, updates, and draws the TitleScreen class.
- `Button.cs` (Added): A UI button with a normal, hover, and pressed state.
- `TitleScreen.cs` (Added): Represents the title screen of the game. Contains a background, title banner, 3 reactive `Button`s, and 4 `RunningSprite`s.
- `RunningSprite.cs` (Added): Represents a running sprite that can move in random directions and animate between frames.
- `FrameEnums.cs` (Added): Contains enumerators for the animation and direction frames of `RunningSprite`s.

### UI Modifications

- There is now a title screen with the following:
  - A background
  - A title banner
  - 3 Reactive buttons (one that exits the game)
  - 4 character sprites that run across the background
