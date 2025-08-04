using System;

namespace Weapons
{
    public class Enemy : Unit
    {
        private Random _random;
        private bool _isDefending;

        public Enemy(Weapon weapon) : base(weapon)
        {
            _random = new Random();
            _isDefending = false;
        }
        
        public override void TakeDamage(int damage)
        {
            if (_isDefending)
            {
                BlockDamage();
            }
            else
            {
                base.TakeDamage(damage);
                int health = GetHealthValue();
                Console.WriteLine($"У врага осталось {health} здоровья.");
            }
        }
        
        public override void Attack(Unit target)
        {
            int damage = GetWeaponDamage();
            Console.WriteLine($"Враг нанес {damage} урона!"); 
            target.TakeDamage(damage);
        }
        
        private void BlockDamage()
        {
            if (_isDefending)
            {
                Console.WriteLine("Враг заблокировал атаку!");
                _isDefending = false;
            }
        }
        
        public void PerformAction(Unit target)
        {
            int minValue = 0;
            int maxValue = 101;
            int percentThreshold = 30;

            const int BlockAction = 1;
            const int AttackAction = 2;

            int randomAction = _random.Next(minValue, maxValue) <= percentThreshold ? BlockAction : AttackAction;

            switch (randomAction)
            {
                case BlockAction:
                    Console.WriteLine("Враг принял защитную стойку!");
                    _isDefending = true;
                    break;

                case AttackAction:
                    Attack(target);
                    break;
            }
        }

        public bool IsDead()
        {
            return base.IsDead();
        }
        
        public bool GetDefendingStatus()
        {
            return _isDefending;
        }
    }
}