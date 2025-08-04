namespace Weapons
{
    public abstract class Weapon : ICloneable<Weapon>
    {
        private int _damage;
        private int _minDamage;
        private WeaponView _weaponView;

        public Weapon(int damage, WeaponView weaponView)
        {
            _weaponView = weaponView;
            _minDamage = 1;
            
            if (damage < 0)
            {
                damage = _minDamage;
            }

            _damage = damage;
        }

        public abstract int Attack( bool isBlocked);

        public abstract Weapon Clone();

        public WeaponView GetWeaponView()
        {
            return _weaponView;
        }
        
        public int GetDamage()
        {
            return _damage;
        }
    }
}