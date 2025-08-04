namespace Weapons
{
    public class Bow : Weapon
    {
        private int _damageMultiplier;
        public Bow(int damage, WeaponView weaponView) : base(damage, weaponView)
        {
            _damageMultiplier = 1;
        }

        public override int Attack(bool isBlocked)
        {
            int baseDamage = GetDamage();
            
            if (isBlocked)
            {
                GetWeaponView().DisplayBlockAttackMessage();
                return 0;
            }
            
            int damage = baseDamage * _damageMultiplier;
            GetWeaponView().DisplayBowAttackMessage(damage);
            return damage;
        }

        public override Weapon Clone()
        {
            return new Bow(GetDamage(), GetWeaponView());
        }
    }
}