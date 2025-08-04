using System;

namespace Weapons
{
    public class Character : Unit
    {
        public Character(Weapon weapon) : base(weapon)
        {
           
        }
        
        public override void TakeDamage(int damage)
        {
            base.TakeDamage(damage);
            Console.WriteLine($"У героя осталось {GetHealthValue()} здоровья.");
        }
        
        public override void Attack(Unit target)
        {
            if (target is Enemy enemy)
            {
                bool isBlocked = enemy.GetDefendingStatus();
                int damage = AttackWithWeapon(isBlocked);
                target.TakeDamage(damage);
            }
        }
        
        public bool IsDead()
        {
            return base.IsDead();
        }
    }
}