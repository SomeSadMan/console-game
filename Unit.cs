namespace Weapons
{
    public abstract class Unit
    {
        private Health _health;
        private Weapon _weapon;

        public Unit(Weapon weapon)
        {
            _health = new Health(100);
            _weapon = weapon;
        }

        public virtual void TakeDamage(int damage)
        {
            _health.TryTakeDamage(damage);
        }

        public abstract void Attack(Unit target);

        public Weapon ChangeWeapon(Weapon newWeapon)
        {
            _weapon = newWeapon;
            return _weapon;
        }

        public int GetHealthValue()
        {
            return _health.GetValue();
        }

        public int GetMinHealthValue()
        {
            return _health.GetMinValue();
        }

        public int GetWeaponDamage()
        {
            return _weapon.GetDamage();
        }

        public int AttackWithWeapon(bool isBlocked)
        {
            return _weapon.Attack(isBlocked);
        }

        public bool IsDead()
        {
            return _health.GetDeathStatus();
        }
    }
}