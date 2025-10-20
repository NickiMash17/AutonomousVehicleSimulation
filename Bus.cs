using System;
using System.Collections.Generic;
using System.Linq;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Represents a bus with passenger management and navigation features.
    /// </summary>
    public class Bus : Vehicle
    {
        private int _passengerCount;

        /// <summary>
        /// Gets the maximum speed for a bus, adjusted by passenger count.
        /// </summary>
        protected override double MaxSpeed => Math.Max(100 - _passengerCount / 5, 60);

        /// <summary>
        /// Gets the type of the vehicle.
        /// </summary>
        protected override string VehicleType => "Bus";

        /// <summary>
        /// Gets the minimum safe fuel level for a bus.
        /// </summary>
        protected override double MinimumSafeFuelLevel => 20;

        /// <summary>
        /// Gets or sets the passenger count.
        /// Throws if set outside allowed range.
        /// </summary>
        public int PassengerCount
        {
            get => _passengerCount;
            set
            {
                if (value < 0 || value > 80)
                    throw new ArgumentOutOfRangeException(nameof(value), "Passenger count must be between 0 and 80.");
                _passengerCount = value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Bus"/> class.
        /// </summary>
        /// <param name="initialFuelLevel">Initial fuel level.</param>
        /// <param name="passengerCount">Initial passenger count.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="timeProvider">Time provider instance.</param>
        public Bus(double initialFuelLevel, int passengerCount, ILogger logger, ITimeProvider timeProvider)
            : base(initialFuelLevel, logger, timeProvider)
        {
            PassengerCount = passengerCount;
        }

        /// <summary>
        /// Navigates the bus to the specified destination.
        /// Reduces fuel based on passenger count.
        /// </summary>
        /// <param name="destination">Destination to navigate to.</param>
        /// <returns>Status message about navigation.</returns>
        /// <exception cref="ArgumentException">Thrown when navigation preconditions are not met.</exception>
        /// <exception cref="InvalidOperationException">Thrown when speed or fuel is insufficient.</exception>
        /// <exception cref="Exception">Thrown for unexpected errors.</exception>
        public override string NavigateRoute(string destination)
        {
            try
            {
                ValidateNavigationPreconditions(destination);
                FuelLevel -= 1.2; // Consumption based on load
                return $"Bus navigating to {destination} at {Speed} km/h, fuel: {FuelLevel:F1}%, passengers: {PassengerCount}.";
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