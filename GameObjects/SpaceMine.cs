namespace SpaceShooter
{
    class SpaceMine : GameObject, ICanExplode, IDamageable, ICanMove
    {
        public SpaceMine(int x)
            : base("Mine", (x, 5), 1) { }

        public void Explode()
        {
            Renderer.Explosion(Position.x, Position.y);
        }
        
        public void TakeDamage(int amount)
        {
             
        }
        public void Move ()
        {   
           
        }
        public override void Update()
        {
            Renderer.DrawAsteroid(this);  
        }
    }
}