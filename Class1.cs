using System;

class ChatManta
{
    void ReplyHeader()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("====================================================================================");
        Console.ResetColor();
    }

    void ShowMenu()
    {
        Console.ForegroundColor = ConsoleColor.Blue;

        Console.WriteLine();
        Console.WriteLine("====================================================================================");
        Console.WriteLine("        CYBERSECURITY TOPICS MENU");
        Console.WriteLine("====================================================================================");
        Console.ResetColor();

        Console.WriteLine("1. Password Security");
        Console.WriteLine("2. Phishing Attacks");
        Console.WriteLine("3. Safe Browsing");
        Console.WriteLine("4. Two-Factor Authentication (2FA)");
        Console.WriteLine("5. Malware");
        Console.WriteLine("6. Public Wi-Fi Safety");
        Console.WriteLine("7. Software Updates");
        Console.WriteLine("8. Social Engineering");

        Console.WriteLine("====================================================================================");
        Console.WriteLine("Manta: Type a topic name,or number next to the corresponding topic to learn more.");
        Console.WriteLine("Manta: Type 'exit' if you want to quit.");
        Console.WriteLine("====================================================================================");

    }

    public void Start()
    {
        ShowMenu();

        while (true)
        {
            Console.Write("\nYour Reply: ");
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Manta: Please enter a question.");
                continue;
            }

            input = input.ToLower();

            if (input.Contains("1") || input.Contains("password"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Strong passwords should be long and include letters, numbers, and special characters.");
            }
            else if (input.Contains("2") || input.Contains("phishing"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Phishing is when attackers trick you into revealing private information through fake emails or websites.");
            }
            else if (input.Contains("3") || input.Contains("safe browsing"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Always check website URLs and avoid suspicious links or downloads.");
            }
            else if (input.Contains("4") || input.Contains("2fa") || input.Contains("two factor"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Two-factor authentication adds an extra layer of security by requiring a second verification step.");
            }
            else if (input.Contains("5") || input.Contains("malware"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Malware is harmful software such as viruses or ransomware that can damage your system or steal data.");
            }
            else if (input.Contains("6") || input.Contains("public wifi") || input.Contains("public wi-fi"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Public Wi-Fi can be unsafe. Avoid accessing sensitive accounts like banking when using public networks.");
            }
            else if (input.Contains("7") || input.Contains("updates") || input.Contains("software updates"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Software updates fix security vulnerabilities that hackers might exploit.");
            }
            else if (input.Contains("8") || input.Contains("social engineering"))
            {
                ReplyHeader();
                Console.WriteLine("Manta: Social engineering is when attackers manipulate people into giving away confidential information.");
            }
            else if (input.Contains("exit"))
            {
                Console.WriteLine("Manta: Stay safe online. Thanks for using this service. Goodbye! :)");
                break;
            }
            else
            {
                Console.WriteLine("Manta: I didn't quite understand. Try typing a number (1–8), a topic name, or 'exit'.");
            }

            ShowMenu(); // <-- menu appears again after every reply
        }
    }
}