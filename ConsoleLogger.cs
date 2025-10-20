using System;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Logger implementation that writes messages to the console.
    /// </summary>
    public class ConsoleLogger : Vehicle.ILogger
    {
        /// <summary>
        /// Logs a message to the console.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void Log(string message) => Console.WriteLine($"LOG: {message}");
    }
}