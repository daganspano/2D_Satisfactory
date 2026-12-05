using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public class CraftInventoryDisplay : DrawableGameComponent
{
    private SpriteBatch _spriteBatch;
    private Background _background;
    private RelevantItems _relevantItems;
    private SpriteFont _font;

    public CraftInventoryDisplay(Game game, Rectangle bounds, int padding, GetCraftingInfoDelegate getCraftingInfo, MoveItemsDelegate moveItems) : base(game)
    {
        _background = new Background(game, bounds, Color.Black * 0.8f);
        _relevantItems = new RelevantItems(
            game, 
            position: new Vector2(bounds.X + padding, bounds.Y + padding), 
            width: bounds.Width - 2 * padding, 
            getCraftingInfo, 
            moveItems
        );
    }

    protected override void LoadContent()
    {
        // Load SpriteBatch
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        
        // Load background
        _background.Initialize();

        // Load relevant items
        _relevantItems.Initialize();
        
        // Load font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");
    }

    public override void Update(GameTime gameTime)
    {
        _relevantItems.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        // Draw background
        _background.Draw(gameTime);

        // Draw relevant items
        _relevantItems.Draw(gameTime);

        DrawAllItems();
    }

    private void DrawAllItems()
    {
        
    }
}