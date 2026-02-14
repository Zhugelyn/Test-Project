using Gun;

namespace Character
{
    public interface IGunHolder
    {
        void SwapGun();
        IGun CurrentWeapon { get; }
    }
}
