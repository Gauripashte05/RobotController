using System;
using RobotController.Core;
using RobotController.Models;
using RobotController.Robots;
using RobotController.Tests;

namespace RobotController
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== Robot Controller Demo ===\n");

            // Create a 5x5 grid
            var grid = new Grid(5, 5);

            // Add obstacles
            grid.AddObstacle(new Position(2, 2), new Obstacle { Type = ObstacleType.Rock });
            grid.AddObstacle(new Position(3, 3), new Obstacle
            {
                Type = ObstacleType.Hole,
                ConnectedTo = new Position(1, 1)
            });
            grid.AddObstacle(new Position(4, 1), new Obstacle
            {
                Type = ObstacleType.Spinner,
                RotationDegrees = 90
            });

            // Create robot starting at (0,0) facing North
            var robot = new StandardRobot(new Position(0, 0), Direction.North);
            var controller = new RobotControllerCore(robot, grid);

            // Execute commands
            string commands = "FFRFFRFLF";
            Console.WriteLine($"Executing commands: {commands}\n");
            controller.ExecuteCommands(commands);

            // Display results
            Console.WriteLine(controller.GetResult());

            Console.WriteLine("\n=== Test with Obstacles ===\n");

            // Test 2: Hit a rock
            var robot2 = new StandardRobot(new Position(2, 1), Direction.North);
            var controller2 = new RobotControllerCore(robot2, grid);
            controller2.ExecuteCommands("F"); // Try to move into rock at (2,2)
            Console.WriteLine("Test: Moving into Rock");
            Console.WriteLine(controller2.GetResult());

            Console.WriteLine("\n=== Running Unit Tests ===\n");
            RobotTests.RunAllTests();

            Console.WriteLine("\n=== Demo Complete ===");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}