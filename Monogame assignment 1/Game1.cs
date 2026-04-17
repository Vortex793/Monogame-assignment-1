using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_assignment_1
{
    public class Game1 : Game
    {
        Texture2D lesPaul, drums, concertStage;
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;
       
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 500; 
            _graphics.ApplyChanges();
            this.Window.Title = "My First Monogame Project";
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            lesPaul = Content.Load<Texture2D>("lesPaul");
            drums = Content.Load<Texture2D>("Drums");
            concertStage = Content.Load<Texture2D>("concertStage");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();
            _spriteBatch.Draw(concertStage, Vector2.Zero, Color.White);
            _spriteBatch.Draw(lesPaul, new Vector2(0, 0), Color.White);
            _spriteBatch.Draw(drums, new Vector2(100, 100), Color.White);
            
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
