using RobotController.Interfaces;
using RobotController.Models;

namespace RobotController.ObstacleHandlers
{
    public class RockHandler : IObstacleHandler
    {
        public bool CanHandle(ObstacleType type) => type == ObstacleType.Rock;

        public RobotState HandleObstacle(RobotState state, Obstacle obstacle)
        {
            return state; // Can't move, return current state
        }
    }
}