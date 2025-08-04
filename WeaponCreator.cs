using System;
using System.Collections.Generic;

namespace Weapons
{
    public class WeaponCreator
    {
        private Dictionary<int, Weapon> _weapons;
        private WeaponView _weaponView;
        private Random _random;
        
        public WeaponCreator()
        {
            _random = new Random();
            _weaponView = new WeaponView();
            
            _weapons = new Dictionary<int, Weapon>()
            {
                { 1, new Sword(7 , _weaponView) },
                { 2, new Bow(4 , _weaponView) },
                { 3, new MagicStuff(9, _weaponView) }
            };
        }
        
        public Weapon Create(int weaponMenuItem)
        {
            if (_weapons.TryGetValue(weaponMenuItem, out Weapon weapon))
            {
                return weapon.Clone();
            }
            
            return null;
        }

        public Weapon CreateRandomWeapon()
        {
            int randomWeaponItem = _random.Next(1, 4);
            
            if (_weapons.TryGetValue(randomWeaponItem, out Weapon randomWeapon))
            {
                return randomWeapon.Clone();
            }
            
            return null;
        }
    }
}