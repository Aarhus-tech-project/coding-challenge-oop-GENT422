using System;

namespace SpaceShooter
{
    class PlayerShip : GameObject, IDamageable, ICanShoot, ICanMove, IControllable
    {
        public int Score { get; private set; }

        private RocketEngine Engine = new RocketEngine();
       private Laser laser = new Laser();

        public PlayerShip(string name)
            : base(name, (Console.WindowWidth / 2, Console.WindowHeight - 3), 100) { }

        public void Move(int dx, int dy)
        {
            Position = (
                Math.Clamp(Position.x + dx, 0, Console.WindowWidth - 1),
                Math.Clamp(Position.y + dy, 1, Console.WindowHeight - 1)
            );
        }

        public void Move() { }

        public Missile Shoot() =>
            new Missile(Position.x, Position.y - 1, -1, true, laser.Damage);

        public void TakeDamage(int amount) => HP -= amount;
        public void AddScore(int s) => Score += s;

        public override void Update() => Renderer.DrawPlayer(this);
    }
}