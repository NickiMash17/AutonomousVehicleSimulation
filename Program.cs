using System;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Entry point for the Autonomous Vehicle Simulation application.
    /// Demonstrates vehicle navigation and exception handling.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Main method to run the simulation.
        /// </summary>
        static void Main()
        {
            Console.WriteLine("=== Autonomous Vehicle Simulation ===");
            try
            {
                var logger = new ConsoleLogger();
                var timeProvider = new SystemTimeProvider();
                Vehicle[] fleet = {
                    new Car(45.5, logger, timeProvider) { Speed = 60 },
                    new Truck(82.0, 20, logger, timeProvider) { Speed = 50 },
                    new Bus(68.7, 50, logger, timeProvider) { Speed = 55 },
                    new EmergencyVehicle(90.0, true, logger, timeProvider) { Speed = 100 }
                };

                // Simulate navigation for each vehicle in the fleet
                foreach (var vehicle in fleet)
                {
                    Console.WriteLine(vehicle.NavigateRoute("Downtown"));
                }

                Console.WriteLine("\n=== Exception Handling Tests ===");
                // Test exception scenarios for each vehicle type
                try { new Car(30, logger, timeProvider) { Speed = 200 }.NavigateRoute("City"); }
                catch (ArgumentOutOfRangeException ex) { Console.WriteLine($"Error: {ex.Message}"); }
                try { new Truck(10, 20, logger, timeProvider) { Speed = 50 }.NavigateRoute("Warehouse"); }
                catch (InvalidOperationException ex) { Console.WriteLine($"Error: {ex.Message}"); }
                try { new Bus(50, 50, logger, timeProvider) { Speed = 55 }.NavigateRoute(""); }
                catch (ArgumentException ex) { Console.WriteLine($"Error: {ex.Message}"); }
                try { new EmergencyVehicle(20, true, logger, timeProvider) { Speed = 5 }.NavigateRoute("Hospital"); }
                catch (InvalidOperationException ex) { Console.WriteLine($"Error: {ex.Message}"); }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}