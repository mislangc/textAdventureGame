using System;

namespace TextAdventureGame
{
    class InvalidInput
    {
        //Displays a random invalid message to the Console if the player input is not in the choices or a different value type.
        public static void ShowRandomMessage()
        {
            List<string> invalidMessages = new List<string> {
                "Invalid input",
                "Your input was invalid",
                "Type a number from the choices",
                "That was not in choices" };

            Random random = new();
            int num = random.Next(0, invalidMessages.Count);
            Console.WriteLine(invalidMessages[num]);
        }
    }
}