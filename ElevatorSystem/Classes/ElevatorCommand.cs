using ElevatorSystem.Interface;
using ElevatorSystem.Models;

namespace ElevatorSystem.Classes
{
    internal class ElevatorCommand : IElevatorCommands
    {
        private readonly Elevator _elevator;
        private readonly SortedSet<int> _stops; 

        public ElevatorCommand(Elevator elevator)
        {
            _elevator = elevator;
            _stops = new SortedSet<int>();
        }
        public void AddStop(int stop)
        {
            _stops.Add(stop);
        }

        public void Move()
        {
            if(_stops.Count == 0)
            {
                Console.WriteLine("No more stops left, idling Elevator now");
                _elevator.State = State.Idle;
                return;
            }

            int nextStop = _stops.FirstOrDefault();

            if(nextStop < _elevator.CurrentFloor)
            {
                _elevator.Direction = Direction.MovingDown;
            }
            else
            {
                _elevator.Direction = Direction.MovingUp;
            }

            _elevator.CurrentFloor = nextStop;
            _stops.Remove(nextStop);
            if(_stops.Count == 0)
            {
                _elevator.State = State.Idle;
            }
            return; 
        }
    }
}
