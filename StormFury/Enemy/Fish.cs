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
    class Fish : DrawableSprite
    {
        bool hit = false;
        Timer timer;
        AirplaneShoot airplane;
        Hurricane hurricane;
        public Fish(Game game, Hurricane h, AirplaneShoot a) : base(game)
        {
            timer = (Timer)this.Game.Services.GetService(typeof(ITimer));
            if (timer == null)
            {
                timer = new Timer(this.Game);
                this.Game.Components.Add(timer);
            }
            this.hurricane = h;
            this.airplane = a;
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("Fish");
            this.Location = getLocation();
            this.Direction = new Vector2(-1, 0);
            this.Speed = (float)RandomManager.getRandom(40, 110);
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            
            OutOfBounds();
            CollideWithFish(gameTime);
            EndGameDespawn();
            RandomManager.getRandomDelay(0, 1, RandomManager.getRandomint(2000,6000), gameTime, timer);
            if (timer.TimerIsZero)
            {
                this.Direction += new Vector2((float)RandomManager.getRandom(0, -1), (float)RandomManager.getRandom(-1, 1));
            }
            this.Location = this.Location + this.Direction * ((lastUpdateTime / 1000) * this.Speed);
            float RotationAngleKey = (float)Math.Atan2(
                        this.Direction.X,
                        this.Direction.Y * -1);

            Rotate = (float)MathHelper.ToDegrees(
                RotationAngleKey - (float)(3 * (Math.PI / 4)));
            base.Update(gameTime);

        }
        private void OutOfBounds()
        {
            if (this.Location.X > this.Game.GraphicsDevice.Viewport.Width)
            {
                this.Enabled = false;
                this.Visible = false;
            }
            if (this.Location.X < 0)
            {
                this.Enabled = false;
                this.Visible = false;
            }
            if (this.Location.Y > this.Game.GraphicsDevice.Viewport.Height)
            {
                this.Enabled = false;
                this.Visible = false;
            }
            if (this.Location.Y < 0)
            {
                this.Enabled = false;
                this.Visible = false;
            }
        }

        private Vector2 getLocation()
        {
            Vector2 loc;
            this.Location.X = hurricane.Location.X + this.SpriteTexture.Width-20;
            this.Location.Y = (float)RandomManager.getRandom(this.spriteTexture.Height, this.GraphicsDevice.Viewport.Height - this.spriteTexture.Height);
            loc = new Vector2(this.Location.X, this.Location.Y);
            return loc;
        }
        private void CollideWithFish(GameTime gameTime)
        {
            if (this.Intersects(airplane))
            {

                if (this.Enabled == true)
                {
                    ScoreManager.Score -= RandomManager.getRandomint(1, 6);
                    StatsManager.Playerhp--;
                    this.Enabled = false;
                    this.Visible = false;
                }
            }
        }
        private void EndGameDespawn()
        {
            if (StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated())
            {
                this.Enabled = false;
                this.Visible = false;
            }
        }
    }
}
