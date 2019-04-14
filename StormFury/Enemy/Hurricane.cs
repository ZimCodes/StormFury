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
    class Hurricane : DrawableSprite
    {
        public Hurricane(Game game) : base(game)
        {
            
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("hurricane");
            StartingStats();
            base.LoadContent();
        }
        private void StartingStats()
        {
            this.Location = new Vector2(this.Game.GraphicsDevice.Viewport.Width - this.spriteTexture.Width, 0);
            this.Direction = new Vector2(-1, 0);
            this.Speed = 10;
        }
        public override void Update(GameTime gameTime)
        {
            if (StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated())
            {
                StartingStats();
            }
            this.Location = this.Location + this.Direction * ((lastUpdateTime / 1000) * this.Speed);
            MovementBoundary();

            base.Update(gameTime);
        }

        private void MovementBoundary()
        {

            if (this.Location.X > this.Game.GraphicsDevice.Viewport.Width - this.spriteTexture.Width)
            {
                this.Direction = new Vector2(-1, 0);
            }
            else if (this.Location.X < this.Game.GraphicsDevice.Viewport.Width / 2)
            {
                this.Direction = new Vector2(1, 0);
            }
        }
    }
}
