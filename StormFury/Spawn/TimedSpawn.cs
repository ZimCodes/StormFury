using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class TimedSpawn : Spawner
    {
        protected float spawnTimerInMilliseconds, lastSpawnTime;

        public float SpawnTime
        {
            get { return spawnTimerInMilliseconds; }
            set { this.spawnTimerInMilliseconds = value; }
        }
        public TimedSpawn(Game game) : base(game)
        {
            spawnTimerInMilliseconds = 0;
            lastSpawnTime = 0;
        }
        public override void Update(GameTime gameTime)
        {
            if (lastSpawnTime > spawnTimerInMilliseconds)
            {
                this.Spawn();
                lastSpawnTime = 0;
            }
            lastSpawnTime += gameTime.ElapsedGameTime.Milliseconds;
            base.Update(gameTime);
        }
    }
}
