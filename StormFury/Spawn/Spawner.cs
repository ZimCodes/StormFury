using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    public class Spawner : GameComponent
    {
        protected List<GameComponent> components = new List<GameComponent>();
        protected List<GameComponent> componentsToRemove = new List<GameComponent>();
        protected GameComponent instance;

        public GameComponent Instance
        {
            get
            {
                if (this.instance == null)
                {
                    this.instance = new GameComponent(this.Game);
                    instance.Initialize();
                }
                return this.instance;
            }
            set
            {
                this.instance = value;
            }
        }
        public Spawner(Game game) : base(game)
        {

        }
        public virtual GameComponent Spawn()
        {
            if (this.instance != null)
            {
                this.Game.Components.Add(instance);
            }
            return this.instance;
        }
        public override void Update(GameTime gameTime)
        {
            componentsToRemove.Clear();
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Enabled)
                {
                    components[i].Update(gameTime);
                }
                else
                {

                    componentsToRemove.Add(components[i]);
                }
            }
            base.Update(gameTime);
        }
    }
}
