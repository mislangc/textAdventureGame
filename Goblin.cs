using System;

namespace TextAdventureGame
{
    //Goblin class inherits from Creature class
    class Goblin : Creature
    {
        public Goblin()
        {
            Health = 10;
            Attack = 2;
            Defense = 0;
        }
        //Shows a message to the console that a goblin enemy has appeared
        public override void Appear()
        {
            Console.WriteLine("Goblin has appeared!");
        }
        //Show the health and name of the goblin during battle
        public override void ShowStats()
        {
            Console.WriteLine($"Goblin's health: {Health}");
        }
    }
}