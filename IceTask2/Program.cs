// See https://aka.ms/new-console-template for more information
using System.Media;
Console.WriteLine(@"  ________                  .___      ____.       __                  
 /  _____/  ____   ____   __| _/     |    | ____ |  | __ ____   ______
/   \  ___ /  _ \ /  _ \ / __ |      |    |/  _ \|  |/ // __ \ /  ___/
\    \_\  (  <_> |  <_> ) /_/ |  /\__|    (  <_> )    <\  ___/ \___ \ 
 \______  /\____/ \____/\____ |  \________|\____/|__|_ \\___  >____  >
        \/                   \/                       \/    \/     \/ ");

string[,] jokesDatabase = new string[3, 3]
{
    {
        "Why do programmers prefer dark mode? Because light attracts bugs.",
        "How many programmers does it take to change a light bulb? None, that's a hardware problem.",
        "There are 10 types of people in the world: those who understand binary, and those who don't."
    },
    {
        "I'm reading a book on anti-gravity. I just can't put it down.",
        "Hi Hungry, I'm Dad.",
        "What do you call a fake noodle? An impasta."
    },
    {
        "What do you call a bear with no teeth? A gummy bear.",
        "Why don't scientists trust atoms? Because they make up everything!",
        "What do you get from a pampered cow? Spoiled milk."
    }
};
Random random = new Random();

while (true)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("What kind of joke do you want?");
    Console.WriteLine("Choose between: TECH, DAD, ANIMAL");  
    String input = Console.ReadLine();

    if (input.ToUpper().Contains("TECH"))
    {
        Console.ForegroundColor = ConsoleColor.White;
        int randomIndex = random.Next(0, 3);
        Console.WriteLine(jokesDatabase[0, randomIndex]);
        Console.WriteLine("Executing Tech_Humor.exe...");

        try
        {
           // SoundPlayer player = new SoundPlayer("Tech.wav");
            //player.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error playing sound: " + ex.Message);
        }
    }
    else if (input.ToUpper().Contains("DAD"))
    {
        Console.ForegroundColor = ConsoleColor.White;
        int randomIndex = random.Next(0, 3);
        Console.WriteLine(jokesDatabase[1, randomIndex]);
        Console.WriteLine("Executing Dad_Humor.exe...");

        try
        {
           // SoundPlayer player = new SoundPlayer("Dad.wav");
           // player.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error playing sound: " + ex.Message);
        }
    }
    else if (input.ToUpper().Contains("ANIMAL"))
    {
        Console.ForegroundColor = ConsoleColor.White;
        int randomIndex = random.Next(0, 3);
        Console.WriteLine(jokesDatabase[2, randomIndex]);
        Console.WriteLine("Executing Animal_Humor.exe...");

        try
        {
           // SoundPlayer player = new SoundPlayer("Animal.wav");
         //   player.Play();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error playing sound: " + ex.Message);
        }
    }
    else
    {
        Console.WriteLine("Invalid choice. Please choose between: Tech, Dad, Animal");
    }
}

