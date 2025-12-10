using System;
using System.Collections.Generic;
using System.Threading;

namespace SpaceShooter
{
    class Game
    {
        PlayerShip player;
        Difficulty diff;

        List<GameObject> objects = new();
        Random rnd = new();

        public Game(PlayerShip p, Difficulty d)
        {
            player = p;
            diff = d;
            objects.Add(player);
        }

        public void Run()
        {
            while (player.HP > 0)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    if (key == ConsoleKey.Q) break;
                    if (key == ConsoleKey.LeftArrow) player.Move(-1, 0);
                    if (key == ConsoleKey.RightArrow) player.Move(1, 0);
                    if (key == ConsoleKey.Spacebar) objects.Add(player.Shoot());
                }

                if (rnd.Next(10) == 0)
                    objects.Add(new EnemyUfo(rnd.Next(Console.WindowWidth)));

                if (rnd.Next(20) == 0)
                    objects.Add(new Asteroid(rnd.Next(Console.WindowWidth)));

                Console.Clear();
                Renderer.DrawUI(player, diff);

                for (int i = objects.Count - 1; i >= 0; i--)
                {
                    objects[i].Update();

                    if (objects[i].HP <= 0)
                        objects.RemoveAt(i);
                }

                Thread.Sleep(90);
            }

            Console.Clear();
            Console.WriteLine("GAME OVER");
            Console.WriteLine($"Score: {player.Score}");
            Console.ReadLine();
        }
    }
}