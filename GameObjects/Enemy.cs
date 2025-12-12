namespace SpaceShooter
{
    abstract class Enemy : GameObject
    {
        protected Enemy(string name, (int x, int y) pos, int hp)
            : base(name, pos, hp)
        {
        } 
    }
}