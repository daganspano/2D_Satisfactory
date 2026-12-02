using System.Collections.Generic;
using System.Linq;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public class RelevantItems : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;

    // Label properties
    private SpriteFont _font;
    private string _labelText;
    private Vector2 _labelPosition;
    private float _labelScale;

    // Item properties
    private List<DrawableItem> _itemComponents = [];
    private List<(string Id, int Count)> _shownItems = [];
    private GetCraftingInfoDelegate _getCraftingInfo;
    private Point _startingLocation;
    private int _width;

    #endregion

    #region Constructor

    public RelevantItems(Game game, Vector2 position, int width, GetCraftingInfoDelegate getCraftingInfo) : base(game)
    {
        // Set label properties
        _labelText = "Relevant Items:";
        _labelPosition = position;
        _labelScale = 0.75f;

        // Item layout
        _getCraftingInfo = getCraftingInfo;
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
        RefreshItems();
    }

    public override void Update(GameTime gameTime)
    {
        // Inventory and selected recipe can change at any time, so rebuild when they do
        RefreshItems();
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

    private void RefreshItems()
    {
        var (_, inputItems, outputItems, _) = _getCraftingInfo();

        // Collect relevant items the player currently owns
        List<Item> ownedItems = [];
        List<(string Id, int Count)> snapshot = [];
        foreach (var item in inputItems.Concat(outputItems))
        {
            if (!GameData.PlayerInventory.TryGetValue(item.Id, out int count) || count <= 0) continue;
            ownedItems.Add(item);
            snapshot.Add((item.Id, count));
        }

        if (snapshot.SequenceEqual(_shownItems)) return;
        _shownItems = snapshot;

        SetItems(ownedItems);
    }

    private void SetItems(List<Item> items)
    {
        _itemComponents = [];
        Point itemComponentLocation = _startingLocation;
        int itemSize = 48;
        int padding = 2;
        int itemsPerRow = _width / (itemSize + padding);

        for (int i = 0; i < items.Count; i++)
        {
            var itemComponent = new DrawableItem(Game, itemComponentLocation, itemSize, items[i].IconIndex, numberOfItem: GameData.PlayerInventory[items[i].Id], numberRequired: null);
            itemComponent.Initialize();
            _itemComponents.Add(itemComponent);

            if ((i + 1) % itemsPerRow == 0)
            {
                itemComponentLocation.X = _startingLocation.X;
                itemComponentLocation.Y += itemSize + padding;
            }
            else itemComponentLocation.X += itemSize + padding;
        }
    }

    #endregion
}