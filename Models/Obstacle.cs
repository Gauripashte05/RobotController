using System;

namespace RobotController.Models
{
    public class Obstacle
    {
        public ObstacleType Type { get; set; }
        public Position? ConnectedTo { get; set; }
        public int RotationDegrees { get; set; }
    }
}