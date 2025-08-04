namespace Weapons
{
    public class MagicStuff : Weapon
    {
        private int _damageMultiplier;
        public MagicStuff(int damage, WeaponView weaponView) : base(damage, weaponView)
        {
            _damageMultiplier = 2;
        }

        public override int Attack( bool isBlocked)
        {
            int baseDamage = GetDamage();
            
            if (isBlocked)
            {
                GetWeaponView().DisplayBlockAttackMessage();
                return 0;
            }
            
            int damage = baseDamage * _damageMultiplier;
            GetWeaponView().DisplayMagicStuffMessage(damage);
            return damage;
        }

        public override Weapon Clone()
        {
            return new MagicStuff(GetDamage(), GetWeaponView());
        }
    }
}