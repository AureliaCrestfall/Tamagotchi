namespace Tamagotchi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Tamagotchi Testmachi = new Tamagotchi("test");
            Testmachi.HandleDeath += Testmachi_HandleDeath;
            Testmachi.HandleHungry += Testmachi_HandleHungry;
            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine(Testmachi.ToString());
                Testmachi.Play();
            }
            Console.WriteLine(Testmachi.ToString());

        }

        private static void Testmachi_HandleHungry(int hunger)
        {
            Console.WriteLine($"it is {hunger}% hungry");
        }

        private static void Testmachi_HandleDeath()
        {
            Console.WriteLine("is now dead");
        }
    }
}
