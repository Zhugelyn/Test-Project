namespace Gun.FireStrategy
{
    public class SingleFireStrategy :IFireStrategy
    {
        public void OnShootPerformed(IGun gun) => gun.Shoot();

        public void OnShootCanceled(IGun gun) {}
    }
}