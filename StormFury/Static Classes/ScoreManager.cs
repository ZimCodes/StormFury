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
    class ScoreManager : GameComponent
    {
        SpriteBatch sb;
        SpriteFont font;

        public static int Score, HighScore;

        public ScoreManager(Game game)
            : base(game)
        {
            ResetScore();
        }
        public override void Initialize()
        {
            base.Initialize();
        }
        public static void ResetScore()
        {
            Score = 0;
        }

       
    }
}
