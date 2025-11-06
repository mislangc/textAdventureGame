using System;

namespace TextAdventureGame
{
    abstract class Creature
    {
        public int Health { get; set; }
        public int Attack { get; set; }
        public int Defense { get; set; }

        //Abstract method required for subclasses to override. It's purpose is to show a message to the console telling that a certain type of creature has appeared.
        public abstract void Appear();

        //Abstract method required for subclasses to override. It's purpose is to show the stats of the creature during battle.
        public abstract void ShowStats();


        //Method that has the same purpose as the ShowStats method but no override is needed. Gets the  type of the one inheriting then it's name to display to the console accompanied by the creature health.
        public void ShowStatsTwo()
        {
            Console.WriteLine($"\n{this.GetType().Name}'s health: {Health}");
        }
    }
}