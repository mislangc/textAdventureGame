using System;
using System.Runtime.InteropServices;

namespace TextAdventureGame
{
    class StrictBattle
    {
        //Method that starts the strict battle between a player and a creature where fleeing is not an option and battle ends if one side is defeated. Returns nothing. 
        public static void Commence(Player player, Creature creature)
        {
            while (creature.Health > 0 && player.Health > 0)
            {
                creature.ShowStatsTwo();
                Console.WriteLine($"{player.Name}'s health: {player.Health}");
                Console.Write("\n1. Attack\n2. Flee (0% chance You can't escape this one)\nChoose your action(number): ");
                Int32.TryParse(Console.ReadLine(), out int choice);
                Console.Clear();
                if (choice == 1)
                {
                    Console.WriteLine("You attacked!");

                    //Player attacks creature
                    creature.Health -= player.Attack - creature.Defense;

                    //If creature is still alive, attack player
                    if (creature.Health > 0)
                    {
                        player.Health -= creature.Attack - player.Defense;

                        if (player.Health <= 0)
                        {
                            player.Died();
                        }
                    }
                    else if (creature.Health <= 0)
                    {
                        Console.WriteLine($"\n{creature.GetType().Name} defeated.\nYou gained XP!");
                    }
                }
                else if (choice == 2)
                {
                    int num = 0;
                    if (num == 1)
                    {
                        Console.WriteLine("You escaped!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Failed to escape...");

                        //Creature attacks player
                        player.Health -= creature.Attack - player.Defense;
                        if (player.Health <= 0)
                        {
                            player.Died();
                        }
                    }
                }
                else
                {
                    InvalidInput.ShowRandomMessage();
                }
            }
        }
    }
}