using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class PlayerController : GameComponent
    {
        InputHandler input;
        public Vector2 Direction { get; private set; }
        public Vector2 Location { get; private set; }

        public PlayerController(Game game) : base(game)
        {
            input = (InputHandler)game.Services.GetService(typeof(IInputHandler));
            if (input == null)
            {
                input = new InputHandler(game);
                this.Game.Components.Add(input);
            }

            this.Direction = Vector2.Zero;
        }
        public void HandleInput(GameTime gameTime)
        {
            MovementInput(gameTime);
        }
        private void MovementInput(GameTime gametime)
        {
            this.Direction = Vector2.Zero;
            if (input.KeyboardState.IsKeyDown(Keys.Up) || input.KeyboardState.IsKeyDown(Keys.W))
            {
                this.Direction = new Vector2(0, -1);
            }
            if (input.KeyboardState.IsKeyDown(Keys.Right) || input.KeyboardState.IsKeyDown(Keys.D))
            {
                this.Direction = new Vector2(1, 0);
            }
            if (input.KeyboardState.IsKeyDown(Keys.Down) || input.KeyboardState.IsKeyDown(Keys.S))
            {
                this.Direction = new Vector2(0, 1);
            }
            if (input.KeyboardState.IsKeyDown(Keys.Left) || input.KeyboardState.IsKeyDown(Keys.A))
            {
                this.Direction = new Vector2(-1, 0);
            }
        }
    }
}
