using System;

namespace TextAdventureGame
{
    public static class Rest
    {
        //Method that accepts a Player type variable to add health during resting in camp. The maximum health for now is 10. A maximum of 5 health is added per rest.
        public static void WellRested(Player player)
        {
            if (player.Health >= 10)
            {
                Console.WriteLine("\nYour health is full...");
            }
            else
            {
                int healthRestored = 10 - player.Health;
                if (healthRestored > 5)
                {
                    player.Health += 5;
                    Console.WriteLine($"\nYou rest for a while.\nYou gained 5 health.");
                }
                else
                {
                    player.Health += healthRestored;
                    Console.WriteLine($"\nYou rest for a while.\nYou gained {healthRestored} health.");
                }
            }
        }
    }
}