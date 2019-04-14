using Microsoft.Xna.Framework;
using MonoGameLibrary.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    //DEPENDS on SwitchScreenManager
    public class ScreenManager:DrawableGameComponent
    {
        InputHandler input;
        GameScreen s;
        SwitchScreenManager switchScreen;

        public ScreenManager(Game game) : base(game)
        {
            input = (InputHandler)game.Services.GetService(typeof(IInputHandler));
            if (input == null)
            {
                input = new InputHandler(game);
                this.Game.Components.Add(input);
            }
            switchScreen = (SwitchScreenManager)game.Services.GetService(typeof(IScreenSwitch));
            if (switchScreen == null)
            {
                switchScreen = new SwitchScreenManager(game);
                this.Game.Components.Add(switchScreen);
            }
            switchScreen.LimitScreenMax = 4; 
        }
        public override void Initialize()
        {
            //Last Scene loaded is the first
            
            LoadScreens(GameScene.EndScreen);
            LoadScreens(GameScene.PlayScreen);
            LoadScreens(GameScene.TutorialScreen);
            LoadScreens(GameScene.StoryScreen);
            LoadScreens(GameScene.TitleScreen);
            base.Initialize();
        }
        public override void Update(GameTime gameTime)
        {
            HandleInput(gameTime);
            for (int i = 0; i < switchScreen.Screens.Count; i++)
            {
                switchScreen.Screens[i].Update(gameTime);
            }
        }
        public override void Draw(GameTime gameTime)
        {
            for (int i = 0; i < switchScreen.Screens.Count; i++)
            {
                switchScreen.Screens[i].Draw(gameTime);
            }
            //screens[0].Draw(gameTime);

        }
        public void HandleInput(GameTime gameTime)
        {
            
            if (input.KeyboardState.WasKeyPressed(Microsoft.Xna.Framework.Input.Keys.LeftShift) && !switchScreen.LimitEnded)
            {
                switchScreen.NextScreenCount();

            }
            if (input.KeyboardState.WasKeyPressed(Microsoft.Xna.Framework.Input.Keys.LeftShift) && (StatsManager.IsPlayerDefeated() || StatsManager.IsEnemyDefeated()))
            {
                switchScreen.PreviousScreen();
                ScoreManager.ResetScore();
                StatsManager.ResetStats();
                StatsManager.enable = true;
                StatsManager.activateplay = false;
            }
            //if (input.KeyboardState.WasKeyPressed(Microsoft.Xna.Framework.Input.Keys.A))
            //{
            //    switchScreen.PreviousScreen();
            //}
            //if (input.KeyboardState.WasKeyPressed(Microsoft.Xna.Framework.Input.Keys.R))
            //{
            //    switchScreen.ResetPosition();
            //}
            //if (input.KeyboardState.WasKeyPressed(Microsoft.Xna.Framework.Input.Keys.P))
            //{
            //    switchScreen.ScreenPlace(0, 2);
            //}
        }
        private void LoadScreens(GameScene screen)
        {

            switch (screen)
            {
                case GameScene.PlayScreen:
                    s = new PlayScreen(this.Game);
                    s.Initialize();
                    switchScreen.Push(s);
                    break;
                case GameScene.TitleScreen:
                    s = new TitleScreen(this.Game);
                    s.Initialize();
                    switchScreen.Push(s);
                    break;
                case GameScene.StoryScreen:
                    s = new StoryScreen(this.Game);
                    s.Initialize();
                    switchScreen.Push(s);
                    break;
                case GameScene.TutorialScreen:
                    s = new TutorialScreen(this.Game);
                    s.Initialize();
                    switchScreen.Push(s);
                    break;
                case GameScene.EndScreen:
                    s = new EndScreen(this.Game);
                    s.Initialize();
                    switchScreen.Push(s);
                    break;
            }
        }
    }
}
