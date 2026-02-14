using Gun.FireStrategy;

namespace Gun
{
    public interface IGun
    {
        void Shoot();
        IFireStrategy FireStrategy { get; }
    }
}