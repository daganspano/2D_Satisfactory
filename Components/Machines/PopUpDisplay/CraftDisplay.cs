using _2D_Satisfactory.Data;
using _2D_Satisfactory.Screens.MainGame;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Linq;

namespace _2D_Satisfactory.Components.Machines.PopUpDisplay;

/// <summary>
/// Represents the display component in the crafting screen that shows the input items, output items, and progress of the crafting process. This class handles the rendering of the crafting interface, including the background, labels, ingredient and result slots, and progress bar. It also manages the state of the crafting process by updating the display based on the provided input and output items, as well as the hits required and completed.
/// </summary>
public class CraftDisplay : DrawableGameComponent
{
    #region Private Fields

    private SpriteBatch _spriteBatch;
    private readonly GetCraftingInfoDelegate _getCraftingInfo;
    private readonly MoveItemsDelegate _moveItems;

    // background fields
    private Texture2D _pixel;
    private Rectangle _backgroundBounds;

    // arrow fields
    private Texture2D _arrow;
    private Rectangle _arrowBounds;

    // ingredient/result fields
    private List<Recipe.Item> _inputItems;
    private List<Recipe.Item> _outputItems;
    private List<DrawableItem> _ingredientComponents;
    private List<Point> _ingredientLocations;
    private List<DrawableItem> _resultComponents;
    private List<Point> _resultLocations;

    // progress bar fields
    private float _progress;
    private Rectangle _progressBarBounds;

    // label fields
    private SpriteFont _labelFont;
    private string _labelText;
    private Vector2 _labelPosition;

    // input fields
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;
    private GamePadState _previousGamePadState;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="CraftDisplay"/> class with the specified game. The constructor sets up the necessary properties for the crafting display, including initializing the input and output item lists, hits required, and hits completed. It also prepares the display for rendering by setting up the background, arrow, ingredient, result, and progress bar bounds.
    /// </summary>
    /// <param name="game">The game instance that this craft display belongs to.</param>
    /// <param name="getCraftingInfo">A delegate to get crafting information.</param>
    /// <param name="moveItems">A delegate to handle moving items.</param>
    public CraftDisplay(Game game, GetCraftingInfoDelegate getCraftingInfo, MoveItemsDelegate moveItems) : base(game)
    {
        _getCraftingInfo = getCraftingInfo;
        _moveItems = moveItems;
        _labelText = "Iron Ingots";
        _inputItems = new List<Recipe.Item>();
        _outputItems = new List<Recipe.Item>();
        SetBounds();
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content for the crafting display, including initializing the bounds for the display elements, creating the SpriteBatch, loading the pixel texture, loading the arrow texture, and setting up the label font and position. This method is called when the component is added to the game and is responsible for preparing the visual elements of the crafting display for rendering.
    /// </summary>
    protected override void LoadContent()
    {
        // Initialize the SpriteBatch
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

        // Initialize the pixel texture.
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);

        LoadArrow();
        
        // Initialize the label.
        _labelFont = Game.Content.Load<SpriteFont>("Orbitron-Regular");
        Vector2 labelSize = _labelFont.MeasureString(_labelText);
        _labelPosition = new Vector2(_backgroundBounds.Center.X - labelSize.X / 2, _backgroundBounds.Top + 10);
    }

    /// <summary>
    /// Updates the crafting display with the latest crafting information. This method refreshes the recipe label, rebuilds the item components when the recipe's items change, and updates the quantities and progress shown.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        // Get the updated crafting information from the delegate
        var (pluralRecipeName, inputItems, outputItems, progress) = _getCraftingInfo();

        // Update the label text and position based on the plural recipe name
        pluralRecipeName ??= string.Empty;
        if (_labelText != pluralRecipeName)
        {
            _labelText = pluralRecipeName;
            Vector2 labelSize = _labelFont.MeasureString(_labelText);
            _labelPosition = new Vector2(_backgroundBounds.Center.X - labelSize.X / 2, _backgroundBounds.Top + 10);
        }

        // Rebuild the item components if the items have changed
        bool itemsChanged = !inputItems.Select(item => item.Id).SequenceEqual(_inputItems.Select(item => item.Id))
            || !outputItems.Select(item => item.Id).SequenceEqual(_outputItems.Select(item => item.Id));

