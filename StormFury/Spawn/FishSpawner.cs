using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class FishSpawner : TimedSpawn
    {
        AirplaneShoot airplane;
        Hurricane hurricane;
        Fish fish;
        public FishSpawner(Game game, Hurricane h,AirplaneShoot a) : base(game)
        {
            this.hurricane = h;
            this.airplane = a;
            this.fish = new Fish(game, h,a);
            //All Fish will spawn at the same interval(TODO: Put in update with a timer)
            spawnTimerInMilliseconds = (float)RandomManager.getRandom(800, 2000);
        }

        public override GameComponent Spawn()
        {
            fish = new Fish(this.Game, hurricane,airplane);
            fish.Initialize();
            this.instance = fish;
            this.components.Add(this.instance);
            return base.Spawn();
        }
    }
}
