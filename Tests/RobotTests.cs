using System;
using RobotController.Core;
using RobotController.Models;
using RobotController.Robots;

namespace RobotController.Tests
{
    public class RobotTests
    {
        public static void RunAllTests()
        {
            int passed = 0, total = 0;

            // Test 1: Basic movement
            total++;
            var grid = new Grid(5, 5);
            var robot = new StandardRobot(new Position(0, 0), Direction.North);
            var controller = new RobotControllerCore(robot, grid);
            controller.ExecuteCommands("FRF");
            if (robot.State.Position == new Position(1, 1) && robot.State.Direction == Direction.East)
            {
                Console.WriteLine("? Test 1: Basic movement - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 1: Basic movement - FAILED");
            }

            // Test 2: Turning
            total++;
            robot = new StandardRobot(new Position(0, 0), Direction.North);
            robot.TurnRight();
            robot.TurnRight();
            if (robot.State.Direction == Direction.South)
            {
                Console.WriteLine("? Test 2: Turning - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 2: Turning - FAILED");
            }

            // Test 3: Rock obstacle
            total++;
            grid = new Grid(5, 5);
            grid.AddObstacle(new Position(0, 1), new Obstacle { Type = ObstacleType.Rock });
            robot = new StandardRobot(new Position(0, 0), Direction.North);
            controller = new RobotControllerCore(robot, grid);
            controller.ExecuteCommands("F");
            if (robot.State.Position == new Position(0, 0))
            {
                Console.WriteLine("? Test 3: Rock obstacle - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 3: Rock obstacle - FAILED");
            }

            // Test 4: Hole obstacle
            total++;
            grid = new Grid(5, 5);
            grid.AddObstacle(new Position(0, 1), new Obstacle
            {
                Type = ObstacleType.Hole,
                ConnectedTo = new Position(3, 3)
            });
            robot = new StandardRobot(new Position(0, 0), Direction.North);
            controller = new RobotControllerCore(robot, grid);
            controller.ExecuteCommands("F");
            if (robot.State.Position == new Position(3, 3))
            {
                Console.WriteLine("? Test 4: Hole obstacle - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 4: Hole obstacle - FAILED");
            }

            // Test 5: Spinner obstacle
            total++;
            grid = new Grid(5, 5);
            grid.AddObstacle(new Position(0, 1), new Obstacle
            {
                Type = ObstacleType.Spinner,
                RotationDegrees = 90
            });
            robot = new StandardRobot(new Position(0, 0), Direction.North);
            controller = new RobotControllerCore(robot, grid);
            controller.ExecuteCommands("F");
            if (robot.State.Direction == Direction.East)
            {
                Console.WriteLine("? Test 5: Spinner obstacle - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 5: Spinner obstacle - FAILED");
            }

            // Test 6: Left turn sequence
            total++;
            robot = new StandardRobot(new Position(0, 0), Direction.North);
            robot.TurnLeft();
            robot.TurnLeft();
            if (robot.State.Direction == Direction.South)
            {
                Console.WriteLine("? Test 6: Left turn sequence - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 6: Left turn sequence - FAILED");
            }

            // Test 7: Grid boundary
            total++;
            grid = new Grid(3, 3);
            robot = new StandardRobot(new Position(2, 2), Direction.North);
            controller = new RobotControllerCore(robot, grid);
            controller.ExecuteCommands("F");
            if (robot.State.Position == new Position(2, 2))
            {
                Console.WriteLine("? Test 7: Grid boundary - PASSED");
                passed++;
            }
            else
            {
                Console.WriteLine("? Test 7: Grid boundary - FAILED");
            }

            Console.WriteLine($"\n? Tests Passed: {passed}/{total}");
        }
    }
}