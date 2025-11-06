using System;
using System.Globalization;

namespace TextAdventureGame
{
    class BridgeOne
    {
        private static bool hasRope = false;
        private static bool bridgeFixed = false;

        //Method for changing the value of the hasRope variable to true if the player obtained a rope.
        public static void ObtainedRope()
        {
            hasRope = true;
        }
        private static List<string> options = new List<string> { "Check the bridge", "Go back", "Look below the cliff" };

        //Method for taking the player to go to this location which is called BridgeOne. The method contains conditionals that accepts input from the player to choose a course of action while in this location. Returns nothing.
        public static void Go(Player player)
        {
            while (true)
            {
                Console.WriteLine("You see a bridge in front of you hanging over a cliff. There's a path to the north pass the bridge. \n");
                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }
                Console.Write("What do you want to do(number): ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();

                if (choice == 1)
                {
                    //if the bridge is not fixed and the player has no rope
                    if (!bridgeFixed && !hasRope)
                    {
                        Console.WriteLine("The bridge is broken. Only one side of the bridge rope is attached to a pole on your side of the cliff. The other side is attached to both poles.");
                    }
                    //if the bridge is not fixed and the player has the rope
                    else if (!bridgeFixed && hasRope)
                    {
                        Console.WriteLine("You fixed the bridge by using the sturdy rope you have and attached it to a pole. It's crossable now.");
                        bridgeFixed = true;
                        options.Add("Cross the bridge");
                    }
                    //if the bridge is fixed
                    else if (bridgeFixed)
                    {
                        Console.WriteLine("The bridge is fixed. It's crossable now.");
                    }
                }
                else if (choice == 2)
                {
                    //Go back to ForestClearingOne
                    ForestClearingOne.Go(player);
                }
                else if (choice == 3)
                {
                    //Clumsy player
                    Console.WriteLine("You approached the edge of the cliff. You looked down and saw that it's so deep that you can't see the bottom. As you tried to walk back, your right foot slips starting your fall. It is so deep that it felt forever when you were falling. Then, everything went dark.");
                    player.Died();
                }
                else if (choice == 4 && options.Count == 4)
                {
                    //The final battle. Player must rest in camp before fighting the goblins
                    Console.WriteLine("You crossed the bridge. Upon reaching the other side, two goblins appeared and charged at you.");
                    Goblin goblinOne = new Goblin();
                    Goblin goblinTwo = new Goblin();
                    StrictBattle.Commence(player, goblinOne);
                    Console.WriteLine("First goblin defeated.");
                    StrictBattle.Commence(player, goblinTwo);
                    Console.WriteLine("Second goblin defeated");
                    Console.WriteLine("After the battle, you continued your path forward");
                    Console.WriteLine("Thank you for playing! That's the only content for now. Future updates may or may not come. Hope you enjoyed it even if it's just a short time. Game Over!");
                    Environment.Exit(0);
                }
            }
        }
    }
}