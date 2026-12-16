using _2D_Satisfactory.Components;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
namespace _2D_Satisfactory.Screens.Inventory;


public class InventoryScreen : Screen
{
    #region Constants

    private static readonly Point Background1Size = new Point(1000, 400);
    private static readonly Point Padding = new Point(12);

    #endregion

    #region Constructor

    public InventoryScreen(Game game)
    {
        Background background1 = new Background(
            game, 
            bounds: new Rectangle((GameData.ScreenSize.ToPoint() - Background1Size) / 2, Background1Size),
            Color.Black * 0.4f
        );
        Background background2 = new Background(
            game, 
            bounds: new Rectangle(background1.Bounds.Location + Padding, background1.Bounds.Size - 2 * Padding),
            Color.Black * 0.8f
        );
        ItemsDisplay itemsDisplay = new ItemsDisplay(
            game, 
            position: (background2.Bounds.Location + Padding).ToVector2(),
            width: background2.Bounds.Width - 2 * Padding.X,
            labelText: "Inventory"
        )
        {
            LabelScale = 1
        };

        Components.Add(background1);
        Components.Add(background2);
        Components.Add(itemsDisplay);
    }

    #endregion
}