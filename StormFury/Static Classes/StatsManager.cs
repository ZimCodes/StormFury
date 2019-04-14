using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class StatsManager: DrawableGameComponent
    {
        SpriteBatch sb;
        SpriteFont font;

        public static bool activateplay = false;
        public static bool enable = true;
        public static int Playerhp, Playerdmg, Enemyhp = 0;
        public static string Playerhptext, Enemyhptext,Hiscoretext,Scoretext= "";
        public StatsManager(Game game) : base(game)
        {
            ResetStats();
        }
        public static void ResetStats()
        {
            Playerhp = 3;
            Playerdmg = (int)RandomManager.getRandom(1, 4);
            Enemyhp = 40;
        }
        protected override void LoadContent()
        {
            sb = new SpriteBatch(this.Game.GraphicsDevice);
            font = this.Game.Content.Load<SpriteFont>("font");
            this.DrawOrder = 999;
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        public override void Draw(GameTime gameTime)
        {
            sb.Begin();
            sb.DrawString(font,Playerhptext,new Vector2(10,10),Color.White);
            sb.DrawString(font, Enemyhptext, new Vector2(10, 35), Color.White);
            sb.DrawString(font, Hiscoretext, new Vector2(690, 10), Color.White);
            sb.DrawString(font, Scoretext, new Vector2(690, 35), Color.White);
            sb.End();
            base.Draw(gameTime);
        }
        public static bool IsPlayerDefeated()
        {
            if (StatsManager.Playerhp <= 0)
            {
                return true;
            }
            return false;
        }
        public static bool IsEnemyDefeated()
        {
            if (StatsManager.Enemyhp <= 0)
            {
                return true;
            }
            return false;
        }
        public static void setEnabled(bool enable)
        {
            StatsManager.enable = enable;
        }
        public static void setEnabledtoVariable(bool enable)
        {
            enable = StatsManager.enable;
        }
    }
}
