using RobotController.Models;
using RobotController.Core;

namespace RobotController.Interfaces
{
    public interface IRobot
    {
        RobotState State { get; }
        void TurnLeft();
        void TurnRight();
        bool MoveForward(Grid grid);
    }
}