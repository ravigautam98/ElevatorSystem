using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorSystem.Interface
{
    internal interface IElevatorCommands
    {
        void AddStop(int  stop);

        void Move();
    }
}
