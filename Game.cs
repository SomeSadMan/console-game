using System;

namespace Weapons
{
    public class Game
    {
        private WeaponCreator _weaponCreator;
        private GameView _gameView;

        public Game()
        {
            _weaponCreator = new WeaponCreator();
            _gameView = new GameView();
        }

        public void Run()
        {
            const int AttackMenuItem = 1;
            const int ChangeWeaponMenuItem = 2;
            const int EscapeMenuItem = 3;

            bool isWorking = true;

            Weapon weapon = CreateWeapon();
            Weapon enemyWeapon = _weaponCreator.CreateRandomWeapon();
            Enemy enemy = CreateEnemy(enemyWeapon);
            Console.Clear();
            Character hero = CreateCharacter(weapon);

            while (isWorking)
            {
                _gameView.DisplayActionsMenu();
                int userActionChoice = _gameView.GetUserChoice();
                Console.Clear();

                switch (userActionChoice)
                {
                    case AttackMenuItem:
                        AttackMenuHandler(hero, enemy);
                        break;

                    case ChangeWeaponMenuItem:
                        ChangeWeapon(hero);
                        break;

                    case EscapeMenuItem:
                        isWorking = false;
                        _gameView.DisplayEscapeMessage();
                        break;

                    default:
                        _gameView.DisplayIncorrectChoiceMessage();
                        break;
                }

                if (enemy.IsDead())
                {
                    _gameView.DisplayWinMessage();
                    isWorking = false;
                }
                else if (hero.IsDead())
                {
                    _gameView.DisplayGameOverMessage();
                    isWorking = false;
                }
            }
        }

        private void AttackMenuHandler(Character hero, Enemy enemy)
        {
            if (hero.IsDead() == false)
            {
                Console.WriteLine("=== ХОД ГЕРОЯ ===");
                hero.Attack(enemy);

                if (enemy.IsDead() == false)
                {
                    Console.WriteLine("\n=== ХОД ВРАГА ===");
                    enemy.PerformAction(hero);
                }
            }
            
            Console.WriteLine("\n" + new string('=', 30));
        }

        private Weapon CreateWeapon()
        {
            _gameView.DisplayMenu();
            int userChoice = _gameView.GetUserChoice();
            return _weaponCreator.Create(userChoice);
        }

        private void ChangeWeapon(Character character)
        {
            Weapon newWeapon = CreateWeapon();
            character.ChangeWeapon(newWeapon);
        }

        private Character CreateCharacter(Weapon weapon)
        {
            _gameView.DisplayCharacterCreatedMessage();
            return new Character(weapon);
        }

        private Enemy CreateEnemy(Weapon weapon)
        {
            _gameView.DisplayEnemyCreatedMessage();
            return new Enemy(weapon);
        }
    }
}