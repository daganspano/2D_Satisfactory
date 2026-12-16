using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Components.ButtonClasses;

/// <summary>
/// Represents a group of buttons, allowing navigation and selection using mouse, keyboard, or gamepad input.
/// </summary>
public class ButtonGroup : DrawableGameComponent
{
    #region Constants
    
    private const float ButtonScale = 0.7f;
    private const float ButtonHeightScaled = 88 * ButtonScale;
    private const int ButtonPadding = 8;

    #endregion

    #region Private Fields

    private static SpriteBatch _spriteBatch;
    private List<Button> _buttons;
    private int _selectedButtonIndex;
    private bool _wasPreviouslyDown;
    private bool _wasPreviouslyUp;
    private Point _previousMousePosition;
    private readonly float _yPosition; 
    private bool _isContentLoaded;

    #endregion

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the ButtonGroup class with the specified game, button labels and actions, and vertical position.
    /// </summary>
    /// <param name="game">The game instance.</param>
    /// <param name="labelsAndActions">A dictionary containing button labels and their corresponding actions.</param>
    /// <param name="yPosition">The vertical position of the button group on the screen.</param>
    public ButtonGroup(Game game, Dictionary<string, Action> labelsAndActions, float yPosition) : base(game)
    {
        _yPosition = yPosition;
        SetButtons(labelsAndActions);
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Calculates the total height of the button group based on the number of buttons, their scaled height, and padding between them.
    /// </summary>
    /// <param name="numberOfButtons">The number of buttons in the group.</param>
    /// <returns>The total height of the button group.</returns>
    public static float GetHeight(int numberOfButtons) => numberOfButtons * (ButtonHeightScaled + ButtonPadding) - ButtonPadding;

    /// <summary>
    /// Sets the buttons in the group based on the provided dictionary of labels and actions, creating new Button instances for each entry.
    /// </summary>
    /// <param name="labelsAndActions">A dictionary containing button labels and their corresponding actions.</param>
    public void SetButtons(Dictionary<string, Action> labelsAndActions)
    {
        _buttons = new List<Button>();
        int i = 0;
        foreach (var label in labelsAndActions.Keys)
        {
            _buttons.Add(new Button(label, ButtonScale, _yPosition + i * (ButtonPadding + ButtonHeightScaled), labelsAndActions[label]));
            i++;
        }

        if (_isContentLoaded)
            foreach (var button in _buttons) button.LoadContent(Game.Content);

        _selectedButtonIndex = -1;
    }

    #endregion

    #region DrawableGameComponent Methods

    /// <summary>
    /// Loads the content for all buttons in the group.
    /// </summary>
    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);

        foreach (var button in _buttons) button.LoadContent(Game.Content);

        _isContentLoaded = true;
    }

    /// <summary>
    /// Updates the state of the button group, handling mouse and keyboard/gamepad input to determine which button is selected and updating each button's state accordingly.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        if (!Visible) return;

        Point currentMousePosition = Mouse.GetState().Position;

        if (currentMousePosition != _previousMousePosition) UpdateSelectedButtonWithMouse(currentMousePosition);
        else UpdateSelectedButtonWithoutMouse();

        _previousMousePosition = currentMousePosition;

        for (int i = 0; i < _buttons.Count; i++) _buttons[i].Update(_selectedButtonIndex == i);
    }

    /// <summary>
    /// Draws all buttons in the group to the specified sprite batch.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Draw(GameTime gameTime)
    {
        if (!Visible) return;
        
        _spriteBatch.Begin();
        foreach (var button in _buttons) button.Draw(_spriteBatch);
        _spriteBatch.End();
    }

    #endregion

    #region Private Methods

    /// <summary>
    /// Updates the selected button based on the current mouse position, checking if the mouse is over any button in the group.
    /// </summary>
    /// <param name="currentMousePosition">The current position of the mouse cursor.</param>
    private void UpdateSelectedButtonWithMouse(Point currentMousePosition)
    {
        _selectedButtonIndex = -1;

        for (int i = 0; i < _buttons.Count; i++)
        {
            var button = _buttons[i];
            if (!(currentMousePosition.X < button.ButtonPosition.X 
                || currentMousePosition.X > button.ButtonPosition.X + button.ButtonWidthScaled 
                || currentMousePosition.Y < button.ButtonPosition.Y 
                || currentMousePosition.Y > button.ButtonPosition.Y + button.ButtonHeightScaled
            ))
            {
                _selectedButtonIndex = i;
                break;
            }
        }
    }

    /// <summary>
    /// Updates the selected button based on keyboard and gamepad input, allowing navigation through the buttons without using the mouse.
    /// </summary>
    private void UpdateSelectedButtonWithoutMouse()
    {
        MenuNavigation.TryMoveIndex(
            index: ref _selectedButtonIndex, 
            itemCount: _buttons.Count, 
            previousKey: Keys.Up, 
            nextKey: Keys.Down, 
            isHorizontal: false, 
            wasPreviouslyPrevious: ref _wasPreviouslyUp, 
            wasPreviouslyNext: ref _wasPreviouslyDown
        );
    }
    
    #endregion
}