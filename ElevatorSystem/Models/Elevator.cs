using System;
using System.Collections.Generic;
using System.Text;

namespace ElevatorSystem.Models
{
    public enum State
    {
        Idle,
        MovingUp, 
        MovingDown,
        Maintenance
    }

    public enum Direction
    {
        MovingUp,
        MovingDown,
    }

    internal class Elevator
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CurrentFloor { get; set; }

        public Direction Direction { get; set; }

        public State State { get; set; }

        public Elevator(int id, int currentFloor)
        {
            Id = id;
            CurrentFloor = currentFloor;
            State = State.Idle;
        }
    }
}
