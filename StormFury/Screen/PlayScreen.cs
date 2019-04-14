using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    class PlayScreen:GameScreen
    {
        AirplaneShoot airplaneShoot;
        Hurricane hurricane;
        FishSpawner fish;
        Heart heart;
        SwitchScreenManager switchScreen;
        public PlayScreen(Game game) : base(game)
        {
            this.State = GameScene.PlayScreen;
            switchScreen = (SwitchScreenManager)game.Services.GetService(typeof(IScreenSwitch));
            if (switchScreen == null)
            {
                switchScreen = new SwitchScreenManager(this.Game);
                this.Game.Components.Add(switchScreen);
            }

            hurricane = new Hurricane(this.Game);
            this.Game.Components.Add(hurricane);

            heart = new Heart(this.Game, hurricane);
            this.Game.Components.Add(heart);

            airplaneShoot = new AirplaneShoot(game, hurricane, heart);
            this.Game.Components.Add(airplaneShoot);
            
            fish = new FishSpawner(this.Game, hurricane, airplaneShoot);
            this.Game.Components.Add(fish);

            //Start the with Update and Draw offline
            airplaneShoot.Enabled = false;
            airplaneShoot.Visible = false;

            hurricane.Enabled = false;
            hurricane.Visible = false;

            fish.Enabled = false;

            heart.Enabled = false;
            heart.Visible = false;

        }
        public override void Initialize()
        {
            base.Initialize();
        }
        protected override void LoadContent()
        {
            this.spriteTexture = this.Game.Content.Load<Texture2D>("game");
            base.LoadContent();
        }
        public override void Update(GameTime gameTime)
        {
            this.Enabled = StatsManager.enable;
            if (this.Enabled)
            {
                if (!StatsManager.IsPlayerDefeated() || !StatsManager.IsEnemyDefeated())
                {
                    SetScreenTextToEmpty();
                    DisplayStats();
                }
                DeactivatePlay();
                ActivatePlay();
            }
            
            
            
            base.Update(gameTime);
        }

        private void ActivatePlay()
        {
            if (switchScreen.LimitEnded && !StatsManager.activateplay)
            {
                airplaneShoot.Enabled = true;
                airplaneShoot.Visible = true;

                hurricane.Enabled = true;
                hurricane.Visible = true;

                fish.Enabled = true;

                heart.Enabled = true;
                heart.Visible = true;
                StatsManager.activateplay = true;
            }
        }
        private void DeactivatePlay()
        {
            if (StatsManager.IsEnemyDefeated() || StatsManager.IsPlayerDefeated())
            {
                airplaneShoot.Enabled = false;
                airplaneShoot.Visible = false;

                hurricane.Enabled = false;
                hurricane.Visible = false;

                fish.Enabled = false;

                heart.Enabled = false;
                heart.Visible = false;
                StatsManager.activateplay = true;
                StatsManager.enable = false;
                switchScreen.NextScreen();
            }
        }

        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);
        }
        public void SetScreenTextToEmpty()
        {
            ScreenTextManager.Description = "";
            ScreenTextManager.Message = "";
            ScreenTextManager.Title = "";
            ScreenTextManager.Credit = "";
        }
        public void DisplayStats()
        {
            StatsManager.Playerhptext = "Lives: " + StatsManager.Playerhp;
            StatsManager.Enemyhptext = "Enemy HP: " + StatsManager.Enemyhp;
            StatsManager.Hiscoretext = "HI-Score: " + ScoreManager.HighScore;
            StatsManager.Scoretext = "Score: " + ScoreManager.Score;

        }
    }
}
