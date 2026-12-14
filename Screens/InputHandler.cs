using _2D_Satisfactory.Components.CharacterClasses;
using _2D_Satisfactory.ParticleClasses;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace _2D_Satisfactory.Screens;

/// <summary>
/// Handles basic player inputs.
/// </summary>
public class InputHandler : GameComponent
{
    #region Private Fields

    private const float ScrollZoomStep = 0.1f;
    private const float TriggerZoomSpeed = 1.5f;

    private double _interactionTimer;
    private double _miningSpeed;
    private HandMiningParticleSystem _miningParticles;
    private bool _wasEscDown;
    
    private MouseState _previousMouseState;
    private KeyboardState _previousKeyboardState;
    private GamePadState _previousGamePadState;

    private Func<ScreenManagerState> _getScreenState;
    private Action<string> _handleOpenMenu;
    private Action _handleToggleMusic;
    private Action _handleEscPressed;

    #endregion

    #region Constructor
    
    /// <summary>
    /// Initializes a new instance of the InputHandler class.
    /// </summary>
    /// <param name="game">The game instance to which this input handler belongs.</param>
    /// <param name="miningParticles">The particle system used for hand mining effects.</param>
    public InputHandler(Game game, HandMiningParticleSystem miningParticles, Func<ScreenManagerState> getScreenState, Action<string> onOpenMenu, Action onToggleMusic, Action onEscPressed) : base(game)
    {
        _interactionTimer = 0f;
        _miningSpeed = 0.5f;
        _miningParticles = miningParticles;
        _getScreenState = getScreenState;
        _handleOpenMenu = onOpenMenu;
        _handleToggleMusic = onToggleMusic;
        _handleEscPressed = onEscPressed;
    }

    #endregion

    #region Update
    
    /// <summary>
    /// Updates the input handler, processing player movement and interactions based on keyboard and gamepad input.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    public override void Update(GameTime gameTime)
    {
        if (Game.IsActive)
        {
            MouseState mouseState = Mouse.GetState();
            KeyboardState keyboardState = Keyboard.GetState();
            GamePadState gamePadState = GamePad.GetState(PlayerIndex.One);

            if (mouseState != _previousMouseState) GameData.CurrentControlType = ControlType.Mouse;
            else if (keyboardState != _previousKeyboardState) GameData.CurrentControlType = ControlType.Keyboard;
            else if (gamePadState != _previousGamePadState) GameData.CurrentControlType = ControlType.Gamepad;
            if (keyboardState.IsKeyDown(Keys.F10) && !_previousKeyboardState.IsKeyDown(Keys.F10)) _handleToggleMusic();

            HandleEsc(keyboardState, gamePadState);

            if (_getScreenState() != ScreenManagerState.Idle) return;
            
            HandleMovement(gameTime, keyboardState, gamePadState);
            HandleInteraction(gameTime, keyboardState, gamePadState);
            HandleZoom(gameTime, mouseState, gamePadState);

            // Debugging: Add smart plating to inventory for testing purposes
            if (keyboardState.IsKeyDown(Keys.Y))
            {
                if (!GameData.PlayerInventory.ContainsKey("smartPlate")) GameData.PlayerInventory["smartPlate"] = 0;
                GameData.PlayerInventory["smartPlate"]++;
            }

            _previousMouseState = mouseState;
            _previousKeyboardState = keyboardState;
            _previousGamePadState = gamePadState;
        }
    }

    #endregion

    #region Handle Escape
    
    private void HandleEsc(KeyboardState keyboardState, GamePadState gamePadState)
    {
        bool isEscDown = (keyboardState.IsKeyDown(Keys.Escape) && !_previousKeyboardState.IsKeyDown(Keys.Escape)) || 
            (gamePadState.IsButtonDown(Buttons.Start) && !_previousGamePadState.IsButtonDown(Buttons.Start));

        if (isEscDown && !_wasEscDown) _handleEscPressed();

        _wasEscDown = isEscDown;
    }

    #endregion

    #region Handle Movement
    
