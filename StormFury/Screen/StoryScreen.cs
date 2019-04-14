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
    class StoryScreen:GameScreen
    {
        SwitchScreenManager switchScreen;
        public StoryScreen(Game game):base(game)
        {
            this.State = GameScene.StoryScreen;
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
            if (switchScreen.LimitScreenNext >= 3)
            {

                this.Enabled = false;
            }
            else
            {
                OnScreenText();
                DisplayStats();
            }
            base.Update(gameTime);
        }
        public override void Draw(GameTime gametime)
        {
            base.Draw(gametime);
        }
        private void OnScreenText()
        {
            ScreenTextManager.TitleColor = Color.Black;
            ScreenTextManager.TitleShadow = Color.DarkGray;
            ScreenTextManager.Title = "Story";
            ScreenTextManager.MSGColor = Color.CadetBlue;
            ScreenTextManager.DescriptionColor = Color.YellowGreen;
            ScreenTextManager.Description = "Press LeftShift to continue!";
            ScreenTextManager.Message = "Welcome to StormFury cadet! You have been assigned to project StormFury. Congratulations! \n\n The main goal of Project StormFury is to seed tropical cyclones with chemical compound to promote\n\n the formation of a new eyewall. In theory, this new larger eyewall will reduce the wind speeds of the\n\n hurricane causing a large reduction in its destructive nature. With the placement of a new director, \n\n we have updated our primitive methods of hand-dumping dry ice with rocket canisters filled with silver\n\n iodide. Every airplane has its own gun mounted on its wings to fire the silver iodide into the clouds.\n\n Hurricane Debbie is the best chance we have to insure victory on project StormFury. So, \n\n what are you waiting for cadet! Get Moving!";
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
