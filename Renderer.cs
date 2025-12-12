namespace SpaceShooter
{
    static class Renderer
    {
        private static void SafeDraw(int x, int y, string symbol, ConsoleColor color)
        {
            if (x < 0 || x >= Console.WindowWidth) return;
            if (y < 1 || y >= Console.WindowHeight) return;

            Console.ForegroundColor = color;
            Console.SetCursorPosition(x, y);
            Console.Write(symbol);
            Console.ResetColor();
        }

        public static void DrawPlayer(PlayerShip p) =>
            SafeDraw(p.Position.x, p.Position.y, "🚀", ConsoleColor.Cyan);

        public static void DrawEnemy(GameObject e) =>
            SafeDraw(e.Position.x, e.Position.y, "👾", ConsoleColor.Magenta);

        public static void DrawAsteroid(GameObject a) =>
            SafeDraw(a.Position.x, a.Position.y, "☄️", ConsoleColor.DarkYellow); 

        public static void DrawPowerUp(PowerUp p)
{
           SafeDraw(p.Position.x, p.Position.y, "💎", ConsoleColor.Green);
}

        public static void DrawMissile(GameObject m) =>
            SafeDraw(m.Position.x, m.Position.y, "💥", ConsoleColor.Red);

        public static void Explosion(int x, int y)
        {
            SafeDraw(x, y, "💥", ConsoleColor.Yellow);
            Thread.Sleep(40);
        }

        public static void DrawUI(PlayerShip p, Difficulty d)
        {
            try
            {
                Console.SetCursorPosition(0, 0);
                Console.Write($"HP: {p.HP} | Score: {p.Score} | {d} | Q = Quit   ");
            }
            catch { }
        }
    }
}
