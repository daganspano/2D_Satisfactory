using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

public class CraftInventoryDisplay : DrawableGameComponent
{
    private SpriteFont _font;
    private Background _background;

    public CraftInventoryDisplay(Game game, Rectangle bounds) : base(game)
    {
        _background = new Background(game, bounds, Color.Black * 0.8f);
    }

    protected override void LoadContent()
    {
        // Load font
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");
        
        // Load background
        _background.Initialize();
    }

    public override void Draw(GameTime gameTime)
    {
        // Draw background
        _background.Draw(gameTime);
    }
}