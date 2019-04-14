using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Sprite;
using MonoGameLibrary.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class Heart : DrawableSprite
    {
        Timer timer;
        Hurricane hurricane;
        private int count = 0;
        public Heart(Game game, Hurricane h) : base(game)
        {
            timer = (Timer)this.Game.Services.GetService(typeof(ITimer));
            if (timer == null)
            {
                timer = new Timer(game);
                this.Game.Components.Add(timer);
            }
            this.hurricane = h;
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("heart");
            StartingStats();
            base.LoadContent();
        }
        private void StartingStats()
        {
            this.Location = new Vector2(this.Game.GraphicsDevice.Viewport.Width - 100, this.Game.GraphicsDevice.Viewport.Height / 2);
            this.Direction = new Vector2(getRandom(), getRandom());
            this.Speed = (int)RandomManager.getRandom(75,200);
        }
        public override void Update(GameTime gameTime)
        {
            if (StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated())
            {
                StartingStats();
            }
            this.Speed = (int)RandomManager.getRandom(75, 200);
            this.Location = this.Location + this.Direction * ((lastUpdateTime / 1000) * this.Speed);
            Boundary(gameTime);
            
            base.Update(gameTime);
        }

        private void Boundary(GameTime gameTime)
        {
            double zim = RandomManager.getRandomDelay(0, 100, 5000, gameTime, timer);
            if (this.Location.X > this.Game.GraphicsDevice.Viewport.Width - this.spriteTexture.Width)
            {
                this.Direction.X *= -1;
            }
            if (this.Location.X < hurricane.Location.X)
            {
                this.Direction.X *= -1;
                this.Location.X += 2;
            }
            if (this.Location.X > hurricane.Location.X + hurricane.spriteTexture.Width - 50)
            {
                this.Direction.X *= -1;
                this.Location.X -= 2;
            }
            if (this.Location.Y > this.Game.GraphicsDevice.Viewport.Height - this.spriteTexture.Height)
            {
                this.Direction.Y *= -1;
            }
            if (this.Location.Y < zim)
            {
                this.Direction.Y *= -1;
                count++;
                if (count > 1)
                {
                    this.Location.Y = (float)zim + 1;
                    count = 0;
                }
                timer.PlayTimerContinuous(1000, gameTime);
                if (timer.TimerIsZero)
                {
                    count = 0;

                }
            }
        }
        private int getRandom()
        {
            switch ((int)RandomManager.getRandom(0,1))
            {
                case 0:
                    return -1;
                case 1:
                    return 1;
            }
            return 0;
        }
    }
}
