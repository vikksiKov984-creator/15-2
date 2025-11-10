using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _15_2
{
    internal interface IPowerControl
    {
        void  TurnOn();
        void TurnOff();
        bool IsOn { get; }
    }

   
    public interface ILevelControl
    {
        void SetLevel(int level);
        int GetLevel();
    }
}

