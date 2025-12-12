using System;

namespace SpaceShooter
{
    abstract class GameObject
    {
        public string Name { get; }
        public (int x, int y) Position { get; protected set; }
        public int HP { get; protected set; }

        protected GameObject(string name, (int x, int y) pos, int hp)
        {
            Name = name;
            Position = pos;
            HP = hp;
        }
        protected void Damage(int amount)
        {
            HP -= amount;
        }
        public virtual void Update()
        {
            Console.WriteLine($"Updating {Name}");
        }
    }
}