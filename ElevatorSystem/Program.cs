using ElevatorSystem.Classes;
using ElevatorSystem.Models;

namespace ElevatorSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Elevator> elevators = new List<Elevator>() {
                new Elevator(1, 0),
                new Elevator(2, 3),
            };

            ElevatorController elevatorController = new ElevatorController(elevators, new NearestElevator());

            elevatorController.RequestElevator(new Request { Id = 1 , Source = 1, Destination = 4});
        }
    }
}
