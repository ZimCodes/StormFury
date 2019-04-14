using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameLibrary.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class TutorialScreen:GameScreen
    {
        SwitchScreenManager switchScreen;
        public TutorialScreen(Game game) : base(game)
        {
            this.State = GameScene.TutorialScreen;
            switchScreen = (SwitchScreenManager)game.Services.GetService(typeof(IScreenSwitch));
            if (switchScreen == null)
            {
                switchScreen = new SwitchScreenManager(game);
                this.Game.Components.Add(switchScreen);
            }
        }
        public override void Initialize()
        {
            base.Initialize();
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("story");
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            if (switchScreen.LimitScreenNext == 4)
            {
                switchScreen.LimitEnded = true;
                this.Enabled = false;
            }
            else
            {
                DisplayStats();
                OnScreenText();

            }
            base.Update(gameTime);
        }
        public override void Draw(GameTime gametime)
        {

            base.Draw(gametime);
        }
        private void OnScreenText()
        {
            ScreenTextManager.TitleColor = Color.MonoGameOrange;
            ScreenTextManager.TitleShadow = Color.Blue;
            ScreenTextManager.Title = "Tutorial";
            ScreenTextManager.MSGColor = Color.CornflowerBlue;
            ScreenTextManager.DescriptionColor = Color.YellowGreen;
            ScreenTextManager.Description = "Press LeftShift to Play!";
            ScreenTextManager.Message = "\no Use the ARROW keys to move the airplane.\n\no Press the SPACE button to fire missiles.";
            ScreenTextManager.Credit = "";
        }
        private void DisplayStats()
        {
            StatsManager.Playerhptext = "";
            StatsManager.Enemyhptext = "";
            StatsManager.Hiscoretext = "";
            StatsManager.Scoretext = "";
        }
    }
}
