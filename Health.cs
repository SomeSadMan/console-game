using System;

namespace Weapons
{
    public class Health
    {
        private readonly int _minValue;
        private readonly int _maxValue;

        private int _value;
        private bool _isDead;

        public Health(int value)
        {
            _isDead = false;
            _minValue = 0;
            _maxValue = 100;

            if (_value < _minValue || _value > _maxValue)
            {
                _value = _maxValue;
            }

            _value = value;
        }

        public bool TryTakeDamage(int damage)
        {
            int minDamage = 0;

            if (damage >= minDamage)
            {
                _value = Math.Max(_minValue, _value - damage);
                UpdateLifeStatus();
                return true;
            }

            return false;
        }

        private void UpdateLifeStatus()
        {
            if (_value == _minValue && _isDead == false)
            {
                _isDead = true;
            }
        }

        public int GetValue()
        {
            return _value;
        }

        public int GetMinValue()
        {
            return _minValue;
        }
        
        public bool GetDeathStatus()
        {
            return _isDead;
        }
    }
}