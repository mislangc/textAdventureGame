using System;

namespace TextAdventureGame
{
    class Start
    {
        //Method that starts the game and making a character by providing a name from Console.ReadLine() that follows certain rules and returns that name.
        public static string CreatePlayer()
        {
            while (true)
            {
                Console.Write("Type your player name: ");
                string? playerName = Console.ReadLine();

                if (playerName == "")
                {
                    NoInput.ShowRandomMessage();
                }
                else if (playerName.Length < 3)
                {
                    Console.WriteLine("At least 3 characters");
                }
                else
                {
                    Console.Clear();
                    return playerName;
                }
            }
        }
    }
}