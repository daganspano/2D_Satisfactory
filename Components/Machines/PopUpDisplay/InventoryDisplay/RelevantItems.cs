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
    private MouseState _previousMouseState;

    // Label properties
    private SpriteFont _font;
    private string _labelText;
    private Vector2 _labelPosition;
    private float _labelScale;

    // Item properties
    private List<Recipe.Item> _items;
    private List<DrawableItem> _itemComponents;
    private Point _startingLocation;
    private int _width;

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

        MouseState mouseState = Mouse.GetState();
        MouseState previousMouseState = _previousMouseState;
        _previousMouseState = mouseState;

        Point itemComponentLocation = _startingLocation;
        int itemSize = 48;
        int padding = 2;
        int itemsPerRow = _width / (itemSize + padding);

        for (int i = 0; i < _itemComponents.Count; i++)
        {
            bool hasItemKey = GameData.PlayerInventory.ContainsKey(_items[i].Id);
            bool isVisible = hasItemKey && GameData.PlayerInventory[_items[i].Id] > 0;
            bool isHovered = isVisible && new Rectangle(itemComponentLocation, new Point(itemSize, itemSize)).Contains(mouseState.Position);

            if (isHovered)
            {
                if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton != ButtonState.Pressed) 
                    _moveItems(_items[i].Id, toMachine: true, howMany: "all");
                else if (mouseState.RightButton == ButtonState.Pressed && previousMouseState.RightButton != ButtonState.Pressed) 
                    _moveItems(_items[i].Id, toMachine: true, howMany: "one");
            }

            _itemComponents[i].Update(
                isVisible,
                isHovered,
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
    }

    #endregion
}