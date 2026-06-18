using ElevatorSystem.Interface;
using ElevatorSystem.Models;

namespace ElevatorSystem.Classes
{
    internal class NearestElevator : IElevatorSelection
    {
        public Elevator GetElevator(List<Elevator> elevators, Request request)
        {
            var elevator = elevators.Where(x => x.State != State.Maintenance).OrderBy(x =>
                Math.Abs(
                    x.CurrentFloor -
                    request.Source))
            .FirstOrDefault();
            return elevator; 
        }
    }
}
