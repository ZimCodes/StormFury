using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class RateLimitedShotManager:ShotManager
    {
        Heart heart;
        protected float limitShotRateForMiliseconds, limitShotRateMilisecondsTimer, limitShotRate;
        public float LimitShotRate
        {
            get
            {
                return limitShotRate;
            }
            set
            {
                limitShotRate = value;
                limitShotRateForMiliseconds = limitShotRate * 1000;
            }
        }

        public int MaxShots { get; set; }

        public RateLimitedShotManager(Game game,Heart h) : base(game)
        {
            this.heart = h;
        }
        public override Shot ShootInitialize(Shot shot)
        {

            if (!CheckTimerToAllowShot()) return null;
            s = base.ShootInitialize(shot);
            limitShotRateMilisecondsTimer = limitShotRateForMiliseconds;
            return s;
        }
        private bool CheckTimerToAllowShot()
        {
            if (limitShotRate > 0)
            {
                if ((limitShotRateMilisecondsTimer > 0)
                    || (this.Shots.Count >= MaxShots)
                )
                {
                    return false;
                }
            }

            return true;
        }
        public override void Update(GameTime gameTime)
        {
            if (limitShotRateMilisecondsTimer > 0)
            {
                this.limitShotRateMilisecondsTimer -= gameTime.ElapsedGameTime.Milliseconds;
            }
            base.Update(gameTime);
        }
    }
}
