using System;
using Gun;
using Gun.FireStrategy;

public class Pistol : ProjectileGun
{
    private void Awake()
    {
        Damage = 20f;
        FireStrategy = new SingleFireStrategy();
    }
}
