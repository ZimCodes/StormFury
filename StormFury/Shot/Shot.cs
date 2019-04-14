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
    class Shot:Sprite
    {
        bool hit = false;
        Heart heart;
        Timer timer;
        float elapsedtime;
        public Vector2 StartLocation { get; set; }
        private string shotTexture;
        public string ShotTexture
        {
            get { return this.shotTexture; }
            set
            {
                this.shotTexture = value;
                this.LoadContent();
            }
        }
        public Shot(Game game,Heart heart) : base(game)
        {
            this.heart = heart;
            timer = (Timer)game.Services.GetService(typeof(ITimer));
            if (timer == null)
            {
                timer = new Timer(Game);
                this.Game.Components.Add(timer);
            }
            if (String.IsNullOrEmpty(ShotTexture))
            {
                this.ShotTexture = "missile";
            }
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>(ShotTexture);
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            CollideWithHeart(gameTime);
            this.elapsedtime = gameTime.ElapsedGameTime.Milliseconds;
            if (this.Location == null) this.Location = StartLocation;
            this.Location += (this.Direction * this.Speed * (elapsedtime / 1000));
            if (this.IsOffScreen())
            {
                this.Enabled = false;
            }
            base.Update(gameTime);
        }
        private void CollideWithHeart(GameTime gameTime)
        {
            if (this.Intersects(heart))
            {
                if (!hit)
                {
                    ScoreManager.Score += (int)RandomManager.getRandom(3, 10);
                    StatsManager.Enemyhp -= (int)RandomManager.getRandom(2, 4);
                    this.Enabled = false;
                    this.Visible = false;

                    hit = true;
                    if (hit)
                    {
                        timer.ActivateTimer(true, gameTime);
                        timer.PlayTimerOnce(3000, gameTime);
                        if (timer.TimerIsZero)
                        {
                            hit = false;
                        }
                    }
                }

            }
        }
    }
}
