using Gun;

namespace Character
{
    public interface IGunHolder
    {
        IGun CurrentWeapon { get; }
    }
}
