using System;

namespace AutonomousVehicleSimulation 
{
    /// <summary>
    /// Provides the current system time for vehicle operations.
    /// </summary>
    public class SystemTimeProvider : Vehicle.ITimeProvider 
    {
        /// <summary>
        /// Gets the current system time.
        /// </summary>
        public DateTime Now => DateTime.Now;
    }
}