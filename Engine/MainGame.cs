using GuessWordMG.Engine.States;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace GuessWordMG.Engine
{
    public class MainGame : Game
    {
        public static MainGame Instance { get; private set; }
        private BaseGameState _currentGameState;

        private GraphicsDeviceManager graphics;
        private SpriteBatch spriteBatch;

        private RenderTarget2D _renderTarget;
        private Rectangle _renderScaleRectangle;

        private int _designedResolutionWidth;
        private int _designedResolutionHeight;
        private float _designedResolutionAspectRatio;
        private BaseGameState _firstGameState;


        public MainGame(int screenWidth, int screenHeight, BaseGameState firstState)
        {
            Instance = this;

            Content.RootDirectory = "Content";
            graphics = new GraphicsDeviceManager(this);

            _firstGameState = firstState;
            _designedResolutionWidth = screenWidth;
            _designedResolutionHeight = screenHeight;
            _designedResolutionAspectRatio = screenWidth / (float)screenHeight;
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromMilliseconds(1000f / 30);
            graphics.SynchronizeWithVerticalRetrace = true;
            graphics.IsFullScreen = false;
            graphics.PreferredBackBufferWidth = _designedResolutionWidth;
            graphics.PreferredBackBufferHeight = _designedResolutionHeight;
            graphics.ApplyChanges();

            _renderTarget = new RenderTarget2D(graphics.GraphicsDevice, _designedResolutionWidth, _designedResolutionHeight, false,
                SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.DiscardContents);

            _renderScaleRectangle = GetScaleRectangle();

            base.Initialize();
        }

        public Vector2 ConvertToRenderScreen(Point pousePos)
        {
            var pos = pousePos - _renderScaleRectangle.Location;

            var scale = 1f;
            if (_renderScaleRectangle.X == 0) //horizontal lines
            {
                scale = _designedResolutionWidth / (float)_renderScaleRectangle.Width;
            }
            else //verical lines
            {
                scale = _designedResolutionHeight / (float)_renderScaleRectangle.Height;
            }

            return new Vector2(pos.X * scale, pos.Y * scale);
        }

        private Rectangle GetScaleRectangle()
        {
            var variance = 0.5;
            var actualAspectRatio = Window.ClientBounds.Width / (float)Window.ClientBounds.Height;

            Rectangle scaleRectangle;

            if (actualAspectRatio <= _designedResolutionAspectRatio)
            {
                var presentHeight = (int)(Window.ClientBounds.Width / _designedResolutionAspectRatio + variance);
                var barHeight = (Window.ClientBounds.Height - presentHeight) / 2;

                scaleRectangle = new Rectangle(0, barHeight, Window.ClientBounds.Width, presentHeight);
            }
            else
            {
                var presentWidth = (int)(Window.ClientBounds.Height * _designedResolutionAspectRatio + variance);
                var barWidth = (Window.ClientBounds.Width - presentWidth) / 2;

                scaleRectangle = new Rectangle(barWidth, 0, presentWidth, Window.ClientBounds.Height);
            }

            return scaleRectangle;
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            SwitchGameState(_firstGameState);
        }

        protected override void UnloadContent()
        {
            _currentGameState?.UnloadContent();
        }

        private void CurrentGameState_OnStateSwitched(object sender, BaseGameState e)
        {
            SwitchGameState(e);
        }

        private void SwitchGameState(BaseGameState gameState)
        {
            if (_currentGameState != null)
            {
                _currentGameState.OnStateSwitched -= CurrentGameState_OnStateSwitched;
                _currentGameState.OnEventNotification -= CurrentGameState_OnEventNotification;
                _currentGameState.UnloadContent();
            }

            _currentGameState = gameState;
            _currentGameState.Initialize(Content, graphics.GraphicsDevice.Viewport.Width, graphics.GraphicsDevice.Viewport.Height);
            _currentGameState.LoadContent();

            _currentGameState.OnStateSwitched += CurrentGameState_OnStateSwitched;
            _currentGameState.OnEventNotification += CurrentGameState_OnEventNotification;
        }

        private void CurrentGameState_OnEventNotification(object sender, BaseGameStateEvent e)
        {
            if (e is BaseGameStateEvent.GameQuit)
            {
                Exit();
            }
        }

        protected override void Update(GameTime gameTime)
        {
            _currentGameState.Update(gameTime);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            //Render to the Render Target
            GraphicsDevice.SetRenderTarget(_renderTarget);
            GraphicsDevice.Clear(Color.CornflowerBlue);
            spriteBatch.Begin();
            _currentGameState.Render(spriteBatch);
            spriteBatch.End();

            //Now render the scaled content
            graphics.GraphicsDevice.SetRenderTarget(null);
            graphics.GraphicsDevice.Clear(ClearOptions.Target, Color.Black, 1.0f, 0);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, SamplerState.PointClamp);
            spriteBatch.Draw(_renderTarget, _renderScaleRectangle, Color.White);
            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
