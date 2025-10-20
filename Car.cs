using System;
using System.Collections.Generic;
using System.Linq;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Represents a car with standard navigation and efficiency features.
    /// </summary>
    public class Car : Vehicle
    {
        /// <summary>
        /// Gets the maximum speed for a car.
        /// </summary>
        protected override double MaxSpeed => 180;

        /// <summary>
        /// Gets the type of the vehicle.
        /// </summary>
        protected override string VehicleType => "Car";

        /// <summary>
        /// Initializes a new instance of the <see cref="Car"/> class.
        /// </summary>
        /// <param name="initialFuelLevel">Initial fuel level.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="timeProvider">Time provider instance.</param>
        public Car(double initialFuelLevel, ILogger logger, ITimeProvider timeProvider)
            : base(initialFuelLevel, logger, timeProvider) { }

        /// <summary>
        /// Navigates the car to the specified destination.
        /// Reduces fuel based on efficiency.
        /// </summary>
        /// <param name="destination">Destination to navigate to.</param>
        /// <returns>Status message about navigation or error.</returns>
        public override string NavigateRoute(string destination)
        {
            try
            {
                ValidateNavigationPreconditions(destination);
                FuelLevel -= 0.5; // Efficient fuel consumption
                return $"Car navigating to {destination} at {Speed} km/h, fuel: {FuelLevel:F1}%, optimized for efficiency.";
            }
            catch (Exception ex)
            {
                return $"Car navigation error: {ex.Message}";
            }
        }
    }
}