using System;

namespace TextAdventureGame
{
    class ForestClearingThree
    {
        private static bool spiderInBush = true;
        private static bool shedKeyInBush = true;
        private static List<string> options = new List<string> { "Check the bush", "Inspect surroundings", "Go back" };
        public static void AddOption(string option)
        {
            options.Add(option);
        }

        //Method for taking the player to go to this location which is called ForestClearingThree. The method contains conditionals that accepts input from the player to choose a course of action while in this location. Returns nothing.
        public static void Go(Player player)
        {
            while (true)
            {
                Console.WriteLine("You're on a forest clearing. There's a large bush in the middle of the clearing. No other paths other than the one you took.\n");
                for (int i = 0; i < options.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {options[i]}");
                }
                Console.Write("What do you want to do(number): ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();
                if (choice == 1)
                {
                    //if spider is in the bush
                    if (spiderInBush)
                    {
                        Console.WriteLine("You went closer to the large bush. Unknowingly, something lunge at you pulling you in the large bush. You never knew what it was. Everything went dark.");
                        player.Died();
                    }
                    //if key is still in the bush
                    else if (shedKeyInBush)
                    {
                        Console.WriteLine("With the large spider out of the way, you search the large bush. You see a key hanging in one of it's branches. You don't know how it got there. You took the key.");
                        ForestClearingTwo.ShedKeyObtained();
                        shedKeyInBush = false;
                    }
                    //if spider is not there and key is taken
                    else
                    {
                        Console.WriteLine("Nothing to be found inside the large bush.");
                    }
                }
                else if (choice == 2)
                {
                    //if spider is still in bush
                    if (spiderInBush)
                    {
                        Console.WriteLine("You stopped and looked around. You have a bad feeling looking at the large bush. Maybe you could throw something?");
                        //options.Add("Throw the rock at the bush");
                    }
                    //if the spider is killed
                    else
                    {
                        Console.WriteLine("The only thing standing out is the large bush in the middle. Nothing else.");
                    }
                }
                else if (choice == 3)
                {
                    //Go back to the first location
                    ForestClearingOne.Go(player);
                }
                else if (choice == 4 && options.Count == 4)
                {
                    //Fight the spider and set the spiderInBush to false
                    Console.WriteLine("You threw the rock at the large bush. Then you heard a loud screeching sound. A large spider came out of the bush. You inflicted damage from that rock throw. The spider charges at you. You engage in battle.");
                    Spider spider = new Spider();
                    spider.Health -= 3; //Rock throw damage to the spider
                    StrictBattle.Commence(player, spider);
                    options.Remove("Throw the rock at the bush");
                    spiderInBush = false;
                }
                else
                {
                    InvalidInput.ShowRandomMessage();
                }
            }
        }
    }
}