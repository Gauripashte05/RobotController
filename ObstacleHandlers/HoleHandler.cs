using RobotController.Interfaces;
using RobotController.Models;

namespace RobotController.ObstacleHandlers
{
    public class HoleHandler : IObstacleHandler
    {
        public bool CanHandle(ObstacleType type) => type == ObstacleType.Hole;

        public RobotState HandleObstacle(RobotState state, Obstacle obstacle)
        {
            return new RobotState(obstacle.ConnectedTo ?? state.Position, state.Direction);
        }
    }
}