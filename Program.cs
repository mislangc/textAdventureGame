// See https://aka.ms/new-console-template for more information
using System;

namespace TextAdventureGame
{
    class Program
    {
        //The Main Method that starts the whole software and play the game
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Forest Labyrinth!");

            //Use the Start class CreatePlayer method to get the string input name for the player
            string playerName = Start.CreatePlayer();
            Console.WriteLine($"\nWelcome {playerName}!");
            Player playerOne = new(playerName);

            //Use the Menu Class ShowMenu method to show to the console the starting screen of the player after creating a character.
            Menu.ShowMenu(playerOne);
        }
    }
}