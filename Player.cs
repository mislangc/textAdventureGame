using System;

namespace TextAdventureGame
{
    public class Player
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }
        public int Level { get; set; }
        public List<string> Items { get; set; }

        //Player Constructor
        public Player(string name)
        {
            Name = name;
            Health = 10;
            Attack = 3;
            Defense = 1;
            Level = 1;
            Items = [];
        }
        //Method that returns a string displaying the name and health of the player on the main menu and during battle
        public string GetPlayerInfo()
        {
            string info = $"Name: {Name}\nHealth: {Health}";
            return info;
        }

        //Method that displays message to the console that a the player has died and terminates the software.
        public void Died()
        {
            Console.WriteLine("You died. Game over...");
            Environment.Exit(0);
        }
    }
}