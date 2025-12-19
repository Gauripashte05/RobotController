using System.Collections.Generic;
using System.Linq;
using RobotController.Interfaces;
using RobotController.Models;

namespace RobotController.Core
{
    public class RobotControllerCore
    {
        private IRobot _robot;
        private Grid _grid;
        private List<Position> _path = new();

        public RobotControllerCore(IRobot robot, Grid grid)
        {
            _robot = robot;
            _grid = grid;
            _path.Add(robot.State.Position);
        }

        public void ExecuteCommands(string commands)
        {
            foreach (var command in commands.ToUpper())
            {
                switch (command)
                {
                    case 'L':
                        _robot.TurnLeft();
                        break;
                    case 'R':
                        _robot.TurnRight();
                        break;
                    case 'F':
                        if (_robot.MoveForward(_grid))
                        {
                            _path.Add(_robot.State.Position);
                        }
                        break;
                }
            }
        }

        public string GetResult()
        {
            var finalState = _robot.State;
            var pathStr = string.Join(" -> ", _path.Select(p => $"({p.X},{p.Y})"));
            return $"Final Position: ({finalState.Position.X},{finalState.Position.Y})\n" +
                   $"Final Direction: {finalState.Direction}\n" +
                   $"Path Traversed: {pathStr}";
        }

        public List<Position> GetPath() => _path;
    }
}