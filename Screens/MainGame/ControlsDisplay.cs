using _2D_Satisfactory.Components;
using _2D_Satisfactory.Types;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace _2D_Satisfactory.Screens.MainGame;

/// <summary>
/// Represents a display component that shows the current controls available to the player in the game.
/// </summary>
public class ControlsDisplay : DrawableGameComponent
{
    #region Constants

    private const int WindowPadding = 12;
    private const int ItemPadding = 8;
    private static readonly Point TextPadding = new Point(4);

    #endregion

    #region Private Fields

    private SpriteBatch _spriteBatch;
    private List<Background> _backgrounds;
    private SpriteFont _font;
    private Dictionary<string, string> _controlTexts;
    private readonly Func<ScreenManagerState> _getScreenState;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the ControlsDisplay class with the specified game and a way to get the current state of the screen manager.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="getScreenState">Gets the current state of the screen manager.</param>
    public ControlsDisplay(Game game, Func<ScreenManagerState> getScreenState) : base(game)
    {
        _controlTexts = new Dictionary<string, string>();
        _getScreenState = getScreenState;
        _backgrounds = new List<Background>();
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Initializes the content required for the controls display, including the sprite batch and font used for rendering text. This method is called when the component is added to the game and prepares it for drawing control instructions on the screen.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _font = Game.Content.Load<SpriteFont>("Orbitron-Regular");
    }

    /// <summary>
    /// Updates the list of control instructions based on the player's current interaction state. This method is called every frame and adjusts the displayed controls to reflect the actions available to the player, such as pausing the game or moving the character. The control texts are stored in a list and updated according to the player's interaction context.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Update(GameTime gameTime)
    {
        _controlTexts.Clear();
        ControlType controlType = GameData.CurrentControlType;

        AddEscText(controlType);

        AddTabText(controlType);

        if (_getScreenState() == ScreenManagerState.Idle) 
        {
            _controlTexts["Move: "] = controlType == ControlType.Gamepad ? "Left Stick" : "WASD";
            _controlTexts["Zoom: "] = controlType == ControlType.Gamepad ? "Triggers" : "Scroll Wheel";
        }

        AddInteractionText(controlType);

        AddCraftingMenuTexts(controlType);

        _backgrounds.Clear();
        for (int i = 0; i < _controlTexts.Count; i++)
        {
            KeyValuePair<string, string> controlText = _controlTexts.ElementAt(i);
            Vector2 textSize = _font.MeasureString(controlText.Key + controlText.Value);
            Point backgroundSize = textSize.ToPoint() + TextPadding * 2;
            Point backgroundLocation = new Point(WindowPadding, (int)GameData.ScreenSize.Y - WindowPadding - backgroundSize.Y * (i + 1) - ItemPadding * i);
            Rectangle backgroundBounds = new Rectangle(backgroundLocation, backgroundSize);
            _backgrounds.Add(new Background(Game, backgroundBounds, Color.Black * 0.5f));
            _backgrounds[i].Initialize();
        }
    }

    /// <summary>
    /// Draws the control instructions on the screen using the sprite batch and font. This method is called every frame and renders the current list of control texts at a specified position on the screen. The control instructions are displayed in a horizontal layout, with each instruction separated by a defined spacing. The text color is set to white for visibility against the game background.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        Update(gameTime);

        _backgrounds.ForEach(background => background.Draw(gameTime));

        _spriteBatch.Begin();

        for (int i = 0; i < _controlTexts.Count; i++)
        {
            KeyValuePair<string, string> controlText = _controlTexts.ElementAt(i);
            Vector2 keyTextPosition = (_backgrounds[i].Bounds.Location + TextPadding).ToVector2();
            _spriteBatch.DrawString(_font, controlText.Key, keyTextPosition, Color.White);
            Vector2 keyTextSize = _font.MeasureString(controlText.Key);
            Vector2 valueTextPosition = keyTextPosition + new Vector2(keyTextSize.X, 0);
            _spriteBatch.DrawString(_font, controlText.Value, valueTextPosition, Color.Orange);
        }
        
