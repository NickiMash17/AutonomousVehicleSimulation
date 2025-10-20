using System;
using System.Collections.Generic;
using System.Linq;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Represents an emergency vehicle with special navigation and speed capabilities.
    /// </summary>
    public class EmergencyVehicle : Vehicle
    {
        /// <summary>
        /// Indicates whether the vehicle is currently in emergency mode.
        /// </summary>
        private bool _isEmergencyMode;

        /// <summary>
        /// Gets the maximum speed of the vehicle, which is higher in emergency mode.
        /// </summary>
        protected override double MaxSpeed => _isEmergencyMode ? 200 : 160;

        /// <summary>
        /// Gets the type of the vehicle.
        /// </summary>
        protected override string VehicleType => "Emergency Vehicle";

        /// <summary>
        /// Gets the minimum safe fuel level required for operation.
        /// </summary>
        protected override double MinimumSafeFuelLevel => 25;

        /// <summary>
        /// Gets or sets the emergency mode status.
        /// Logs the change in emergency mode status.
        /// </summary>
        public bool IsEmergencyMode
        {
            get => _isEmergencyMode;
            set
            {
                _isEmergencyMode = value;
                // Log the change in emergency mode status with timestamp.
                _logger.Log($"Emergency mode set to {value} for {VehicleType} at {TimeProvider.Now}.");
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmergencyVehicle"/> class.
        /// </summary>
        /// <param name="initialFuelLevel">Initial fuel level of the vehicle.</param>
        /// <param name="isEmergencyMode">Indicates if the vehicle starts in emergency mode.</param>
        /// <param name="logger">Logger for recording events.</param>
        /// <param name="timeProvider">Provider for current time.</param>
        public EmergencyVehicle(double initialFuelLevel, bool isEmergencyMode, ILogger logger, ITimeProvider timeProvider)
            : base(initialFuelLevel, logger, timeProvider)
        {
            IsEmergencyMode = isEmergencyMode;
        }

        /// <summary>
        /// Navigates the vehicle to the specified destination.
        /// Adjusts fuel consumption based on emergency mode.
        /// </summary>
        /// <param name="destination">Destination to navigate to.</param>
        /// <returns>Status message about navigation.</returns>
        /// <exception cref="ArgumentException">Thrown when navigation preconditions are not met.</exception>
        /// <exception cref="InvalidOperationException">Thrown when speed is too low for safe navigation.</exception>
        /// <exception cref="Exception">Thrown for unexpected errors.</exception>
        public override string NavigateRoute(string destination)
        {
            try
            {
                // Ensure the vehicle is moving at a safe speed.
                if (Speed < 10)
                {
                    throw new InvalidOperationException("Speed too low (<10 km/h) for safe navigation.");
                }
                // Validate navigation preconditions (e.g., fuel, destination).
                ValidateNavigationPreconditions(destination);

                // Adjust fuel consumption based on emergency mode.
                FuelLevel -= _isEmergencyMode ? 2.0 : 1.0;

                return $"{VehicleType} navigating to {destination} at {Speed} km/h, fuel: {FuelLevel:F1}%, emergency: {IsEmergencyMode}.";
            }
            catch (ArgumentException ex)
            {
                _logger.Log($"Navigation failed: {ex.Message}");
                throw;
            }
            catch (InvalidOperationException ex)
            {
                _logger.Log($"Navigation failed: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                _logger.Log($"Unexpected error: {ex.Message}");
                throw;
            }
        }
    }
}