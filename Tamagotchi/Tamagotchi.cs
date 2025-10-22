using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tamagotchi
{
    public class Tamagotchi
    {
        public delegate void DeadHandler();

        public event DeadHandler HandleDeath;

        public delegate void HungryHandler(int hunger);

        public event HungryHandler HandleHungry;



        public string Name { set; get; }
        /// <summary>
        /// <param name="Energy">Energy 100 = max Ebergy</param>
        /// </summary>
        public int Energy { set; get; }
        /// <summary>
        /// <param name="Hunger">Hunger 100 = </param>
        /// </summary>
        public int Hunger { set; get; }
        /// <summary>
        /// <param name="Happiness"></param>
        /// </summary>
        public int Happiness { set; get; }
        /// <summary>
        /// <param name="IsAlive"></param>
        /// </summary>
        public bool IsAlive { set; get; }

        
        /// <summary>
        /// this is the construtor for the Tamagotchi we have chosen to go with a aproch for starting form 100
        /// going to 0
        /// 
        /// </summary>
        /// <param name="name">name of the Tamagotchi</param>

        public Tamagotchi(string name)
        {
            Name = name;
            Energy = 100;
            Hunger = 100;
            Happiness = 100;
            IsAlive = true;

        }
        public void Feed()
        {
            if (IsAlive)
            {
                if(Hunger <= 90)
                {
                    Hunger += 10;
                    Energy -= 5;
                    Happiness += 3;
                    if (Hunger <= 0)
                    {
                        IsAlive = false;
                    }
                }
            }
        }
        public void Play()
        {
            if (IsAlive)
            {
                if (Hunger <=0)
                {
                    OnDeath();
                }
                

                    Energy -= 10;
                    Happiness += 3;
                    Hunger -= 10;
                if (Hunger <= 50)
                {
                    OnHungry();
                }

            }
        }
        public void OnDeath()
        {
            if (HandleDeath != null)
            {
                IsAlive = false;
                HandleDeath();
            }
        }
        public void OnHungry()
        {
            if (HandleHungry != null)
            {
                HandleHungry(Hunger);
            }
        }
        public override string ToString()
        {
            return $"{Name}'s Happiness is {Happiness}% and Hunger is {Hunger}% it's current Energy level is {Energy}% {IsAlive}";
        }
    }
}
