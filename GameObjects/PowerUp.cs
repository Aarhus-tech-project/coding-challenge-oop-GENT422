namespace SpaceShooter
{
    class PowerUp : GameObject, ICollectible
    {
        public PowerUp(int x, int y) 
            : base("PowerUp", (x, y), 1) { }

        public override void Update()
        {
            Renderer.DrawPowerUp(this); 
        }
    }
}