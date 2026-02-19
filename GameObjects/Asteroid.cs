namespace SpaceShooter
{
    class Asteroid : GameObject, IDamageable, ICanMove
    {
        public Asteroid(int x)
            : base("Asteroid", (x, 0), 20) { }

        public void TakeDamage(int amount) => HP -= amount;

        public void Move()
        {
            Position = (Position.x, Position.y + 1);
        }

        public override void Update()
        {
            Move();
            Renderer.DrawAsteroid(this);
        }
    }
}