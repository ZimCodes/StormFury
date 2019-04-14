using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StormFury
{
    public interface IScreenSwitch
    {
        void NextScreen();
        void PreviousScreen();
        void Push(DrawableGameComponent screen);
    }
    //Need To Create a ScreenManager
    public class SwitchScreenManager:GameComponent, IScreenSwitch
    {
        public List<DrawableGameComponent> Screens = new List<DrawableGameComponent>();
        private List<DrawableGameComponent> ResetOrder = new List<DrawableGameComponent>();
        //Counter to amount of times you can next screen(use Count variant method)
        public int LimitScreenNext = 1;
        //Max times you can go to next Screen(use Count variants method)
        public int LimitScreenMax = 3;
        //True if number of Nexts has been reached
        public bool LimitEnded = false;
        public SwitchScreenManager(Game game) : base(game)
        {
            game.Services.AddService(typeof(IScreenSwitch), this);
        }
        /// <summary>
        /// Go To Previous Screen in the List
        /// </summary>
        public void PreviousScreen()
        {
            //1234
            //234 1
            //2341
            DrawableGameComponent temp;
            temp = Screens[0];
            Screens.Remove(Screens[0]);
            Screens.Add(temp);
        }
        /// <summary>
        /// PreviousScreen() variant; Subtracts Next limit counter 
        /// </summary>
        public void PreviousScreenCount()
        {
            //1234
            //234 1
            //2341
            LimitScreenNext--;
            DrawableGameComponent temp;
            temp = Screens[0];
            Screens.Remove(Screens[0]);
            Screens.Add(temp);
            if (LimitScreenNext <= 1)
            {
                LimitScreenNext = 1;
            }

        }
        /// <summary>
        /// Go to next Screen in the List
        /// </summary>
        public void NextScreen()
        {
            //1234
            //123 4
            //4123
            DrawableGameComponent temp;
            temp = Screens[Screens.Count - 1];
            Screens.Remove(Screens[Screens.Count - 1]);
            Screens.Insert(0, temp);
        }
        /// <summary>
        ///NextScreen() Variant: adds to the Next limit Counter   
        /// </summary>
        public void NextScreenCount()
        {
            //1234
            //123 4
            //4123
            if (LimitScreenNext < LimitScreenMax)
            {
                LimitScreenNext++;
                DrawableGameComponent temp;
                temp = Screens[Screens.Count - 1];
                Screens.Remove(Screens[Screens.Count - 1]);
                Screens.Insert(0, temp);
            }
            else
            {
                //Do Nothing
            }
            
        }
        /// <summary>
        /// Adds Screens to List
        /// </summary>
        /// <param name="screen"></param>
        public void Push(DrawableGameComponent screen)
        {
            Screens.Add(screen);
            ResetOrder.Add(screen);
        }
        /// <summary>
        /// Relocates a screen in the list
        /// </summary>
        /// <param name="loc">Location in List</param>
        /// <param name="screen">The Screen You want inserted</param>
        public void ScreenPlace(int loc, int screen)
        {
            DrawableGameComponent temp = Screens[screen];
            Screens.Remove(temp);
            Screens.Insert(loc, temp);
        }
        /// <summary>
        /// Resets the position of the screens based on the order they were pushed
        /// </summary>
        public void ResetPosition()
        {
            Screens.Clear();
            foreach (DrawableGameComponent gc in ResetOrder)
            {
                Screens.Add(gc);
            }
        }
        /// <summary>
        /// Resets the position of the screens based on the order they were pushed;Resets the Next Counter 
        /// </summary>
        public void ResetPositionCount()
        {
            LimitScreenNext = 1;
            Screens.Clear();
            foreach (DrawableGameComponent gc in ResetOrder)
            {
                Screens.Add(gc);
            }
        }
        /// <summary>
        /// resets the counter for limiting the number of times to click the next screen 
        /// </summary>
        /// <param name="reset">Want to Reset Next Counter?</param>
        public void WantToResetScreenLimitCounter(bool reset)
        {
            bool Reset = reset;
            if (Reset)
            {
                LimitScreenNext = 1;
                Reset = false;
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (LimitScreenNext >= LimitScreenMax)
            {
                LimitEnded = true;
            }
            else
            {
                LimitEnded = false;
            }
            base.Update(gameTime);
        }
        

    }
}
