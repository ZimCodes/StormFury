using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    public interface ITimer
    {
        void ActivateTimer(bool stop, GameTime gameTime);
        void PlayTimerContinuous(int timerinmlliseconds, GameTime gameTime);
        void PlayTimerOnce(int timerinmilliseconds, GameTime gameTime);
    }
    public class Timer : GameComponent, ITimer
    {
        private int CurrentTime;
        private int MillisecondsTimer;

        //Tells When the timer resets
        public bool TimerIsZero;
        public Timer(Game game) : base(game)
        {
            CurrentTime = 0;
            MillisecondsTimer = 0;
            game.Services.AddService(typeof(ITimer), this);
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        }
        /// <summary>
        /// Resets current time to zero if more than the Timer Set 
        /// </summary>
        private void ResetTimer()
        {
            if (CurrentTime > MillisecondsTimer)
            {
                CurrentTime = 0;
                TimerIsZero = true;

            }
            else
            {
                TimerIsZero = false;
            }
        }
        /// <summary>
        /// Activates the Countdown of the timer
        /// </summary>
        /// <param name="activate">Activates timer</param>
        /// <param name="gameTime">Needs GameTime</param>
        public void ActivateTimer(bool activate, GameTime gameTime)
        {
            if (activate)
            {
                CurrentTime += gameTime.ElapsedGameTime.Milliseconds;
                ResetTimer();
            }
            else
            {
                //Do Something here if timer is stopped 
            }
        }

        /// <summary>
        /// Plays the Timer Once
        /// </summary>
        /// <param name="timerinmilliseconds">Sets the timer in Milliseconds</param>
        /// <param name="gameTime">Needs GameTime</param>
        public void PlayTimerOnce(int timerinmilliseconds, GameTime gameTime)
        {

            MillisecondsTimer = timerinmilliseconds;
            if (TimerIsZero)
            {
                ActivateTimer(false, gameTime);
            }
            else
            {
                ActivateTimer(true, gameTime);
            }
        }
        /// <summary>
        /// Plays the Timer Continously
        /// </summary>
        /// <param name="timerinmlliseconds">Sets the timer in Milliseconds</param>
        /// <param name="gameTime">Needs GameTime</param>
        public void PlayTimerContinuous(int timerinmlliseconds, GameTime gameTime)
        {
            MillisecondsTimer = timerinmlliseconds;
            ActivateTimer(true, gameTime);
        }
    }
}
