# FACTORY GAME TO-DO'S

## Necessary

### Clean-up

Refer to [CleanUp.md](CleanUp.md)

- Go through each file cleaning up the code to create a more organized view when making improvements.
  - `using` statements are in alphabetical order.
  - All constants at top and not in constructors or methods.
  - Private fields are readonly if not changed.
  - Has regions for Private Fields, Public Properties, Constructors, Public Methods, DrawableGameComponent/GameComponent Methods, Private Methods if in class.
  - Has comments for public properties, constructors, and methods.
  - Has no delegates.
  - Has no duplicate code.

---

## Optional

### Improvements

---

### [Inventory Display / Screen](Screens\MainGame\InventoryDisplay.cs)

Refer to [ScreenManager.cs](Screens\ScreenManager.cs), [ScreenState.cs](Screens\ScreenState.cs), and [Screen.cs](Screens\Screen.cs).

- Convert the display to a basic popup screen that opens when pressing tab.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### [Crafting Screen](Screens\Crafting\CraftingScreen.cs)

- Improve UI/UX.
  - Add inventory to right.
  - Make quantities more visible.
  - Adjust colors.
  - Adjust spacing.
  - ...
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### [Win Screen](Screens/WinScreen/WinScreen.cs)

- Improve UI/UX.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### New Content

---

### Options Screen

Refer to [ScreenManager.cs](Screens\ScreenManager.cs), [ScreenState.cs](Screens\ScreenState.cs), and [Screen.cs](Screens\Screen.cs).

- Add a "Options" button to the menu and a basic popup screen for when it is clicked.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### Building

- Add functionality for building.
  - Built building's hitbox tiles are a color to show inability to build there (red when attempting to build there).
  - Building that is being built's hitbox tiles are different color to show the active placement spot.
- Remove crafting bench and assembler from map.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### [Data](Data.cs)

Refer to [SATISFACTORY.TH.GL](https://satisfactory.th.gl/db/structures) and [Satisfactory Wiki](https://satisfactory.fandom.com/wiki/Satisfactory_Wiki).

- Add items and recipes for copper ore, copper ingots, wire, and cable.
- Add building costs to machines.

### [Tilemap](Components\Tilemap.cs)

Refer to [PIXLR](https://pixlr.com/editor/).

- Add textures to atlas.
  - Copper ore
  - Iron ore node
  - Copper ore node
- Add a copper node in top right.

### Copper

Refer to [Tilemap.cs](Components\Tilemap.cs), [ControlsDisplay.cs](Screens\MainGame\ControlsDisplay.cs), and [InputHandler.cs](Screens\MainGame\InputHandler.cs).

- Add copper ore mining capabilities.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs).

### Belts

- Create new `Belt` component.
- Add functionality to build and use belts with machines.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.

### Power

- Add Bushes to [`GameScreen`](Screens\MainGame\GameScreen.cs).
- Add functionality to collect bushes.
- Add a biomass burner.
- Add power poles.
- Add power functionality to machines.
- Add new controls to [`ControlDisplay`](Screens\MainGame\ControlsDisplay.cs) if applicable.
