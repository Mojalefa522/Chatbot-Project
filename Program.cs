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
        Console.WriteLine("=================================");
        Console.WriteLine("  CYBERSECURITY AWARENESS BOT");
        Console.WriteLine("=================================");
        Console.WriteLine("        _________");
        Console.WriteLine("       /         \\");
        Console.WriteLine("      /           \\");
        Console.WriteLine("     |             |");
        Console.WriteLine("     |             |");
        Console.WriteLine("     |_____________|");
        Console.WriteLine("     |  _________  |");
        Console.WriteLine("     | |  _____  | |");
        Console.WriteLine("     | | |     | | |");
        Console.WriteLine("     | | |_____| | |");
        Console.WriteLine("     | |_________| |");
        Console.WriteLine("     |             |");
        Console.WriteLine("     |_____________|");
        Console.ResetColor();


        Console.Write("Manta:What is yout name?:"+ " ");
        string name = Console.ReadLine();
        name = char.ToUpper(name[0]) + name.Substring(1);
        Console.WriteLine();

        Console.WriteLine($"Manta:Welcome {name}! I am Manta,your Cybersecurity Awareness Bot");
        Console.WriteLine("You can ask me aboout passwords , phishing or safe browsing");

        ChatManta bot = new ChatManta();
        bot.Start();
    }
}