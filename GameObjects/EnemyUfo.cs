namespace SpaceShooter
{
    class EnemyUfo : Enemy, IDamageable, ICanMove, ICanShoot
    {
        public EnemyUfo(int x)
            : base("Enemy UFO", (x, 0), 20) { }

        public void Move()
        {
            Position = (Position.x, Position.y + 1);
        }

        public Missile Shoot() =>
            new Missile(Position.x, Position.y + 1, 1, false, 10);

        public void TakeDamage(int amount)
        {
            Damage(amount); 
        }

        public override void Update()
        {
            base.Update();   
            Move();
            Renderer.DrawEnemy(this);
        }
    }
}