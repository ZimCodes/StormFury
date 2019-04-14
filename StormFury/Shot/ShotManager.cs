using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    interface IShotManager
    {
        List<Shot> Shots { get; set; }
        Shot Shoot(Heart heart);
        Shot ShootInitialize(Shot s);
        string ShotTexture { get; set; }
    }
    class ShotManager: GameComponent, IShotManager
    {
        List<Shot> shots;
        public List<Shot> Shots
        {
            get
            {
                return this.shots;
            }
            set
            {
                shots = value;
            }
        }
        List<Shot> shotsToRemove { get; set; }
        public string ShotTexture { get; set; }

        protected Shot s = null;

        public ShotManager(Game game) : base(game)
        {
            this.shots = new List<Shot>();
            this.shotsToRemove = new List<Shot>();
        }
        public virtual Shot Shoot(Heart heart)
        {
            return ShootInitialize(new Shot(this.Game,heart));
        }
        public virtual Shot Shoot(Vector2 direction, float speed)
        {
            s.Direction = direction;
            s.Speed = speed;
            return this.ShootInitialize(s);
        }
        public virtual Shot ShootInitialize(Shot shot)
        {
            s = shot;
            if (!String.IsNullOrEmpty(this.ShotTexture))
            {
                s.ShotTexture = this.ShotTexture;
            }
            s.Initialize();
            this.addShot(s);
            return s;
        }
        protected virtual void addShot(Shot s)
        {
            this.shots.Add(s);
        }

        protected virtual void removeShot(Shot s)
        {
            this.shots.Remove(s);
        }

        public override void Update(GameTime gameTime)
        {
            shotsToRemove.Clear();


            foreach (var s in Shots)
            {
                if (s.Enabled)
                {
                    s.Update(gameTime);
                }
                else
                {
                    shotsToRemove.Add(s);
                }
            }


            foreach (Shot s in shotsToRemove)
            {
                this.removeShot(s);
            }
            base.Update(gameTime);
        }
        public void Draw(SpriteBatch sb)
        {

            foreach (var s in Shots)
            {
                s.Draw(sb);
            }
        }
    }

    
}
