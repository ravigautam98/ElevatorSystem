using ElevatorSystem.Interface;
using ElevatorSystem.Models;

namespace ElevatorSystem.Classes
{
    internal class ElevatorController
    {
        private readonly List<Elevator> _elevators;
        private readonly IElevatorSelection _elevatorSelection;
        public ElevatorController(List<Elevator> elevators, IElevatorSelection elevatorSelection)
        {
            _elevators = elevators;
            _elevatorSelection = elevatorSelection;
        }

        public void RequestElevator(Request request)
        {
            var elevator = _elevatorSelection.GetElevator(_elevators, request);

            if(elevator == null)
            {
                Console.WriteLine("No Elevator Avilable");
                return;
            }

            ElevatorCommand elevatorCommand = new ElevatorCommand(elevator);
            elevatorCommand.AddStop(request.Source);
            elevatorCommand.AddStop(request.Destination);
            Console.WriteLine($"Elevator current floor - {elevator.CurrentFloor}");
            elevatorCommand.Move();
            Console.WriteLine($"Elevator current floor - {elevator.CurrentFloor}");
            elevatorCommand.Move();
            Console.WriteLine($"Elevator current floor - {elevator.CurrentFloor}");
        }

        
    }
}
