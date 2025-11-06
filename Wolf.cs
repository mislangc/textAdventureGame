using System;

namespace TextAdventureGame
{
    //Wolf clas inherits from Creature class
    class Wolf : Creature
    {
        public Wolf()
        {
            Health = 5;
            Attack = 3;
            Defense = 1;
        }
        //Shows a message to the console that a wolf enemy has appeared
        public override void Appear()
        {
            Console.WriteLine("Wolf has appeared!");
        }
        //Show the health and name of the wolf during battle
        public override void ShowStats()
        {
            Console.WriteLine($"Wolf's health: {Health}");
        }
    }
}