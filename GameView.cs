using System;

namespace Weapons
{
    public class GameView
    {
        public int GetUserChoice()
        {
            while (true)
            {
                Console.Write("выберите пункт меню: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out int result) && result >= 1 && result <= 3)
                {
                    return result;
                }
            
                Console.WriteLine("Ошибка! Пожалуйста, введите число.");
            }
        }
        
        public void DisplayMenu()
        {
            Console.WriteLine("Выберите оружие, которым хотите атаковать врага (введите пункт меню от 1 до 3): ");
            Console.WriteLine("1.Меч");   
            Console.WriteLine("2.Лук");   
            Console.WriteLine("3.Магический посох");   
        }

        public void DisplayActionsMenu()
        {
            Console.WriteLine("1.Атаковать");
            Console.WriteLine("2.Сменить оружие");
            Console.WriteLine("3.Сбежать");
        }

        public void DisplayCharacterCreatedMessage()
        {
            Console.WriteLine("Герой создан");
        }

        public void DisplayEnemyCreatedMessage()
        {
            Console.WriteLine("Враг создан");
        }

        public void DisplayIncorrectChoiceMessage()
        {
            Console.WriteLine("Такого пункта не существует");
        }

        public void DisplayWinMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Игра окончена! Вы победили!");
            Console.ResetColor();
        }
        
        public void DisplayEscapeMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("При побеге вы случайно споткнулись и умерли. Игра оконечна!");
            Console.ResetColor();
        }
        
        public void DisplayGameOverMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Вас заковырял монстр 1 уровня ха-ха. Игра оконечна!");
            Console.ResetColor();
        }

        public void DisplayDieMessage()
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Герой погиб!");
            Console.ResetColor();
        }
    }
}