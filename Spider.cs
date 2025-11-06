using System;

namespace TextAdventureGame
{
    //Spider class inherits from Creature class
    class Spider : Creature
    {
        public Spider()
        {
            Health = 7;
            Attack = 3;
            Defense = 0;
        }
        //Shows a message to the console that a spider enemy has appeared
        public override void Appear()
        {
            Console.WriteLine("Spider has appeared!");
        }
        //Shows the name and health of the spider enemy during battle
        public override void ShowStats()
        {
            Console.WriteLine($"Spider's health: {Health}");
        }
    }
}