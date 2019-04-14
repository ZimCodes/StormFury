using Microsoft.Xna.Framework;
using MonoGameLibrary.Sprite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    public enum GameScene { TitleScreen, StoryScreen, TutorialScreen, PlayScreen,EndScreen}
    public class GameScreen : DrawableSprite
    {
        public GameScene State;
        public GameScreen(Game game) : base(game)
        {

        }
        public override void Initialize()
        {
            base.Initialize();
        }
        protected override void LoadContent()
        {
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
    }
}
