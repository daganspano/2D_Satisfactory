using System;
using System.Collections.Generic;
using System.Linq;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

#nullable enable

namespace _2D_Satisfactory.Components;

/// <summary>
/// Represents an abstract base class for displaying a collection of items in a grid layout, allowing for interaction with the items through mouse, keyboard, and gamepad input. Derived classes must implement methods to provide the specific items to display and handle left and right click actions on the items.
/// </summary>
public class ItemsDisplay : DrawableGameComponent
{
    #region Constants

    private const float DefaultLabelScale = 0.75f;
    private const int ItemSize = 48;
    private const int Padding = 8;

    #endregion

    #region Private Fields

    // Rendering
    private SpriteBatch? _spriteBatch;
    private SpriteFont? _labelFont;
    private readonly string? _labelText;
    private List<Item> _items;
    private List<DrawableItem> _itemComponents;

    // Positioning
    private Vector2 _position;
    private Vector2 _labelPosition;
    private Point _itemsPosition;
    private readonly int _itemsPerRow;

    // Input
    private readonly bool _canInteractWithMouse;
    private readonly bool _canInteractWithKeyboardAndGamepad;
    private int _hoveredItemIndex;
    private int _previousItemsCount;
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;
    private GamePadState _previousGamePadState;
    private bool _wasPreviouslyLeft;
    private bool _wasPreviouslyRight;

    #endregion

    #region Public Properties

    /// <summary>
    /// Gets or sets the scale of the label text displayed above the items. This property allows for customization of the label's appearance, enabling it to be resized according to the desired visual style of the items display.
    /// </summary>
    public float LabelScale { get; set; }

    /// <summary>
    /// Gets or sets the position of the items display on the screen. When the position is set, it also updates the positions of the label and items based on the new location, ensuring that the entire display is correctly positioned relative to the specified coordinates.
    /// </summary>
    public Vector2 Position
    {
        get => _position;
        set
        {
            if (_position == value) return;

            _position = value;
            _labelPosition = value;

            float labelOffset = string.IsNullOrEmpty(_labelText) || _labelFont == null
                ? 0
                : _labelFont.MeasureString(_labelText).Y * LabelScale + 2 * Padding;

            _itemsPosition = new Vector2(value.X, value.Y + labelOffset).ToPoint();
        }
    }

    /// <summary>
    /// Gets the height of the items display, calculated based on the number of items, the size of each item, padding, and the presence of a label. This property provides information about the vertical space occupied by the items display, which can be used for layout and positioning purposes in the game's user interface.
    /// </summary>
    public int Height
    {
        get
        {
            int rows = (int)Math.Ceiling(GetItems().Count / (double)_itemsPerRow);
            int labelHeight = string.IsNullOrEmpty(_labelText) || _labelFont == null
                ? 0
                : (int)(_labelFont.MeasureString(_labelText).Y * LabelScale) + 2 * Padding;
            return labelHeight + rows * (ItemSize + Padding);
        }
    }

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the ItemsDisplay class with the specified game, position, and width. This constructor sets up the necessary properties for rendering the items display and prepares it for interaction with the player.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="position">The position of the display on the screen.</param>
    /// <param name="width">The width of the display.</param>
    public ItemsDisplay(
        Game game, 
        Vector2 position, 
        int width,
        bool allowMouseInteraction = true,
        bool allowKeyboardAndGamepadInteraction = true,
        string? labelText = null
    ) : base(game)
    {
        // Rendering
        _labelText = labelText;
        LabelScale = DefaultLabelScale;
        _items = new List<Item>();
        _itemComponents = new List<DrawableItem>();
        _canInteractWithMouse = allowMouseInteraction;
        _canInteractWithKeyboardAndGamepad = allowKeyboardAndGamepadInteraction;

        // Positioning
        _position = position;
        _itemsPerRow = width / (ItemSize + Padding);
        
        if (!string.IsNullOrEmpty(_labelText))
        {
            // Load font
            _labelFont = Game.Content.Load<SpriteFont>("Orbitron-Regular");

            // Set positions
            if (!string.IsNullOrEmpty(_labelText))
            {
                Vector2 labelSize = _labelFont.MeasureString(_labelText ?? string.Empty) * LabelScale;
                _labelPosition = _position;
                _itemsPosition = new Vector2(_position.X, _position.Y + labelSize.Y + 2 * Padding).ToPoint();
            }
        }
    }

    #endregion

    #region Abstract Methods

