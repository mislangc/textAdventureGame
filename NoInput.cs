using System;

namespace TextAdventureGame
{
    class NoInput
    {
        //Method for displaying a random no input message to the console if the choices the player makes has no input. Use in Start.CreatePlayer method and player choices during the game.
        public static void ShowRandomMessage()
        {
            List<string> noInputMessages = new List<string> {
                "You left it blank",
                "You typed nothing",
                "You did not enter anything",
                "Input is empty" };

            Random random = new();
            int num = random.Next(0, noInputMessages.Count);
            Console.WriteLine(noInputMessages[num]);
        }
    }
}