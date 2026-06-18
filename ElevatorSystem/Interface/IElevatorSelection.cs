using ElevatorSystem.Models;

namespace ElevatorSystem.Interface
{
    internal interface IElevatorSelection
    {
        Elevator GetElevator(List<Elevator> elevators, Request request);
    }
}
