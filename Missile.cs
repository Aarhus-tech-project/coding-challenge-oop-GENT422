namespace SpaceShooter
{
    class Missile : GameObject, ICanMove, ICanExplode
    {
        private int direction;
        public bool FromPlayer { get; }
        public int Damage { get; }

        public Missile(int x, int y, int dir, bool fromPlayer, int damage)
            : base("Missile", (x, y), 1)   // meget lille hp (kan være 1)
        {
            direction = dir;
            FromPlayer = fromPlayer;
            Damage = damage;
        }

        public void Move()
        {
            Position = (Position.x, Position.y + direction);
        }

        public void Explode()
        {
            Renderer.Explosion(Position.x, Position.y);
        }

        public override void Update()
        {
            Move();
            Renderer.DrawMissile(this);
        }
    }
}