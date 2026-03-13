using System;
using System.Media;
class Program
{
    static void Main()
    {
        try
        {
            SoundPlayer player = new SoundPlayer("welcome.wav");
            player.Load();
            player.PlaySync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Audio could not be played: " + ex.Message);
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================================");
        Console.WriteLine("$$\\      $$\\  $$$$$$\\   $$$$$$\\   $$$$$$\\  $$$$$$$\\");
        Console.WriteLine("$$$\\    $$$ |$$  __$$\\ $$  __$$\\ $$  __$$\\ $$  __$$\\");
        Console.WriteLine("$$$$\\  $$$$ |$$ /  \\__|$$ /  \\__|$$ /  \\__|$$ |  $$ |");
        Console.WriteLine("$$\\$$\\$$ $$ |$$ |      \\$$$$$$\\  $$ |      $$$$$$$\\ |");
        Console.WriteLine("$$ \\$$$  $$ |$$ |       \\____$$\\ $$ |      $$  __$$\\");
        Console.WriteLine("$$ |\\$  /$$ |$$ |  $$\\ $$\\   $$ |$$ |  $$\\ $$ |  $$ |");
        Console.WriteLine("$$ | \\_/ $$ |\\$$$$$$  |\\$$$$$$  |\\$$$$$$  |$$$$$$$  |");
        Console.WriteLine("\\__|     \\__| \\______/  \\______/  \\______/ \\_______/");
        Console.WriteLine("==========================================================");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Manta:What is yout name?:"+ " ");
        string name = Console.ReadLine();
        name = char.ToUpper(name[0]) + name.Substring(1);
        Console.WriteLine();
        Console.ResetColor();

        Console.WriteLine($"Manta:Welcome {name}! I am Manta,your Cybersecurity Awareness ChatBot...");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.ResetColor();

        ChatManta bot = new ChatManta();
        bot.Start();
    }
}