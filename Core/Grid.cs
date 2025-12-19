using System.Collections.Generic;
using RobotController.Models;

namespace RobotController.Core
{
    public class Grid
    {
        public int Width { get; }
        public int Height { get; }
        private Dictionary<Position, Obstacle> _obstacles = new();

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public void AddObstacle(Position position, Obstacle obstacle)
        {
            _obstacles[position] = obstacle;
        }

        public Obstacle? GetObstacle(Position position)
        {
            return _obstacles.TryGetValue(position, out var obstacle) ? obstacle : null;
        }

        public bool IsValidPosition(Position position)
        {
            return position.X >= 0 && position.X < Width &&
                   position.Y >= 0 && position.Y < Height;
        }
    }
}