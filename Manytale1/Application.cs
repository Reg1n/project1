using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
namespace Manytale
{
    public class Application : Game
    {
        private GraphicsDeviceManager _graphics;
        public SpriteBatch _spriteBatch;
        public Point WindowSize => Window.ClientBounds.Size;
        Handler handler;
        public Application()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {          
            base.Initialize();
            Input.tf = this;
            
            Graphic.Init(this);
            _graphics.PreferredBackBufferWidth = 1020;
            _graphics.PreferredBackBufferHeight = 720;
            _graphics.ApplyChanges();
            handler = new Handler(this);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            BTG.Init(GraphicsDevice);

            TextureLoader.LoadFonts(Content);
            TextureLoader.LoadTextures(Content, GraphicsDevice);


        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float time = gameTime.ElapsedGameTime.Milliseconds / 400f;


            handler.Update(time);

            Input.Update(time);


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(0, 0.3f, 0.1f));
            //
            float time = gameTime.ElapsedGameTime.Milliseconds / 400f;

            _spriteBatch.Begin();

            
            _spriteBatch.End();


            handler.Draw(time);

            base.Draw(gameTime);
        }
    }
}
