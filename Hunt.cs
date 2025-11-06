using System;

namespace TextAdventureGame
{
    class Hunt
    {
        //Method for the second option in the main menu, Hunt. Returns nothing. Generate a random number based on the length of the list. Use that number to access an index in the list of creatures. The creature chosen will be the one the player is figthing during Battle.Commence method.
        public static void HuntCreatures(Player player)
        {
            while (true)
            {
                List<Creature> creatures = new List<Creature>();
                creatures.Add(new Goblin());
                creatures.Add(new Spider());
                creatures.Add(new Wolf());
                Random random = new();
                int num = random.Next(0, creatures.Count);
                creatures[num].Appear();
                Battle.Commence(player, creatures[num]);
                break;
            }

        }
    }
}