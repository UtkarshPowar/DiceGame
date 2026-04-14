namespace DiceGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Dice Game!");
            int PlayerNumber = 0;
            int EnemyNumber = 0;
            int PlayerScore = 0;
            int EnemyScore = 0;
            Random random = new Random();
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine("Press any key to roll the dice...");
                Console.ReadKey();

                PlayerNumber = random.Next(1, 7);
                EnemyNumber = random.Next(1, 7);
                Console.WriteLine($"You rolled a {PlayerNumber}!");
                Console.WriteLine($"The enemy rolled a {EnemyNumber}!");

                if (PlayerNumber > EnemyNumber)
                {
                    Console.WriteLine("You win this round!");
                    PlayerScore++;
                }
                else if (PlayerNumber < EnemyNumber)
                {
                    Console.WriteLine("The enemy wins this round!");
                    EnemyScore++;
                }
                else
                {
                    Console.WriteLine("It's a tie!");
                }
                Console.WriteLine("");
            }
            if(PlayerScore > EnemyScore)
            {
                Console.WriteLine("Congratulations! You win the game!");
            }
            else if (PlayerScore < EnemyScore)
            {
                Console.WriteLine("Sorry! The enemy wins the game!");
            }
            else
            {
                Console.WriteLine("It's a tie game!");
            }
        }
    }
}