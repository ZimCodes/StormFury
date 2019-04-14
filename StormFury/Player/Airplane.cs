using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class Airplane : DrawableSprite
    {
        protected PlayerController controller;

        public Airplane(Game game) : base(game)
        {
            controller = new PlayerController(game);
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("airplane");
            StartingStats();
            base.LoadContent();
        }
        public void StartingStats()
        {
            this.Speed = 200;
            this.Location = new Vector2(100, 100);
        }
        public override void Update(GameTime gameTime)
        {
            if (StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated()) {
                StartingStats();
            }
            controller.HandleInput(gameTime);
            this.Direction = controller.Direction;
            this.Location += this.Direction * (this.Speed * gameTime.ElapsedGameTime.Milliseconds / 1000);
            AirplaneBoundary();
            base.Update(gameTime);
        }
        private void AirplaneBoundary()
        {
            if (this.Location.X < 0)
            {
                this.Location.X = 0;
            }
            if (this.Location.X > this.Game.GraphicsDevice.Viewport.Width - this.spriteTexture.Width)
            {
                this.Location.X = this.GraphicsDevice.Viewport.Width - this.spriteTexture.Width;
            }
            if (this.Location.Y < 0)
            {
                this.Location.Y = 0;
            }
            if (this.Location.Y > this.GraphicsDevice.Viewport.Height - this.spriteTexture.Height)
            {
                this.Location.Y = this.GraphicsDevice.Viewport.Height - this.spriteTexture.Height;
            }
        }
    }
}
