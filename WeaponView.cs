using System;

namespace Weapons
{
    public class WeaponView
    {
        public int GetWeaponDamage()
        {
            Console.Write("Введите урон оружия: ");
            int damage = int.Parse(Console.ReadLine());
            
            if (damage > 0)
            {
                return damage;
            }

            return 0;
        }

        public void DisplaySwordAttackMessage(int damage)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine($"Меч рассекает воздух и наносит {damage} урона.");
            Console.ResetColor();
        }

        public void DisplayBowAttackMessage(int damage)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"Лук выпускает стрелу и наносит {damage} урона.");
            Console.ResetColor();
        }

        public void DisplayMagicStuffMessage(int damage)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"Магический посох кастует заклятие на понос и наносит {damage} урона.");
            Console.ResetColor();
        }

        public void DisplayBlockAttackMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"Враг заблокировал атаку, вы нанесли 0 урона.");
            Console.ResetColor();
        }
    }
}