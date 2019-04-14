using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class AirplaneShoot : Airplane
    {
        public RateLimitedShotManager SM;
        InputHandler input;
        Hurricane hurricane;
        Heart heart;
        public AirplaneShoot(Game game,Hurricane h, Heart hr) : base(game)
        {
            this.heart = hr;
            this.hurricane = h;
            SM = new RateLimitedShotManager(this.Game,heart);
            SM.LimitShotRate = 0.8f;
            SM.MaxShots = 3;
            this.Game.Components.Add(SM);
            input = (InputHandler)game.Services.GetService(typeof(IInputHandler));
            if (input == null)
            {
                input = new InputHandler(game);
                this.Game.Components.Add(input);
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (input.KeyboardState.IsKeyDown(Keys.Space))
            {
                Shot s = new Shot(this.Game,heart);
                s.Location = this.Location;
                s.Direction = new Vector2(1, 0);
                s.Speed = 600;
                SM.ShootInitialize(s);
            }
            CollideWithHurricane();
            base.Update(gameTime);
        }
        public override void Draw(SpriteBatch sb)
        {
            SM.Draw(sb);
            base.Draw(sb);
        }
        private void CollideWithHurricane()
        {
            if (this.Intersects(hurricane))
            {
                if (this.PerPixelCollision(hurricane))
                {
                    ScoreManager.Score -= 20;
                    StatsManager.Playerhp = 0;
                }
            }
        }
    }
}