    /// <summary>
    /// Gets the list of items to be displayed in the items display. Derived classes must implement this method to provide the specific items that should be shown to the player.
    /// </summary>
    /// <returns>The list of items to be displayed.</returns>
    protected virtual List<Item> GetItems()
    {
        List<Item> items = new List<Item>();
        foreach (KeyValuePair<string, int> item in GameData.PlayerInventory)
        {
            if (_items.Any(i => i.Id == item.Key))
            {
                _items.First(i => i.Id == item.Key).QuantityAvailable = item.Value;
                items.Add(_items.First(i => i.Id == item.Key));
            }
            else items.Add(new Item(id: item.Key, quantityAvailable: item.Value));
        }
        return items;
    }

    /// <summary>
    /// Handles the left click action on an item in the display, allowing derived classes to define specific behavior when an item is clicked with the left mouse button. This method is called when the player left-clicks on an item, and derived classes can implement custom logic for handling this interaction.
    /// </summary>
    /// <param name="itemId">The identifier of the clicked item.</param>
    protected virtual void HandleItemLeftClick(string itemId)
    {
    }

    /// <summary>
    /// Handles the right click action on an item in the display, allowing derived classes to define specific behavior when an item is clicked with the right mouse button. This method is called when the player right-clicks on an item, and derived classes can implement custom logic for handling this interaction.
    /// </summary>
    /// <param name="itemId">The identifier of the clicked item.</param>
    protected virtual void HandleItemRightClick(string itemId)
    {
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Initializes the items display, setting up the necessary components and preparing it for rendering. This method is called when the component is added to the game and is responsible for ensuring that the items display is ready to be drawn on the screen.
    /// </summary>
    public override void Initialize()
    {
        SetItems();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        if (!string.IsNullOrEmpty(_labelText))
        {
            // Load SpriteBatch
            _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        }
    }

    /// <summary>
    /// Updates the items display, handling changes in the items list, mouse interactions, and keyboard/gamepad navigation. This method is called during the game's update cycle and is responsible for ensuring that the items display reflects the current state of the player's inventory or item collection.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        HandleItemsChange();

        MouseState mouseState = Mouse.GetState();

        HandleSelectionReset(mouseState);

        for (int i = 0; i < _itemComponents.Count; i++) HandleItemUpdate(gameTime, mouseState, i);

        _previousMouseState = mouseState;
    }

    /// <summary>
    /// Draws the items display on the screen, rendering all item components contained within it. This method is called during the game's draw cycle and is responsible for visually representing the items display to the player.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        // Draw label
        if (!string.IsNullOrEmpty(_labelText))
        {
            _spriteBatch!.Begin();
            _spriteBatch.DrawString(_labelFont, _labelText, _labelPosition, Color.White, rotation: 0f, origin: Vector2.Zero, LabelScale, effects: SpriteEffects.None, layerDepth: 0f);
            _spriteBatch.End();
        }

