namespace Gun.FireStrategy
{
    public interface IFireStrategy
    {
        void OnShootPerformed(IGun gun);
        void OnShootCanceled(IGun gun);
    }
}