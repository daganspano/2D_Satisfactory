using System.Collections.Generic;
using System.Linq;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public class RelevantItems : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;
    private GetCraftingInfoDelegate _getCraftingInfo;
    private MoveItemsDelegate _moveItems;

    // Label properties
    private SpriteFont _font;
    private string _labelText;
    private Vector2 _labelPosition;
    private float _labelScale;

    // Item properties
    private int _hoveredRecipeIndex;
    private List<Recipe.Item> _items;
    private List<DrawableItem> _itemComponents;
    private Point _startingLocation;
    private int _width;

    // Input properties
    private int _previousVisibleItemCount;
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;
    private GamePadState _previousGamePadState;
    private bool _wasPreviouslyLeft;
    private bool _wasPreviouslyRight;

    #endregion

    #region Constructor

    public RelevantItems(Game game, Vector2 position, int width, GetCraftingInfoDelegate getCraftingInfo, MoveItemsDelegate moveItems) : base(game)
    {
        // Set delegates
        _getCraftingInfo = getCraftingInfo;
        _moveItems = moveItems;

        // Set label properties
        _labelText = "Relevant Items:";
        _labelPosition = position;
        _labelScale = 0.75f;

        // Items properties
        _hoveredRecipeIndex = -1;
        _startingLocation = (position + new Vector2(0, 24)).ToPoint();
        _width = width;
    }

    #endregion

    #region Override Methods

    protected override void LoadContent()
    {
        // Load SpriteBatch
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        
        // Load font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");

        // Load items
        SetItems();
    }

    public override void Update(GameTime gameTime)
    {
        // Inventory and selected recipe can change at any time, so rebuild when they do
        UpdateItems();
    }

    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        // Draw label
        _spriteBatch.DrawString(_font, _labelText, _labelPosition, Color.White, rotation: 0f, origin: Vector2.Zero, _labelScale, effects: SpriteEffects.None, layerDepth: 0f);

        _spriteBatch.End();

        // Draw items
        foreach (var item in _itemComponents) item.Draw(gameTime);
    }

    #endregion

    #region Private Methods

    private void SetItems()
    {
        var (_, inputItems, outputItems, _) = _getCraftingInfo();
        _items = [ .. inputItems, .. outputItems ];

        _itemComponents = [];
        Point itemComponentLocation = _startingLocation;
        int itemSize = 48;
        int padding = 2;
        int itemsPerRow = _width / (itemSize + padding);
        
        for (int i = 0; i < _items.Count; i++)
        {
            bool hasItemKey = GameData.PlayerInventory.ContainsKey(_items[i].Id);
            bool isVisible = hasItemKey && GameData.PlayerInventory[_items[i].Id] > 0;

            var itemComponent = new DrawableItem(
                Game, 
                isVisible,
                itemComponentLocation, 
                itemSize, 
                iconIndex: Data.GetItem(_items[i].Id).IconIndex, 
                numberOfItem: hasItemKey ? GameData.PlayerInventory[_items[i].Id] : 0,
                numberRequired: null
            );
            itemComponent.Initialize();
            _itemComponents.Add(itemComponent);

            if (isVisible) 
            {
                if ((i + 1) % itemsPerRow == 0)
                {
                    itemComponentLocation.X = _startingLocation.X;
                    itemComponentLocation.Y += itemSize + padding;
                }
                else itemComponentLocation.X += itemSize + padding;
            }
        }
    }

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
        int itemSize = 48;
        int padding = 2;
        int itemsPerRow = _width / (itemSize + padding);

        for (int i = 0; i < _itemComponents.Count; i++)
        {
            bool hasItemKey = GameData.PlayerInventory.ContainsKey(_items[i].Id);
            bool isVisible = hasItemKey && GameData.PlayerInventory[_items[i].Id] > 0;
            bool isHovered = isVisible && new Rectangle(itemComponentLocation, new Point(itemSize, itemSize)).Contains(mouseState.Position);

            if (isVisible && mouseState != _previousMouseState) 
            {
                UpdateItemWithMouse(
                    mouseState, 
                    hitbox: new Rectangle(itemComponentLocation, new Point(itemSize, itemSize)),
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
                if ((i + 1) % itemsPerRow == 0)
                {
                    itemComponentLocation.X = _startingLocation.X;
                    itemComponentLocation.Y += itemSize + padding;
                }
                else itemComponentLocation.X += itemSize + padding;
            }
        }
        
        _previousMouseState = mouseState;
        _previousKeyboardState = keyboardState;
        _previousGamePadState = gamePadState;
    }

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

    private void UpdateItemsWithoutMouse(List<int> visibleIndices, KeyboardState keyboardState, GamePadState gamePadState)
    {
        int visibleItemCount = visibleIndices.Count;
        int position = visibleIndices.IndexOf(_hoveredRecipeIndex);

        // Get whether keyboard is left or right
        bool isKeyboardLeft = keyboardState.IsKeyDown(Keys.Left);
        bool isKeyboardRight = keyboardState.IsKeyDown(Keys.Right);

        // Get whether gamepad is up or down
        Vector2 thumbStickDirection = gamePadState.ThumbSticks.Right;
        bool isDPadLeft = gamePadState.IsButtonDown(Buttons.DPadLeft);
        bool isDPadRight = gamePadState.IsButtonDown(Buttons.DPadRight);

        bool isGamePadLeft = isDPadLeft || (thumbStickDirection.X < 0);
        bool isGamePadRight = isDPadRight || (thumbStickDirection.X > 0);

        // Combine
        bool isLeft = isKeyboardLeft || isGamePadLeft;
        bool isRight = isKeyboardRight || isGamePadRight;

        // Update hovered item
        if (isLeft && !_wasPreviouslyLeft)
        {
            _hoveredRecipeIndex = visibleIndices[position <= 0 ? visibleItemCount - 1 : position - 1];
        }
        else if (isRight && !_wasPreviouslyRight)
        {
            _hoveredRecipeIndex = visibleIndices[(position + 1) % visibleItemCount];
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

        // Set previous state for next update
        _wasPreviouslyLeft = isLeft;
        _wasPreviouslyRight = isRight;
    }

    #endregion
}