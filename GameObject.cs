namespace SpaceShooter
{
    abstract class GameObject
    {
        public string Name { get; protected set; }
        public (int x, int y) Position { get; protected set; }
        public int HP { get; protected set; }

        protected GameObject(string name, (int x, int y) pos, int hp)
        {
            Name = name;
            Position = pos;
            HP = hp;
        }

        public abstract void Update();
    }
}
