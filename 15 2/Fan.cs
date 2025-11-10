using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_2
{
    internal class Fan
    {
        private bool _isOn;

        public bool IsOn => _isOn;

        public Fan()
        {
            _isOn = false;
        }

        public void TurnOn()
        {
            _isOn = true;
            Console.WriteLine("Вентилятор: включён");
        }

        public void TurnOff()
        {
            _isOn = false;
            Console.WriteLine("Вентилятор: выключен");
        }
    }
}

