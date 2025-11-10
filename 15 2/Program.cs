using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Lamp lamp = new Lamp();
            Fan fan = new Fan();

            IPowerControl[] devices ={ Lamp, Fan } ;

            Console.WriteLine("=== Управление устройствами ===");

            foreach (var device in devices)
            {
                device.TurnOn();
            }

            if (lamp is ILevelControl levelDevice)
            {
                levelDevice.SetLevel(30);
            }

            foreach (var device in devices)
            {
                device.TurnOff();
            }

            Console.ReadLine();
        }
    }
}
