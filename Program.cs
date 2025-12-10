using System;

namespace SpaceShooter
{
    class Program
    {
        static Difficulty StartMenu(out string name)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(@"
███████╗██████╗  █████╗  ██████╗███████╗
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝
███████╗██████╔╝███████║██║     █████╗  
╚════██║██╔═══╝ ██╔══██║██║     ██╔══╝  
███████║██║     ██║  ██║╚██████╗███████╗
╚══════╝╚═╝     ╚═╝  ╚═╝ ╚═════╝╚══════╝
        🚀 SPACE SHOOTER 🚀
Tryk ENTER for at fortsætte
");
            Console.ResetColor();
            Console.ReadLine();

            Console.Write("Indtast navn: ");
#pragma warning disable CS8601 // Possible null reference assignment.
            name = Console.ReadLine();
#pragma warning restore CS8601 // Possible null reference assignment.

            Console.WriteLine("\n1. Let\n2. Medium\n3. Svær");

            while (true)
            {
                var k = Console.ReadKey(true).KeyChar;
                if (k == '1') return Difficulty.Easy;
                if (k == '2') return Difficulty.Medium;
                if (k == '3') return Difficulty.Hard;
            }
        }

        static void Main()
        {
            Console.CursorVisible = false;
            var diff = StartMenu(out string name);
            var player = new PlayerShip(name);
            new Game(player, diff).Run();
        }
    }
}
