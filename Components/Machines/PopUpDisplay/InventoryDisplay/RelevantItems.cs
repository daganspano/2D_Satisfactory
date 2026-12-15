using _2D_Satisfactory.Data;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public class RelevantItems : DrawableGameComponent
{
    #region Constants

    private const float LabelScale = 0.75f;
    private const string LabelText = "Relevant Items:";
    private const int ItemSize = 48;
    private const int ItemPadding = 2;

    #endregion

    #region Private Fields

    private SpriteBatch _spriteBatch;
    private readonly GetCraftingInfoDelegate _getCraftingInfo;
    private readonly MoveItemsDelegate _moveItems;

    // Label properties
    private SpriteFont _font;
    private readonly Vector2 _labelPosition;

    // Item properties
    private int _hoveredRecipeIndex;
    private List<Recipe.Item> _items;
    private List<DrawableItem> _itemComponents;
    private readonly Point _startingLocation;
    private readonly int _itemsPerRow;

    // Input properties
    private int _previousVisibleItemCount;
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;
    private GamePadState _previousGamePadState;
    private bool _wasPreviouslyLeft;
    private bool _wasPreviouslyRight;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the RelevantItems class, setting up the necessary properties for displaying relevant items in the inventory display.
    /// </summary>
    /// <param name="game">The game instance to which this component belongs.</param>
    /// <param name="position">The position of the relevant items display.</param>
    /// <param name="width">The width of the relevant items display.</param>
    /// <param name="getCraftingInfo">A delegate to get crafting information.</param>
    /// <param name="moveItems">A delegate to handle moving items.</param>
    public RelevantItems(Game game, Vector2 position, int width, GetCraftingInfoDelegate getCraftingInfo, MoveItemsDelegate moveItems) : base(game)
    {
        // Set delegates
        _getCraftingInfo = getCraftingInfo;
        _moveItems = moveItems;

        // Set label properties
        _labelPosition = position;

        // Items properties
        _hoveredRecipeIndex = -1;
        _startingLocation = (position + new Vector2(0, 24)).ToPoint();
        _itemsPerRow = width / (ItemSize + ItemPadding);
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Initializes the component, setting up the necessary properties and preparing it for use.
    /// </summary>
    protected override void LoadContent()
    {
        // Load SpriteBatch
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        
        // Load font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");

        // Load items
        SetItems();
    }

    /// <summary>
    /// Updates the component, checking for changes in the inventory and selected recipe, and rebuilding the item display if necessary.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        // Inventory and selected recipe can change at any time, so rebuild when they do
        UpdateItems();
    }

    /// <summary>
    /// Draws the component, rendering the label and the relevant items in the inventory display.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        // Draw label
        _spriteBatch.DrawString(_font, LabelText, _labelPosition, Color.White, rotation: 0f, origin: Vector2.Zero, LabelScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();

        // Draw items
        foreach (var item in _itemComponents) item.Draw(gameTime);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Sets the items to be displayed in the relevant items section based on the current crafting information, creating DrawableItem components for each item and arranging them in a grid layout.
    /// </summary>
    private void SetItems()
    {
        var (_, inputItems, outputItems, _) = _getCraftingInfo();
        _items = [ .. inputItems, .. outputItems ];

        _itemComponents = [];
        Point itemComponentLocation = _startingLocation;
        
        for (int i = 0; i < _items.Count; i++)
        {
            bool hasItemKey = GameData.PlayerInventory.ContainsKey(_items[i].Id);
            bool isVisible = hasItemKey && GameData.PlayerInventory[_items[i].Id] > 0;

            var itemComponent = new DrawableItem(
                Game, 
                isVisible,
                itemComponentLocation, 
                ItemSize, 
                iconIndex: Items.Get(_items[i].Id).IconIndex, 
                numberOfItem: hasItemKey ? GameData.PlayerInventory[_items[i].Id] : 0,
                numberRequired: null
            );
            itemComponent.Initialize();
            _itemComponents.Add(itemComponent);

            if (isVisible) 
            {
                if ((i + 1) % _itemsPerRow == 0)
                {
                    itemComponentLocation.X = _startingLocation.X;
                    itemComponentLocation.Y += ItemSize + ItemPadding;
                }
                else itemComponentLocation.X += ItemSize + ItemPadding;
            }
        }
    }

    /// <summary>
    /// Updates the items displayed in the relevant items section based on the current crafting information and the player's inventory, handling input from mouse, keyboard, and gamepad to determine which item is hovered or selected, and triggering item movement actions as necessary.
    /// </summary>
    private void UpdateItems()
    {
        var (_, inputItems, outputItems, _) = _getCraftingInfo();
        List<Recipe.Item> items = [ .. inputItems, .. outputItems ];
        if (!items.SequenceEqual(_items))
        {
            SetItems();
            return;
        }
        _items = items;

        // Indices into _items of the items the player currently has
        List<int> visibleIndices = [];
        for (int i = 0; i < _items.Count; i++)
        {
            if (GameData.PlayerInventory.TryGetValue(_items[i].Id, out int amount) && amount > 0) visibleIndices.Add(i);
        }

        int visibleItemCount = visibleIndices.Count;
        MouseState mouseState = Mouse.GetState();
        KeyboardState keyboardState = Keyboard.GetState();
        GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);

        if (visibleItemCount > 0)
        {
            if (visibleItemCount != _previousVisibleItemCount) _hoveredRecipeIndex = visibleIndices[0];
            if (mouseState != _previousMouseState) _hoveredRecipeIndex = -1; 
            else UpdateItemsWithoutMouse(visibleIndices, keyboardState, gamePadState);
        }

        _previousVisibleItemCount = visibleItemCount;

        Point itemComponentLocation = _startingLocation;

        for (int i = 0; i < _itemComponents.Count; i++)
        {
            bool hasItemKey = GameData.PlayerInventory.ContainsKey(_items[i].Id);
            bool isVisible = hasItemKey && GameData.PlayerInventory[_items[i].Id] > 0;

            if (isVisible && mouseState != _previousMouseState) 
            {
                UpdateItemWithMouse(
                    mouseState, 
                    hitbox: new Rectangle(itemComponentLocation, new Point(ItemSize, ItemSize)),
                    index: i
                );
            }

            _itemComponents[i].Update(
                isVisible,
                isHovered: i == _hoveredRecipeIndex,
                itemComponentLocation,
                numberOfItem: hasItemKey ? GameData.PlayerInventory[_items[i].Id] : 0,
                numberRequired: null
            );

            if (isVisible) 
            {
                if ((i + 1) % _itemsPerRow == 0)
                {
                    itemComponentLocation.X = _startingLocation.X;
                    itemComponentLocation.Y += ItemSize + ItemPadding;
                }
                else itemComponentLocation.X += ItemSize + ItemPadding;
            }
        }
        
        _previousMouseState = mouseState;
        _previousKeyboardState = keyboardState;
        _previousGamePadState = gamePadState;
    }

    /// <summary>
    /// Updates the hovered item based on mouse input, checking if the mouse is over a specific item's hitbox and triggering item movement actions when the left or right mouse buttons are pressed.
    /// </summary>
    /// <param name="mouseState">The current state of the mouse.</param>
    /// <param name="hitbox">The hitbox of the item to check for mouse interaction.</param>
    /// <param name="index">The index of the item being checked.</param>
    private void UpdateItemWithMouse(MouseState mouseState, Rectangle hitbox, int index)
    {
        if (hitbox.Contains(mouseState.Position))
        {
            _hoveredRecipeIndex = index;
            if (mouseState.LeftButton == ButtonState.Pressed && _previousMouseState.LeftButton != ButtonState.Pressed) 
                _moveItems(_items[index].Id, toMachine: true, howMany: "all");
            else if (mouseState.RightButton == ButtonState.Pressed && _previousMouseState.RightButton != ButtonState.Pressed) 
                _moveItems(_items[index].Id, toMachine: true, howMany: "one");
        }
    }

    /// <summary>
    /// Updates the hovered item based on keyboard and gamepad input, checking for left and right navigation commands and triggering item movement actions when specific keys or buttons are pressed.
    /// </summary>
    /// <param name="visibleIndices">The indices of the items that are currently visible.</param>
    /// <param name="keyboardState">The current state of the keyboard.</param>
    /// <param name="gamePadState">The current state of the gamepad.</param>
    private void UpdateItemsWithoutMouse(List<int> visibleIndices, KeyboardState keyboardState, GamePadState gamePadState)
    {
        int position = visibleIndices.IndexOf(_hoveredRecipeIndex);
        if (
            MenuNavigation.TryMoveIndex(
                index: ref position, 
                itemCount: visibleIndices.Count, 
                previousKey: Keys.Left, 
                nextKey: Keys.Right, 
                isHorizontal: true, 
                wasPreviouslyPrevious: ref _wasPreviouslyLeft, 
                wasPreviouslyNext: ref _wasPreviouslyRight
            )
        )
        {
            _hoveredRecipeIndex = visibleIndices[position];
        }

        if (visibleIndices.Contains(_hoveredRecipeIndex))
        {
            if (keyboardState.IsKeyDown(Keys.Enter) && !_previousKeyboardState.IsKeyDown(Keys.Enter))
                _moveItems(_items[_hoveredRecipeIndex].Id, toMachine: true, howMany: "all");
            else if (keyboardState.IsKeyDown(Keys.Space) && !_previousKeyboardState.IsKeyDown(Keys.Space))
                _moveItems(_items[_hoveredRecipeIndex].Id, toMachine: true, howMany: "one");
            else if (gamePadState.IsButtonDown(Buttons.Y) && !_previousGamePadState.IsButtonDown(Buttons.Y))
                _moveItems(_items[_hoveredRecipeIndex].Id, toMachine: true, howMany: "all");
            else if (gamePadState.IsButtonDown(Buttons.RightShoulder) && !_previousGamePadState.IsButtonDown(Buttons.RightShoulder))
                _moveItems(_items[_hoveredRecipeIndex].Id, toMachine: true, howMany: "one");
        }
    }

    #endregion
}