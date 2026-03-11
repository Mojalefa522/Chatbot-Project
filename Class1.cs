using System;

class ChatManta
{
    public void Start()
    {
        while (true)
        {
            Console.Write("\nYou: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Manta: Please enter a question.");
                continue;
            }

            input = input.ToLower();

            if (input.Contains("password"))
            {
                Console.WriteLine("Manta: Use a long password with a combination of letters, numbers and special characters. This ensures your password is strong.");
            }
            else if (input.Contains("phishing"))
            {
                Console.WriteLine("Manta: Phishing is when attackers trick you into revealing private or personal information for their own gain.");
            }
            else if (input.Contains("safe browsing"))
            {
                Console.WriteLine("Manta: Always check website URLs and avoid suspicious emails or links.");
            }
            else if (input.Contains("exit"))
            {
                Console.WriteLine("Manta: Stay safe online. Thanks for using this service. Goodbye! :)");
                break;
            }
            else
            {
                Console.WriteLine("Manta: I didn't quite understand. Try typing password, phishing, safe browsing, or exit.");
            }
        }
    }
}