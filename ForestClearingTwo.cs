using System;
using System.ComponentModel.Design;

namespace TextAdventureGame
{
    class ForestClearingTwo
    {
        private static bool wolfBehindShed = true;
        private static bool inspectedSurroundings = false;
        private static bool hasShedKey = false;
        private static bool shedSearched = false;

        //Method for accessing the private bool hasShedKey and changing it's value to true if the player found the shed key.
        public static void ShedKeyObtained()
        {
            hasShedKey = true;
        }

        //Method for taking the player to go to this location which is called ForestClearingTwo. The method contains conditionals that accepts input from the player to choose a course of action while in this location. Returns nothing.
        public static void Go(Player player)
        {

            while (true)
            {
                Console.WriteLine("You're on a forest clearing. An abandoned storage shed in the middle of the clearing. No other paths other than the one you took.");
                Console.WriteLine("\n1. Check the shed\n2. Check behind the shed\n3. Inspect surroundings \n4. Go back");
                Console.Write("What do you want to do(number): ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();

                if (choice == 1)
                {
                    //if the player has the shed key and the shed is not yet searched
                    if (hasShedKey && !shedSearched)
                    {
                        Console.WriteLine("You used the key you found. The door unlocked. As you looked inside, there wasn't anything worth to take apart from a single sturdy rope. You took the rope.");
                        shedSearched = true;
                        BridgeOne.ObtainedRope();
                    }
                    //if the player doesnt have the shed key
                    else if (!hasShedKey)
                    {
                        Console.WriteLine("You tried opening the shed door. It's locked. There's a keyhole visible on the door.");
                    }
                    //if the shed is already searched meaning the rope is already taken
                    else if (shedSearched)
                    {
                        Console.WriteLine("You searched the shed already. Nothing is worthy to take.");
                    }
                }
                else if (choice == 2)
                {
                    //if surroundings inspected and wolf is behind the shed, fight the wolf and get the item
                    if (inspectedSurroundings && wolfBehindShed)
                    {
                        Console.WriteLine("You cautiously went behind the shed. There was a wolf. You engaged in battle.");
                        Wolf wolf = new Wolf();
                        Battle.Commence(player, wolf);
                        if (player.Health <= 0)
                        {
                            player.Died();
                        }
                        else if (wolf.Health <= 0)
                        {
                            wolfBehindShed = false;
                            Console.WriteLine("After defeating the wolf. You found a rock large enough to completely fill your hand. There are rocks all around the place but not as large as this. You felt that you might need it for something. You took the rock.");
                            //hasShedKey = true;
                            ForestClearingThree.AddOption("Throw the rock at the bush");
                        }
                    }
                    //if surroundings not inspected and wolf is still behind the shed, the player dies from surprise attack.
                    else if (!inspectedSurroundings && wolfBehindShed)
                    {
                        Console.WriteLine("You quickly went behind the shed. Unaware, a wolf was hiding and lunge directly at you biting your head first.");
                        player.Died();
                    }
                    else
                    {
                        Console.WriteLine("Nothing to be found behind the shed.");
                    }

                }
                else if (choice == 3)
                {
                    //if surroundings not inspected and wolf is still behind the shed. Set inspected to true
                    if (!inspectedSurroundings || wolfBehindShed)
                    {
                        Console.WriteLine("You stopped for a moment and looked around. You hear something moving behind the shed.");
                        inspectedSurroundings = true;
                    }
                    //if the wolf is defeated
                    else
                    {
                        Console.WriteLine("Nothing of interest to be found as you look around aside from the shed.");
                    }
                }
                else if (choice == 4)
                {
                    ForestClearingOne.Go(player);
                }
                else
                {
                    InvalidInput.ShowRandomMessage();
                }
            }

        }
    }
}