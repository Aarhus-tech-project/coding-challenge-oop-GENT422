namespace SpaceShooter
{
    class Missile : GameObject, ICanMove, ICanExplode
    {
        private int direction;

        public bool FromPlayer { get; }
        public new int Damage { get; }   

        public Missile(int x, int y, int dir, bool fromPlayer, int damage)
            : base("Missile", (x, y), 1)
        {
            direction = dir;
            FromPlayer = fromPlayer;

           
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
