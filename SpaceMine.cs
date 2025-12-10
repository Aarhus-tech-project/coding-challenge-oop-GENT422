namespace SpaceShooter
{
    class SpaceMine : GameObject, ICanExplode
    {
        public SpaceMine(int x)
            : base("Mine", (x, 5), 1) { }

        public void Explode()
        {
            Renderer.Explosion(Position.x, Position.y);
        }

        public override void Update()
        {
            Renderer.DrawAsteroid(this);
        }
    }
}