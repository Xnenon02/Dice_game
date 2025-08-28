namespace Dice_game
{
    internal class Program
    {
        static void Main(string[] args) {
            int playerRandomenumber; 
                Random random = new Random();

            { for(int i = 0; i < 10; i++) // code runs 10 times before stopping due to i = 10 and i++ increasing i by 1 each time
                { 
                Console.WriteLine("Press any key to play");
                Console.ReadKey();
                playerRandomenumber = new Random() .Next(1, 7);
                    Console.WriteLine("You rolled a " + playerRandomenumber);

                } Console.ReadKey();
   
    }
}
}
        }
    

 
