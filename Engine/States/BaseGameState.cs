using GuessWordMG.Engine.Input;
using GuessWordMG.Engine.Objects;
using GuessWordMG.Engine.Sound;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuessWordMG.Engine.States
{
    public abstract class BaseGameState
    {
        private const string FallbackTexture = "Empty";

        private readonly List<BaseGameObject> _gameObjects = new List<BaseGameObject>();
        private ContentManager _contentManager;

        protected SoundManager _soundManager = new SoundManager();
        protected int _viewportWidth;
        protected int _viewportHeight;
        protected InputManager InputManager { get; set; }

        public void Initialize(ContentManager contentManager, int viewportWidth, int viewportHeight)
        {
            _contentManager = contentManager;
            _viewportWidth = viewportWidth;
            _viewportHeight = viewportHeight;

            SetInputManager();
        }

        public abstract void LoadContent();
        public abstract void HandleInput(GameTime gameTime);
        public virtual void UpdateGameState(GameTime gameTime) { }

        public event EventHandler<BaseGameState> OnStateSwitched;
        public event EventHandler<BaseGameStateEvent> OnEventNotification;
        protected abstract void SetInputManager();

        public void Update(GameTime gameTime)
        {
            InputManager.Update(gameTime);
            HandleInput(gameTime);

            UpdateGameState(gameTime);

            _soundManager.PlaySoundtrack();
        }

        public void UnloadContent()
        {
            _contentManager.Unload();
        }

        protected Texture2D LoadTexture(string textureName)
        {
            var texture = _contentManager.Load<Texture2D>(textureName);

            return texture ?? _contentManager.Load<Texture2D>(FallbackTexture);
        }

        public SpriteFont LoadFont(string fontName)
        {
            return _contentManager.Load<SpriteFont>(fontName);
        }

        protected SoundEffect LoadSound(string soundName)
        {
            return _contentManager.Load<SoundEffect>(soundName);
        }

        protected void NotifyEvent(BaseGameStateEvent gameEvent, object argument = null)
        {
            OnEventNotification?.Invoke(this, gameEvent);

            foreach (var gameObject in _gameObjects)
            {
                gameObject.OnNotify(gameEvent);
            }

            _soundManager.OnNotify(gameEvent);
        }

        protected void SwitchState(BaseGameState gameState)
        {
            OnStateSwitched?.Invoke(this, gameState);
        }

        protected void AddGameObject(BaseGameObject gameObject)
        {
            _gameObjects.Add(gameObject);
        }

        protected void RemoveGameObject(BaseGameObject gameObject)
        {
            _gameObjects.Remove(gameObject);
        }

        public virtual void Render(SpriteBatch spriteBatch)
        {
            foreach (var gameObject in _gameObjects.OrderBy(x => x.zIndex))
            {
#if DEBUG
                //gameObject.RenderBoundingBox(spriteBatch);
#endif

                gameObject.Render(spriteBatch);

            }
        }
    }
}
