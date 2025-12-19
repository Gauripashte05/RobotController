using RobotController.Interfaces;
using RobotController.Models;

namespace RobotController.ObstacleHandlers
{
    public class SpinnerHandler : IObstacleHandler
    {
        public bool CanHandle(ObstacleType type) => type == ObstacleType.Spinner;

        public RobotState HandleObstacle(RobotState state, Obstacle obstacle)
        {
            var rotations = (obstacle.RotationDegrees / 90) % 4;
            var newDirection = (Direction)(((int)state.Direction + rotations) % 4);
            return new RobotState(state.Position, newDirection);
        }
    }
}