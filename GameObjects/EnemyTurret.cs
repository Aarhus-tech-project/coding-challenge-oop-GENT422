namespace SpaceShooter
{
    class EnemyTurret : GameObject, IDamageable, ICanShoot
    {
        public EnemyTurret(int x)
            : base("Enemy Turret", (x, 2), 30) { }

        public Missile Shoot() =>
            new Missile(Position.x, Position.y + 1, 1, false, 10);

        public void TakeDamage(int amount) => HP -= amount;

        public override void Update()
        {
            Renderer.DrawEnemy(this);
        }
    }
}