        // Draw items
        foreach (var item in _itemComponents) item.Draw(gameTime);
    }

    #endregion

    #region Items Management Methods

    /// <summary>
    /// Handles changes in the items list by comparing the current items with the previously stored items. If there is a difference, it updates the internal items list and refreshes the display accordingly. This method ensures that the items display reflects the current state of the player's inventory or item collection.
    /// </summary>
    private void HandleItemsChange()
    {
        List<Item> items = GetItems();
        if (!items.SequenceEqual(_items))
        {
            SetItems(items);
            return;
        }
    }

    /// <summary>
    /// Sets the items to be displayed in the items display, creating a new list of drawable item components based on the provided or retrieved items. This method initializes each drawable item with its location, size, icon index, and number of items, preparing them for rendering in the display.
    /// </summary>
    /// <param name="items">The list of items to be displayed. If null, the items will be retrieved using the internal method.</param>
    private void SetItems(List<Item>? items = null)
    {
        _items = items ?? GetItems();
        _itemComponents.Clear();

        for (int i = 0; i < _items.Count; i++)
        {
            var itemComponent = new DrawableItem(
                Game,
                location: GetItemLocation(i),
                size: ItemSize,
                itemPlural: _items[i].Plural,
                iconIndex: _items[i].IconIndex,
                numberOfItem: GameData.PlayerInventory.ContainsKey(_items[i].Id) ? GameData.PlayerInventory[_items[i].Id] : 0,
                numberRequired: null
            );
            itemComponent.Initialize();
            _itemComponents.Add(itemComponent);
        }
    }

    /// <summary>
    /// Gets the location of an item in the display based on its index, calculating its position in a grid layout. This method determines where each item should be drawn on the screen relative to the items display's position and size.
    /// </summary>
    /// <param name="index">The index of the item in the display.</param>
    /// <returns>The location of the item as a Point structure.</returns>
    private Point GetItemLocation(int index)
    {
        return _itemsPosition + new Point(
            index % _itemsPerRow * (ItemSize + Padding),
            (int)Math.Floor(index / (double)_itemsPerRow) * (ItemSize + Padding)
        );
    }

    #endregion

    #region Update Handling Methods

    /// <summary>
    /// Resets the selection of items in the display based on the current mouse state, ensuring that the hovered item index is updated appropriately. If there are items in the display, it checks for changes in the items count or mouse state and updates the hovered item index accordingly. If there are no items, it sets the hovered item index to -1, indicating that no item is currently selected.
    /// </summary>
    /// <param name="mouseState">The current state of the mouse.</param>
    private void HandleSelectionReset(MouseState mouseState)
    {
        if (_items.Count > 0)
        {
            if (_items.Count != _previousItemsCount) _hoveredItemIndex = 0;
            if (mouseState != _previousMouseState) _hoveredItemIndex = -1; 
            else if (_canInteractWithKeyboardAndGamepad) HandleNonMouseSelectionChange();
        }
        else _hoveredItemIndex = -1;
        
        _previousItemsCount = _items.Count;
    }

    /// <summary>
    /// Updates the state of an individual item in the display based on the current mouse state and its index in the items list. It checks for changes in the mouse state and updates the item's hover state, location, number of items, and number required accordingly. This method is responsible for ensuring that each item component reflects its current interaction state with the player.
    /// </summary>
    /// <param name="mouseState">The current state of the mouse.</param>
    /// <param name="index">The index of the item in the display.</param>
    private void HandleItemUpdate(GameTime gameTime, MouseState mouseState, int index)
    {
        Point itemLocation = GetItemLocation(index);

        if (mouseState != _previousMouseState && _canInteractWithMouse)
        {
            HandleMouseSelectionChange(
                mouseState,
                hitbox: new Rectangle(itemLocation, new Point(ItemSize)),
                index
            );
        }

        _itemComponents[index].UpdateState(
            isHovered: index == _hoveredItemIndex,
            location: itemLocation,
            numberOfItem: GameData.PlayerInventory.ContainsKey(_items[index].Id) ? GameData.PlayerInventory[_items[index].Id] : 0,
            numberRequired: null
        );

        _itemComponents[index].Update(gameTime);
    }

    /// <summary>
    /// Updates the selection of items in the display based on keyboard and gamepad input, allowing the player to navigate through the items without using the mouse. This method checks for directional input and updates the hovered item index accordingly, enabling keyboard and gamepad navigation through the items display.
    /// </summary>
    /// <param name="mouseState">The current state of the mouse.</param>
    /// <param name="hitbox">The hitbox of the item to check for mouse interaction.</param>
    /// <param name="index">The index of the item in the display.</param>
    private void HandleMouseSelectionChange(MouseState mouseState, Rectangle hitbox, int index)
    {
        if (hitbox.Contains(mouseState.Position))
        {
            _hoveredItemIndex = index;
            if (mouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton != ButtonState.Pressed)
                HandleItemLeftClick(_items[index].Id);
            else if (mouseState.RightButton == ButtonState.Pressed && _previousMouseState.RightButton != ButtonState.Pressed)
                HandleItemRightClick(_items[index].Id);
        }
    }

    /// <summary>
    /// Updates the selection of items in the display without using the mouse, allowing the player to navigate through the items using keyboard and gamepad input. This method checks for directional input and updates the hovered item index accordingly, enabling keyboard and gamepad navigation through the items display.
    /// </summary>
    private void HandleNonMouseSelectionChange()
    {
        MenuNavigation.TryMoveIndex(
            index: ref _hoveredItemIndex, 
            itemCount: _items.Count, 
            previousKey: Keys.Left, 
            nextKey: Keys.Right,
            isHorizontal: true, 
            wasPreviouslyPrevious: ref _wasPreviouslyLeft, 
            wasPreviouslyNext: ref _wasPreviouslyRight
        );

        if (_hoveredItemIndex >= 0 && _hoveredItemIndex < _items.Count)
        {
            KeyboardState keyboardState = Keyboard.GetState();
            GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);
    
            if ((keyboardState.IsKeyDown(Keys.Enter) && !_previousKeyboardState.IsKeyDown(Keys.Enter)) || 
                (gamePadState.IsButtonDown(Buttons.Y) && !_previousGamePadState.IsButtonDown(Buttons.Y))
            )
                HandleItemLeftClick(_items[_hoveredItemIndex].Id);
            else if ((keyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space)) || 
                (gamePadState.IsButtonDown(Buttons.RightShoulder) && !_previousGamePadState.IsButtonDown(Buttons.RightShoulder))
            )
                HandleItemRightClick(_items[_hoveredItemIndex].Id);
            
            _previousKeyboardState = keyboardState;
            _previousGamePadState = gamePadState;
        }
    }

    #endregion
}