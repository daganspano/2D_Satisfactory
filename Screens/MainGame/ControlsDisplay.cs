using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Screens.MainGame;

/// <summary>
/// Represents a display component that shows the current controls available to the player in the game.
/// </summary>
public class ControlsDisplay : DrawableGameComponent
{
    private SpriteBatch _spriteBatch;
    private SpriteFont _font;
    private List<string> _controlTexts;
    private Func<ScreenManagerState> _getScreenState;

    public ControlsDisplay(Game game, Func<ScreenManagerState> getScreenState) : base(game)
    {
        _controlTexts = [];
        _getScreenState = getScreenState;
    }
    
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
        _controlTexts = [];
        ControlType controlType = GameData.CurrentControlType;

        _controlTexts.Add(GetEscText(controlType));

        if (_getScreenState() == ScreenManagerState.Idle) 
        {
            _controlTexts.Add(controlType == ControlType.Gamepad ? "Move: Left Stick" : "Move: WASD");
        }

        string interactionControl = GetInteractionText(controlType);
        if (interactionControl != null) _controlTexts.Add(interactionControl);

        _controlTexts.AddRange(GetCraftingMenuTexts(controlType));
    }

    /// <summary>
    /// Draws the control instructions on the screen using the sprite batch and font. This method is called every frame and renders the current list of control texts at a specified position on the screen. The control instructions are displayed in a horizontal layout, with each instruction separated by a defined spacing. The text color is set to white for visibility against the game background.
    /// </summary>
    /// <param name="gameTime">The current game time.</param>
    public override void Draw(GameTime gameTime)
    {
        Update(gameTime);

        _spriteBatch.Begin();

        Vector2 textPosition = new Vector2(10, GameData.ScreenSize.Y - 30);

        foreach (string controlText in _controlTexts)
        {
            Vector2 textSize = _font.MeasureString(controlText);
            _spriteBatch.DrawString(_font, controlText, textPosition, Color.White);
            textPosition = new Vector2(textPosition.X + textSize.X + 20, textPosition.Y);
        }
        
        _spriteBatch.End();
    }

    private string GetEscText(ControlType controlType)
    {
        string action = _getScreenState() switch
        {
            ScreenManagerState.Idle => "Pause",
            ScreenManagerState.Paused => "Resume",
            _ => "Close Menu",
        };
        string actionKey = controlType == ControlType.Gamepad ? "Start" : "Esc";
        return $"{action}: {actionKey}";
    }

    private string GetInteractionText(ControlType controlType)
    {
        if (_getScreenState() != ScreenManagerState.Idle) return null;

        string actionKey = controlType == ControlType.Gamepad ? "X" : "E";

        return GameData.PlayerInteraction switch
        {
            "handMineIronOre" => $"Mine: {actionKey}",
            "openCraftingMenu" => $"Open Crafting Menu: {actionKey}",
            "openAssemblerMenu" => $"Open Assembler Menu: {actionKey}",
            _ => null,
        };
    }

    private List<string> GetCraftingMenuTexts(ControlType controlType)
    {
        if (
            _getScreenState() != ScreenManagerState.InAssemblerMenu && 
            _getScreenState() != ScreenManagerState.InCraftingMenu
        ) return [];

        List<string> controls = [];

        string actionKey = controlType == ControlType.Gamepad ? "DPad Up/Down" : "W/S / Mouse";
        controls.Add($"Change Recipe: {actionKey}");

        actionKey = controlType == ControlType.Gamepad ? "DPad Left/Right" : "Left/Right Arrows / Mouse";
        controls.Add($"Select Relevant Item: {actionKey}");

        actionKey = controlType == ControlType.Gamepad ? "RB" : "Space / RMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) controls.Add($"Move one item to Machine: {actionKey}");

        actionKey = controlType == ControlType.Gamepad ? "Y" : "Enter / LMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) controls.Add($"Move all items to Machine: {actionKey}");

        actionKey = controlType == ControlType.Gamepad ? "B" : "Backspace / RMB";
        if (_getScreenState() == ScreenManagerState.InAssemblerMenu) controls.Add($"Move all outputs from Machine: {actionKey}");

        actionKey = controlType == ControlType.Gamepad ? "A" : "Space";
        if (_getScreenState() == ScreenManagerState.InCraftingMenu) controls.Add($"Craft: {actionKey}");

        return controls;
    }
}