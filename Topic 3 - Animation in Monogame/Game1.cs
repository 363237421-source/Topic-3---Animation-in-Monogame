
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Topic_3___Animation_in_Monogame
{
    public enum Screen
    {
        Intro, 
        TribbleYard,
        End
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Rectangle window;

        MouseState mouseState;

        Screen currentScreen;

        Texture2D tribbleGreyTexture;
        Texture2D tribbleBrownTexture;
        Texture2D tribbleCreamTexture;
        Texture2D tribbleOrangeTexture;
        Texture2D galaxyTexture;
        Texture2D tribbleIntroTexture;
        Texture2D tribbleGameOverTexture;

        Rectangle tribbleGreyRect;
        Rectangle tribbleBrownRect;
        Rectangle tribbleCreamRect;
        Rectangle tribbleOrangeRect;
        Rectangle tribbleIntroRect;

        Vector2 tribbleGreySpeed;
        Vector2 tribbleBrownSpeed;
        Vector2 tribbleCreamSpeed;
        Vector2 tribbleOrangeSpeed;

        SpriteFont spriteFont;

        int bounceCount;

        System.Random rng;

        SoundEffect tribbleCoo;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            rng = new System.Random();

            tribbleGreySpeed = new Vector2(2, 2);
            tribbleBrownSpeed = new Vector2(2, 0);
            tribbleCreamSpeed = new Vector2(0, 2);
            tribbleOrangeSpeed = new Vector2(2, 5);

            int tribbleSize = rng.Next(50, 101);

            tribbleGreyRect = new Rectangle(rng.Next(window.Width - tribbleSize), rng.Next(window.Height - tribbleSize), tribbleSize, tribbleSize);
            tribbleSize = rng.Next(50, 101);

            tribbleBrownRect = new Rectangle(rng.Next(window.Width - tribbleSize), rng.Next(window.Height - tribbleSize), tribbleSize, tribbleSize);

            tribbleSize = rng.Next(50, 101);
            tribbleCreamRect = new Rectangle(rng.Next(window.Width - tribbleSize), rng.Next(window.Height - tribbleSize), tribbleSize, tribbleSize);
            tribbleSize = rng.Next(50, 101);
            tribbleOrangeRect = new Rectangle(rng.Next(window.Width - tribbleSize), rng.Next(window.Height - tribbleSize), tribbleSize, tribbleSize);

            currentScreen = Screen.Intro;


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here

            galaxyTexture = Content.Load<Texture2D>("Galaxy");
            tribbleGreyTexture = Content.Load<Texture2D>("tribbleGrey");
            tribbleBrownTexture = Content.Load<Texture2D>("tribbleBrown");
            tribbleCreamTexture = Content.Load<Texture2D>("tribbleCream");
            tribbleOrangeTexture = Content.Load<Texture2D>("tribbleOrange");
            tribbleCoo = Content.Load<SoundEffect>("tribble_coo");
            tribbleIntroTexture = Content.Load<Texture2D>("tribble_intro");
            tribbleGameOverTexture = Content.Load<Texture2D>("gameoverscreen");
            spriteFont = Content.Load<SpriteFont>("File");
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            if (currentScreen == Screen.Intro)
            {
                if (mouseState.LeftButton == ButtonState.Pressed)
                    currentScreen = Screen.TribbleYard;

            }
            else if (currentScreen == Screen.TribbleYard)
            {
                // Your previous tribble moving code should go here
                tribbleGreyRect.X += (int)tribbleGreySpeed.X;
                if (tribbleGreyRect.Right > window.Width || tribbleGreyRect.Left < 0)
                {
                    tribbleGreySpeed.X *= -1;
                    bounceCount++;
                    tribbleCoo.Play();
                }

                tribbleGreyRect.Y += (int)tribbleGreySpeed.Y;
                if (tribbleGreyRect.Bottom > window.Height || tribbleGreyRect.Top < 0)
                {
                    tribbleGreySpeed.Y *= -1;
                    bounceCount++;
                    tribbleCoo.Play();
                }

                tribbleBrownRect.X += (int)tribbleBrownSpeed.X;
                if (tribbleBrownRect.Right > window.Width || tribbleBrownRect.Left < 0)
                {
                    tribbleBrownSpeed.X *= -1;
                    bounceCount++;
                    tribbleCoo.Play();
                }

                tribbleBrownRect.Y += (int)tribbleBrownSpeed.Y;
                if (tribbleBrownRect.Bottom > window.Height || tribbleBrownRect.Top < 0)
                {
                    tribbleBrownSpeed.Y *= -1;
                    bounceCount++;
                }


                tribbleCreamRect.X += (int)tribbleCreamSpeed.X;
                if (tribbleCreamRect.Right > window.Width || tribbleCreamRect.Left < 0)
                {
                    tribbleCreamSpeed.X *= -1;
                    bounceCount++;
                    tribbleCoo.Play();
                }

                tribbleCreamRect.Y += (int)tribbleCreamSpeed.Y;
                if (tribbleCreamRect.Bottom > window.Height || tribbleCreamRect.Top < 0)
                {
                    tribbleCreamSpeed.Y *= -1;
                    bounceCount++;
                    tribbleCoo.Play();
                }

                tribbleOrangeRect.X += (int)tribbleOrangeSpeed.X;
                if (tribbleOrangeRect.Left > window.Width)
                {
                    tribbleOrangeRect.X = -tribbleOrangeRect.Width;
                    bounceCount++;
                    tribbleCoo.Play();
                }
                else if (tribbleOrangeRect.Right < 0)
                {
                    tribbleOrangeRect.X = window.Width;
                    bounceCount++;
                    tribbleCoo.Play();
                }


                tribbleOrangeRect.Y += (int)tribbleOrangeSpeed.Y;
                if (tribbleOrangeRect.Top > window.Height)
                {
                    tribbleOrangeRect.Y = -tribbleOrangeRect.Height;
                    bounceCount++;
                    tribbleCoo.Play();
                }
                else if (tribbleOrangeRect.Bottom < 0)
                {
                    tribbleOrangeRect.Y = window.Height;
                    bounceCount++;
                    tribbleCoo.Play();
                }
                if (bounceCount == 30)
                {
                    currentScreen = Screen.End;
                }
            }
            // TODO: Add your update logic here
           

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            if (currentScreen == Screen.Intro)
            {
                _spriteBatch.Draw(tribbleIntroTexture, new Rectangle(0, 0, window.Width, window.Height), Color.White);
            }
            else if (currentScreen == Screen.End)
            {
                _spriteBatch.Draw(tribbleGameOverTexture, new Rectangle(0, 0, window.Width, window.Height), Color.White);
            }
            else if (currentScreen == Screen.TribbleYard)
            {
                // Your previous tribble drawing code should go here

                _spriteBatch.Draw(galaxyTexture, window, Color.White);

                _spriteBatch.Draw(tribbleGreyTexture, tribbleGreyRect, Color.White);

                _spriteBatch.Draw(tribbleBrownTexture, tribbleBrownRect, Color.White);

                _spriteBatch.Draw(tribbleCreamTexture, tribbleCreamRect, Color.White);

                _spriteBatch.Draw(tribbleOrangeTexture, tribbleOrangeRect, Color.White);

                _spriteBatch.DrawString(spriteFont, bounceCount.ToString("0"), new Vector2(270, 200), Color.White);

            }
            
                _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
