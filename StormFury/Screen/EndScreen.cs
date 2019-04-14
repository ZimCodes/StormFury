using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class EndScreen: GameScreen
    {
        public EndScreen(Game game) : base(game)
        {
            this.State = GameScene.EndScreen;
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

            DisplayStats();
            OnScreenText();
            SetHiscore();
            base.Update(gameTime);
        }
        public override void Draw(GameTime gametime)
        {
            base.Draw(gametime);
        }
        private void SetHiscore()
        {
            if(StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated())
            {
                if (ScoreManager.Score > ScoreManager.HighScore)
                {
                    ScoreManager.HighScore = ScoreManager.Score;
                    ScoreManager.Score = 0;
                }
            }
            

        }
        private void OnScreenText()
        {
            if (StatsManager.IsPlayerDefeated())
            {
                ScreenTextManager.TitleColor = Color.Black;
                ScreenTextManager.TitleShadow = Color.Gray;
                ScreenTextManager.Title = "You Lose!";
                ScreenTextManager.MSGColor = Color.Green;
                ScreenTextManager.DescriptionColor = Color.YellowGreen;
                ScreenTextManager.Description = "Press LeftShift to Try Again!";
                ScreenTextManager.Message = "";
            }
            else if (StatsManager.IsEnemyDefeated())
            {
                ScreenTextManager.TitleColor = Color.Black;
                ScreenTextManager.TitleShadow = Color.Gray;
                ScreenTextManager.Title = "You Win!";
                ScreenTextManager.MSGColor = Color.Green;
                ScreenTextManager.DescriptionColor = Color.YellowGreen;
                ScreenTextManager.Description = "Press LeftShift to Play Again!";
                ScreenTextManager.Message = "";
                ScreenTextManager.Credit = "";
            }
            
        }
        private void DisplayStats()
        {
            StatsManager.Playerhptext = "";
            StatsManager.Enemyhptext = "";
            StatsManager.Hiscoretext = "HI-Score: "+ScoreManager.HighScore;
            StatsManager.Scoretext = "Score: "+ ScoreManager.Score;
        }
    }
}