        _spriteBatch.End();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Gets the control text for the escape (keyboard) or start (gamepad) button, which pauses the game, resumes the game, or closes the open menu depending on the current screen state.
    /// </summary>
    /// <param name="controlType">The control type the player is currently using.</param>
    /// <returns>The control text for the escape or start button.</returns>
    private void AddEscText(ControlType controlType)
    {
        string key = _getScreenState() switch
        {
            ScreenManagerState.Idle => "Pause",
            ScreenManagerState.Paused => "Resume",
            _ => "Close Menu",
        };
        string value = controlType == ControlType.Gamepad ? "Start" : "Esc";
        _controlTexts[$"{key}: "] = value;
    }

    /// <summary>
    /// Gets the control text for the tab (keyboard) or back/view (gamepad) button, which opens the player's inventory. This method adds the appropriate control instruction to the list of control texts based on the current control type.
    /// </summary>
    /// <param name="controlType">The control type the player is currently using.</param>
    private void AddTabText(ControlType controlType)
    {
        if (_getScreenState() != ScreenManagerState.Idle && _getScreenState() != ScreenManagerState.InInventory) 
            return;
            
        string value = controlType == ControlType.Gamepad ? "Back/View" : "Tab";
        _controlTexts[$"{"Inventory"}: "] = value;
    }

    /// <summary>
    /// Gets the control text for the interaction currently available to the player, such as mining or opening a machine menu.
    /// </summary>
    /// <param name="controlType">The control type the player is currently using.</param>
    /// <returns>The control text for the interaction, or null if no interaction is available.</returns>
    private void AddInteractionText(ControlType controlType)
    {
        if (_getScreenState() != ScreenManagerState.Idle) return;

        string value = controlType == ControlType.Gamepad ? "X" : "E";

        switch (GameData.PlayerInteraction)
        {
            case PlayerInteraction.HandMineIronOre: 
                _controlTexts[$"Mine: "] = $"{value} (Hold)"; 
                break;
            case PlayerInteraction.OpenCraftingMenu: 
                _controlTexts[$"Open Crafting Menu: "] = value; 
                break;
            case PlayerInteraction.OpenAssemblerMenu: 
                _controlTexts[$"Open Assembler Menu: "] = value; 
                break;
        }
    }

    /// <summary>
    /// Gets the control texts for the crafting and assembler menus, such as changing the recipe, moving items, and crafting.
    /// </summary>
    /// <param name="controlType">The control type the player is currently using.</param>
    /// <returns>The list of control texts, which is empty if neither menu is open.</returns>
    private void AddCraftingMenuTexts(ControlType controlType)
    {
        if (
            _getScreenState() != ScreenManagerState.InAssemblerMenu && 
            _getScreenState() != ScreenManagerState.InCraftingMenu
        ) return;

        string value = controlType == ControlType.Gamepad ? "DPad U/D" : "W/S / Mouse";
        _controlTexts[$"Change Recipe: "] = value;

        value = controlType == ControlType.Gamepad ? "DPad L/R" : "L/R Arrows / Mouse";
        _controlTexts[$"Select Relevant Item: "] = value;

        value = controlType == ControlType.Gamepad ? "RB" : "Space / RMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) _controlTexts["Move one to Machine: "] = value;

        value = controlType == ControlType.Gamepad ? "Y" : "Enter / LMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) _controlTexts["Move all to Machine: "] = value;

        value = controlType == ControlType.Gamepad ? "B" : "Backspace / RMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) _controlTexts["Move all from Machine: "] = value;

        value = controlType == ControlType.Gamepad ? "A" : "Space";
        if (_getScreenState() == ScreenManagerState.InCraftingMenu) _controlTexts["Craft: "] = value;

        return;
    }

    #endregion
}