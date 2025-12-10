namespace SpaceShooter
{
    class EnemyUfo : GameObject, IDamageable, ICanShoot, ICanMove
    {
        public EnemyUfo(int x)
            : base("Enemy UFO", (x, 0), 20) { }

        public void TakeDamage(int amount) => HP -= amount;

        public void Move()
        {
            Position = (Position.x, Position.y + 1);
        }

        public void MoveSmart(int playerX)
        {
            if (playerX > Position.x) Position = (Position.x + 1, Position.y);
            else if (playerX < Position.x) Position = (Position.x - 1, Position.y);
        }

        public Missile Shoot() =>
            new Missile(Position.x, Position.y + 1, 1, false, 10);

        public override void Update()
        {
            Move();
            Renderer.DrawEnemy(this);
        }
    }
}