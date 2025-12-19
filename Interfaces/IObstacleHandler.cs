using RobotController.Models;

namespace RobotController.Interfaces
{
    public interface IObstacleHandler
    {
        bool CanHandle(ObstacleType type);
        RobotState HandleObstacle(RobotState state, Obstacle obstacle);
    }
}