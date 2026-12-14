using System;
using _2D_Satisfactory.Screens.MainGame;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace _2D_Satisfactory.Components.Machines;

public class Assembler : DrawableGameComponent
{
    private SpriteBatch _spriteBatch;
    private Texture2D _atlas;
    private Rectangle _sourceRectangle;
    private int _animationFrame;
    private double _animationTimer;
    private const double AnimationSpeed = 0.1;
    private Texture2D _pixel;
    private Rectangle _hitBox;
    private Rectangle _interactionBounds;
    private MachineBuilding _building;
    private bool _isInInteractionRange;

    public Rectangle HitBox => _hitBox;

    public Assembler(Game game, MachineBuilding building) : base(game)
    {
        if (building.Orientation != "horizontal" && building.Orientation != "vertical")
        {
            throw new ArgumentException("Orientation must be either 'horizontal' or 'vertical'.");
        }

        _building = building;

        // Set the hitbox
        int tileSize = 16;
        Point location = building.Location * tileSize;
        Point size = new Point(4, 4) * tileSize;
        _hitBox = new Rectangle(location, size);

        // Set the interaction bounds
        location -= new Point(1, 1) * tileSize;
        size += new Point(2, 2) * tileSize;
        _interactionBounds = new Rectangle(location, size);

        // Set the source rectangle
        _animationFrame = 0;
        location = new Point(0, 0);
        size = new Point(64, 80);
        _sourceRectangle = new Rectangle(location, size);
    }

    protected override void LoadContent()
    {
        _atlas = Game.Content.Load<Texture2D>("assembler_atlas");
        _spriteBatch = new SpriteBatch(Game.GraphicsDevice);
        _pixel = new Texture2D(Game.GraphicsDevice, 1, 1);
        _pixel.SetData([Color.White]);
    }

    public override void Update(GameTime gameTime)
    {
        if (GameData.PlayerHitBox.Intersects(_interactionBounds))
        {
            _isInInteractionRange = true;
            GameData.InteractingBuilding = _building;
            GameData.PlayerInteraction = "openAssemblerMenu";
        }
        else
        {
            _isInInteractionRange = false;
        }

        UpdateFrame(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        int tileSize = 16;
        Vector2 location = _building.Location.ToVector2() * tileSize - new Vector2(0, 16);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp, transformMatrix: GameData.TransformMatrix);

        if (_isInInteractionRange) _spriteBatch.Draw(_pixel, _interactionBounds, Color.White * 0.4f);
        _spriteBatch.Draw(_atlas, location, _sourceRectangle, Color.White);
        
        _spriteBatch.End();
    }

    private void UpdateFrame(GameTime gameTime)
    {
        if (_building.IsProcessing)
        {
            _animationTimer += gameTime.ElapsedGameTime.TotalSeconds;

            if (_animationTimer >= AnimationSpeed)
            {
                _animationTimer = 0f;
                _animationFrame += 1;
                if (_animationFrame < 2 || _animationFrame > 9) _animationFrame = 2;
                _sourceRectangle.Y = _animationFrame * 80;
            }
        }
        else
        {
            _animationFrame = 0;
            _animationTimer = 0f;
            _sourceRectangle.Y = 0;
        }
    }
}