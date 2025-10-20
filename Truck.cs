using System;
using System.Collections.Generic;
using System.Linq;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Represents a truck with cargo management and navigation features.
    /// </summary>
    public class Truck : Vehicle
    {
        private double _cargoWeight;

        /// <summary>
        /// Gets the maximum speed for a truck, adjusted by cargo weight.
        /// </summary>
        protected override double MaxSpeed => Math.Max(120 - _cargoWeight / 2, 80);

        /// <summary>
        /// Gets the type of the vehicle.
        /// </summary>
        protected override string VehicleType => "Truck";

        /// <summary>
        /// Gets the minimum safe fuel level for a truck.
        /// </summary>
        protected override double MinimumSafeFuelLevel => 15;

        /// <summary>
        /// Gets or sets the cargo weight in tonnes.
        /// Throws if set outside allowed range.
        /// </summary>
        public double CargoWeight
        {
            get => _cargoWeight;
            set
            {
                if (value < 0 || value > 40)
                    throw new ArgumentOutOfRangeException(nameof(value), "Cargo weight must be between 0 and 40 tonnes.");
                _cargoWeight = value;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Truck"/> class.
        /// </summary>
        /// <param name="initialFuelLevel">Initial fuel level.</param>
        /// <param name="cargoWeight">Initial cargo weight.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="timeProvider">Time provider instance.</param>
        public Truck(double initialFuelLevel, double cargoWeight, ILogger logger, ITimeProvider timeProvider)
            : base(initialFuelLevel, logger, timeProvider)
        {
            CargoWeight = cargoWeight;
        }

        /// <summary>
        /// Navigates the truck to the specified destination.
        /// Reduces fuel based on cargo weight.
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
                FuelLevel -= 1.5; // Higher consumption due to cargo
                return $"Truck navigating to {destination} at {Speed} km/h, fuel: {FuelLevel:F1}%, cargo: {CargoWeight}t.";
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