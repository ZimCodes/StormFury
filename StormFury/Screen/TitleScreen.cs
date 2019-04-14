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
    class TitleScreen : GameScreen
    {
        SwitchScreenManager switchScreen;
        public TitleScreen(Game game) : base(game)
        {
            this.State = GameScene.TitleScreen;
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
            this.spriteTexture = this.Game.Content.Load<Texture2D>("intro");
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            if (switchScreen.LimitScreenNext >= 2)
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
            ScreenTextManager.TitleColor = Color.DodgerBlue;
            ScreenTextManager.TitleShadow = Color.MonoGameOrange;
            ScreenTextManager.Title = "StormFury";
            ScreenTextManager.DescriptionColor = Color.YellowGreen;
            ScreenTextManager.Description = "Press LeftShift to Start!";
            ScreenTextManager.Message = "";
            ScreenTextManager.Credit = "Created by Lavance Strickland";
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
