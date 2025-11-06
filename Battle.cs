using System;
using System.Runtime.InteropServices;

namespace TextAdventureGame
{
    class Battle
    {
        //Method that starts the battle between a player and a creature. Returns nothing. Shows a message to the console if the enemy was defeated, the player died, or the player flees.
        public static void Commence(Player player, Creature creature)
        {
            while (creature.Health > 0 && player.Health > 0)
            {
                //Shows the creature health stat and name during battle
                creature.ShowStatsTwo();
                Console.WriteLine($"{player.Name}'s health: {player.Health}");
                Console.Write("\n1. Attack\n2. Flee (50% chance)\nChoose your action(number): ");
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
                    Random random = new Random();
                    int num = random.Next(0, 2);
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