    /// <summary>
    /// Handles player movement based on keyboard and gamepad input, updating the player's position and direction accordingly. It also checks for edge collisions to prevent the player from moving outside the game boundaries.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    private void HandleMovement(GameTime gameTime, KeyboardState keyboardState, GamePadState gamePadState)
    {
        // Get Keyboard Input
        Vector2 keyboardMovement = new Vector2(
            (keyboardState.IsKeyDown(Keys.D) || keyboardState.IsKeyDown(Keys.Right)) ? 1 
                : (keyboardState.IsKeyDown(Keys.A) || keyboardState.IsKeyDown(Keys.Left)) ? -1 : 0,
            (keyboardState.IsKeyDown(Keys.S) || keyboardState.IsKeyDown(Keys.Down)) ? 1 
                : (keyboardState.IsKeyDown(Keys.W) || keyboardState.IsKeyDown(Keys.Up)) ? -1 : 0
        );
        
        // Get Gamepad Input
        Vector2 leftThumbStick = gamePadState.ThumbSticks.Left * new Vector2(1, -1);

        // Combine inputs and clamp to ensure the direction vector is within the range of -1 to 1 for both axes
        Vector2 characterDirection = Vector2.Clamp(leftThumbStick + keyboardMovement, new Vector2(-1, -1), new Vector2(1, 1));

        // Adjust for edges
        List<string> collisions = CollisionHandler.CheckCollisions(GameData.PlayerHitBox, characterDirection);
        if (collisions.Contains("x")) characterDirection.X = 0;
        if (collisions.Contains("y")) characterDirection.Y = 0;
        
        // Update whether the player is and was moving
        GameData.IsPlayerMoving = characterDirection != Vector2.Zero;

        // Update the player's position if the character is moving.
        if (characterDirection != Vector2.Zero)
        {
            characterDirection.Normalize();
            GameData.PlayerPosition += (characterDirection * GameData.PlayerSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds).ToPoint();

            // Update the player's direction based on the movement direction
            if (Math.Abs(characterDirection.X) < Math.Abs(characterDirection.Y)) GameData.PlayerDirection = characterDirection.Y > 0 ? DirectionFrame.Down : DirectionFrame.Up;
            else GameData.PlayerDirection = characterDirection.X > 0 ? DirectionFrame.Right : DirectionFrame.Left;
        }
    }

    #endregion

    #region Handle Interaction
    
    /// <summary>
    /// Handles player interactions based on keyboard and gamepad input, allowing the player to perform actions such as mining. The method checks for specific interaction keys and updates the player's inventory and particle effects accordingly.
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    private void HandleInteraction(GameTime gameTime, KeyboardState keyboardState, GamePadState gamePadState)
    {
        if (keyboardState.IsKeyDown(Keys.E) || gamePadState.IsButtonDown(Buttons.X))
        {
            switch (GameData.PlayerInteraction)
            {
                case "handMineIronOre":
                    _interactionTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (_interactionTimer >= _miningSpeed)
                    {
                        // Add iron ore to inventory
                        if (!GameData.PlayerInventory.ContainsKey("ironOre")) GameData.PlayerInventory["ironOre"] = 0;
                        GameData.PlayerInventory["ironOre"]++;
                        _interactionTimer -= _miningSpeed;

                        // Emit mining particles
                        var particleDisplacement = GameData.PlayerDirection switch
                        {
                            DirectionFrame.Down => new Vector2(0, GameData.PlayerHitBox.Height * 0.75f),
                            DirectionFrame.Left => new Vector2(-GameData.PlayerHitBox.Width * 0.75f, GameData.PlayerHitBox.Height * 0.25f),
                            DirectionFrame.Right => new Vector2(GameData.PlayerHitBox.Width * 0.75f, GameData.PlayerHitBox.Height * 0.25f),
                            _ => Vector2.Zero
                        };
                        _miningParticles.PlaceParticles(GameData.PlayerHitBox.Center.ToVector2() + particleDisplacement);
                    }
                    break;
                case "openCraftingMenu":
                    _handleOpenMenu("craftingBench");
                    break;
                case "openAssemblerMenu":
                    _handleOpenMenu("assembler");
                    break;
                default:
                    _interactionTimer = 0;
                    break;
            }
        }
        else _interactionTimer = 0;
    }

    #endregion

    #region Handle Zoom

    /// <summary>
    /// Handles zooming the game world. The mouse scroll wheel zooms by a fixed step per notch, and the gamepad triggers zoom continuously while held (right zooms in, left zooms out).
    /// </summary>
    /// <param name="gameTime">Provides a snapshot of timing values.</param>
    /// <param name="mouseState">The current state of the mouse.</param>
    /// <param name="gamePadState">The current state of the gamepad.</param>
    private void HandleZoom(GameTime gameTime, MouseState mouseState, GamePadState gamePadState)
    {
        // One scroll wheel notch is reported as 120 units
        int scrollDelta = mouseState.ScrollWheelValue - _previousMouseState.ScrollWheelValue;
        float scrollZoom = scrollDelta / 120f * ScrollZoomStep;
        float triggerZoom = (gamePadState.Triggers.Right - gamePadState.Triggers.Left) * TriggerZoomSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;

        GameData.Zoom += scrollZoom + triggerZoom;
    }

    #endregion
}