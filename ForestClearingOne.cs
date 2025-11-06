using System;
using System.ComponentModel.Design;

namespace TextAdventureGame
{
    class ForestClearingOne
    {

        //Method for taking the player to go to this location which is called ForestClearingOne. The method contains conditionals that accepts input from the player to choose a course of action while in this location. Returns nothing.
        public static void Go(Player player)
        {
            while (true)
            {
                if (player.Health <= 0)
                {
                    break;
                }
                Console.WriteLine("You're on a forest clearing. There's a path to the west, north, and east.");
                Console.WriteLine("\n1. Go west\n2. Go north\n3. Go east\n4. Go back to camp");
                Console.Write("What do you want to do(number): ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();

                if (choice == 1)
                {
                    ForestClearingTwo.Go(player);
                }
                else if (choice == 2)
                {
                    BridgeOne.Go(player);
                }
                else if (choice == 3)
                {
                    ForestClearingThree.Go(player);
                }
                else if (choice == 4)
                {
                    Menu.ShowMenu(player);
                }
                else
                {
                    InvalidInput.ShowRandomMessage();
                }
            }

        }
    }
}