        // Update the display information with the new crafting data
        _inputItems = [ .. inputItems ];
        _outputItems = [ .. outputItems ];
        _progress = progress;

        if (itemsChanged) SetItems();

        UpdateItems(gameTime);
    }

    /// <summary>
    /// Draws the crafting display on the screen, including the background, labels, ingredient and result slots, progress bar, and any other visual elements associated with the crafting process. This method is called during the game's draw cycle and is responsible for rendering the current state of the crafting display based on the provided input and output items, as well as the hits required and completed. It ensures that the player can visually track their progress in crafting items.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        _spriteBatch.Begin();

        // Draw Background
        _spriteBatch.Draw(_pixel, _backgroundBounds, Color.Black * 0.8f);

        // Draw Recipe Name
        _spriteBatch.DrawString(_labelFont, _labelText, _labelPosition, Color.White);

        // Draw Arrow
        _spriteBatch.Draw(_arrow, _arrowBounds, Color.White * 0.6f);

        DrawProgressBar();

        _spriteBatch.End();

        // Draw ingredients and results
        foreach (var item in _ingredientComponents) item.Draw(gameTime);
        foreach (var item in _resultComponents) item.Draw(gameTime);
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Loads the bounds for the crafting display elements, including the background, ingredient slot, arrow, result slot, and progress bar. This method calculates the positions and sizes of these elements based on the screen size and sets up the corresponding rectangles for rendering. It ensures that the crafting display is properly aligned and visually organized on the screen.
    /// </summary>
    private void SetBounds()
    {
        // Set the background bounds to be centered on the screen
        int backgroundWidth = 300;
        int backgroundHeight = 200;
        int backgroundX = ((int)GameData.ScreenSize.X - backgroundWidth) / 2;
        int backgroundY = ((int)GameData.ScreenSize.Y - backgroundHeight) / 2 - 75;
        _backgroundBounds = new Rectangle(backgroundX, backgroundY, backgroundWidth, backgroundHeight);

        SetItems();

        // Set the progress bar bounds
        int progressWidth = _backgroundBounds.Width - 40;
        int progressHeight = 10;
        int progressX = _backgroundBounds.Left + 20;
        int progressY = _backgroundBounds.Bottom - 30;
        _progressBarBounds = new Rectangle(progressX, progressY, progressWidth, progressHeight);
    }

    /// <summary>
    /// Builds the ingredient and result item components for the current input and output items. The items are centered horizontally within the background, with the arrow placed between the ingredients and the results.
    /// </summary>
    private void SetItems() 
    {
        // Set the padding and sizes, and get the total width of the items to center them
        int padding = 16;
        int ingredientSize = 40;
        Point arrowSize = new Point(10);
        int resultSize = 60;
        int itemsWidth = (ingredientSize + padding) * _inputItems.Count + arrowSize.X + padding 
            + (resultSize + padding) * _outputItems.Count - padding;

        // Set the ingredient components
        Point location = new Point(_backgroundBounds.Center.X - itemsWidth / 2, _backgroundBounds.Center.Y - ingredientSize / 2);
        _ingredientComponents = [];
        _ingredientLocations = [];
        for (int i = 0; i < _inputItems.Count; i++)
        {
            var ingredientComponent = new DrawableItem(
                Game,
                location,
                ingredientSize,
                itemPlural: Items.Get(_inputItems[i].Id).Plural,
                iconIndex: Items.Get(_inputItems[i].Id).IconIndex,
                numberOfItem: _inputItems[i].QuantityAvailable,
                numberRequired: _inputItems[i].QuantityRequired
            );
            ingredientComponent.Initialize();
            _ingredientComponents.Add(ingredientComponent);
            _ingredientLocations.Add(location);

            location.X += ingredientSize + padding;
        }

        // Set the arrow bounds
        location.Y = _backgroundBounds.Center.Y - arrowSize.Y / 2;
        _arrowBounds = new Rectangle(location, arrowSize);
        location.X += arrowSize.X + padding;

        // Set the result components
        location.Y = _backgroundBounds.Center.Y - resultSize / 2;
        _resultComponents = [];
        _resultLocations = [];
        for (int i = 0; i < _outputItems.Count; i++)
        {
            var resultComponent = new DrawableItem(
                Game,
                location,
                resultSize,
                itemPlural: Items.Get(_outputItems[i].Id).Plural,
                iconIndex: Items.Get(_outputItems[i].Id).IconIndex,
                numberOfItem: _outputItems[i].QuantityAvailable,
                numberRequired: null
            );
            resultComponent.Initialize();
            _resultComponents.Add(resultComponent);
            _resultLocations.Add(location);

            location.X += resultSize + padding;
        }
    }

    /// <summary>
    /// Updates the ingredient and result item components with their current quantities. This method also handles the mouse, keyboard, and gamepad input used to move output items out of the machine.
    /// </summary>
    private void UpdateItems(GameTime gameTime)
    {
        MouseState mouseState = Mouse.GetState();
        MouseState previousMouseState = _previousMouseState;
        _previousMouseState = mouseState;
        int ingredientSize = 40;
        int resultSize = 60;

        for (int i = 0; i < _ingredientComponents.Count; i++)
        {
            _ingredientComponents[i].UpdateState(
                isHovered: new Rectangle(_ingredientLocations[i], new Point(ingredientSize)).Contains(mouseState.Position),
                _ingredientLocations[i],
                numberOfItem: _inputItems[i].QuantityAvailable,
                numberRequired: _inputItems[i].QuantityRequired
            );

            _ingredientComponents[i].Update(gameTime);
        }

        for (int i = 0; i < _resultComponents.Count; i++)
        {
            bool isHovered = new Rectangle(_resultLocations[i], new Point(resultSize)).Contains(mouseState.Position);

            if (isHovered)
            {
                if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton != ButtonState.Pressed) 
                    _moveItems(_outputItems[i].Id, toMachine: false, howMany: "all");
                else if (mouseState.RightButton == ButtonState.Pressed && previousMouseState.RightButton != ButtonState.Pressed) 
                    _moveItems(_outputItems[i].Id, toMachine: false, howMany: "one");
            }

            if (
                (GamePad.GetState(PlayerIndex.One).IsButtonDown(Buttons.B) && 
                !_previousGamePadState.IsButtonDown(Buttons.B)) ||
                (Keyboard.GetState().IsKeyDown(Keys.Back) && 
                !_previousKeyboardState.IsKeyDown(Keys.Back))
            )
                _moveItems(_outputItems[i].Id, toMachine: false, howMany: "all");
        
            _resultComponents[i].UpdateState(
                isHovered: isHovered,
                _resultLocations[i],
                numberOfItem: _outputItems[i].QuantityRequired,
                numberRequired: _outputItems[i].QuantityAvailable
            );

            _resultComponents[i].Update(gameTime);
        }
    }

    /// <summary>
    /// Loads the arrow texture used in the crafting display. This method generates a simple arrow shape by creating a texture with a gradient effect, where the arrow is white and the surrounding area is transparent. The arrow is drawn in the center of the crafting display to indicate the direction of crafting from input items to output items. The generated texture is then assigned to the _arrow field for rendering during the Draw method.
    /// </summary>
    private void LoadArrow()
    {
        var data = new Color[_arrowBounds.Width * _arrowBounds.Height];
        for (int py = 0; py < _arrowBounds.Height; py++)
        {
            for (int px = 0; px < _arrowBounds.Width; px++)
            {
                var halfHeight = _arrowBounds.Height / 2f * (1 - (float)px / _arrowBounds.Width);
                var distFromCenter = System.Math.Abs(py + 0.5f - _arrowBounds.Height / 2f);
                data[py * _arrowBounds.Width + px] = distFromCenter <= halfHeight ? Color.White : Color.Transparent;
            }
        }
        _arrow = new Texture2D(Game.GraphicsDevice, _arrowBounds.Width, _arrowBounds.Height);
        _arrow.SetData(data);
    }

    /// <summary>
    /// Draws the progress bar, filling it in proportion to the current crafting progress.
    /// </summary>
    private void DrawProgressBar()
    {
        _spriteBatch.Draw(_pixel, _progressBarBounds, Color.White * 0.5f);
        if (_progress <= 0) return;
        _spriteBatch.Draw(_pixel, new Rectangle(
            _progressBarBounds.Left,
            _progressBarBounds.Top,
            (int)(_progressBarBounds.Width * _progress),
            _progressBarBounds.Height
        ), Color.DarkOrange);
    }

    #endregion
}