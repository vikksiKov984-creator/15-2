using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_2
{
    internal class Lamp
    {
        private bool _isOn;
        private int _level;

        public bool IsOn => _isOn;

        public Lamp()
        {
            _isOn = false;
            _level = 0;
        }

        public void TurnOn()
        {
            _isOn = true;
            _level = 100;
            Console.WriteLine("Лампа: включена (уровень 100%)");
        }

        public void TurnOff()
        {
            _isOn = false;
            _level = 0; 
            Console.WriteLine("Лампа: выключена");
        }

        public void SetLevel(int level)
        {
            _level = level < 0 ? 0 : level > 100 ? 100 : level;

            if (_isOn)
            {
                Console.WriteLine($"Лампа: уровень установлен на {_level}%");
            }
            else
            {
                Console.WriteLine($"Лампа: нельзя установить уровень (выключена)");
            }
        }

        public int GetLevel() => _level;
    }
}

