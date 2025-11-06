using System;
using System.Data.Common;
using System.Xml;

namespace TextAdventureGame
{
    public static class Menu
    {
        //Shows the main menu for the player to choose what he wants to do.
        public static void ShowMenu(Player player)
        {
            while (true)
            {
                Console.WriteLine($"\n{player.GetPlayerInfo()}");
                Console.Write("\n1. Adventure\n2. Hunt\n3. Rest\n4. Exit\nWhat do you want to do(number)? ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();

                if (choice == 1)
                {
                    ForestClearingOne.Go(player);
                }
                else if (choice == 2)
                {
                    Hunt.HuntCreatures(player);
                }
                else if (choice == 3)
                {
                    Rest.WellRested(player);
                }
                else if (choice == 4)
                {
                    Console.WriteLine("\nThank you for playing!");
                    Environment.Exit(0);
                }
                else
                {
                    InvalidInput.ShowRandomMessage();
                }
            }
        }
    }
}