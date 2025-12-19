using System;
using System.Collections.Generic;
using System.Linq;
using RobotController.Interfaces;
using RobotController.Models;
using RobotController.Core;
using RobotController.ObstacleHandlers;

namespace RobotController.Robots
{
    public class StandardRobot : IRobot
    {
        private RobotState _state;
        private List<IObstacleHandler> _obstacleHandlers;

        public RobotState State => _state;

        public StandardRobot(Position startPosition, Direction startDirection)
        {
            _state = new RobotState(startPosition, startDirection);
            _obstacleHandlers = new List<IObstacleHandler>
            {
                new RockHandler(),
                new HoleHandler(),
                new SpinnerHandler()
            };
        }

        public void TurnLeft()
        {
            _state = _state with { Direction = (Direction)(((int)_state.Direction + 3) % 4) };
        }

        public void TurnRight()
        {
            _state = _state with { Direction = (Direction)(((int)_state.Direction + 1) % 4) };
        }

        public bool MoveForward(Grid grid)
        {
            var newPosition = GetNextPosition(_state.Position, _state.Direction);

            if (!grid.IsValidPosition(newPosition))
                return false;

            var obstacle = grid.GetObstacle(newPosition);

            if (obstacle?.Type == ObstacleType.Rock)
                return false;

            _state = _state with { Position = newPosition };

            if (obstacle != null && obstacle.Type != ObstacleType.None)
            {
                var handler = _obstacleHandlers.FirstOrDefault(h => h.CanHandle(obstacle.Type));
                if (handler != null)
                {
                    _state = handler.HandleObstacle(_state, obstacle);
                }
            }

            return true;
        }

        private Position GetNextPosition(Position current, Direction direction)
        {
            return direction switch
            {
                Direction.North => current with { Y = current.Y + 1 },
                Direction.East => current with { X = current.X + 1 },
                Direction.South => current with { Y = current.Y - 1 },
                Direction.West => current with { X = current.X - 1 },
                _ => current
            };
        }
    }
}