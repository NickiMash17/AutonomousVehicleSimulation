using System;

namespace AutonomousVehicleSimulation
{
    /// <summary>
    /// Abstract base class representing a generic autonomous vehicle.
    /// Provides common properties and methods for all vehicle types.
    /// </summary>
    public abstract class Vehicle
    {
        private double _speed;
        private double _fuelLevel;
        protected readonly ILogger _logger;

        /// <summary>
        /// Interface for logging vehicle events.
        /// </summary>
        public interface ILogger
        {
            /// <summary>
            /// Logs a message.
            /// </summary>
            /// <param name="message">The message to log.</param>
            void Log(string message);
        }

        /// <summary>
        /// Interface for providing current time.
        /// </summary>
        public interface ITimeProvider
        {
            /// <summary>
            /// Gets the current time.
            /// </summary>
            DateTime Now { get; }
        }

        /// <summary>
        /// Gets or sets the current speed of the vehicle (km/h).
        /// Throws if set outside allowed range.
        /// </summary>
        public double Speed
        {
            get => _speed;
            set
            {
                if (value < 0 || value > MaxSpeed)
                    throw new ArgumentOutOfRangeException(nameof(value), $"Speed must be between 0 and {MaxSpeed} km/h.");
                _speed = value;
                _logger.Log($"Speed set to {value} km/h for {VehicleType} at {TimeProvider.Now}.");
            }
        }

        /// <summary>
        /// Gets or sets the current fuel level of the vehicle (%).
        /// Throws if set outside allowed range.
        /// </summary>
        public double FuelLevel
        {
            get => _fuelLevel;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "Fuel level must be between 0 and 100%.");
                _fuelLevel = value;
                _logger.Log($"Fuel level set to {value}% for {VehicleType} at {TimeProvider.Now}.");
            }
        }

        /// <summary>
        /// Gets the maximum speed allowed for this vehicle type.
        /// </summary>
        protected abstract double MaxSpeed { get; }

        /// <summary>
        /// Gets the type of the vehicle as a string.
        /// </summary>
        protected abstract string VehicleType { get; }

        /// <summary>
        /// Gets the minimum safe fuel level required for navigation.
        /// </summary>
        protected virtual double MinimumSafeFuelLevel => 10;

        /// <summary>
        /// Gets the time provider for logging and time-based operations.
        /// </summary>
        protected ITimeProvider TimeProvider { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Vehicle"/> class.
        /// </summary>
        /// <param name="initialFuelLevel">Initial fuel level.</param>
        /// <param name="logger">Logger instance.</param>
        /// <param name="timeProvider">Time provider instance.</param>
        protected Vehicle(double initialFuelLevel, ILogger logger, ITimeProvider timeProvider)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            TimeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
            FuelLevel = initialFuelLevel;
            Speed = 0;
        }

        /// <summary>
        /// Validates navigation preconditions such as destination, fuel, and speed.
        /// Throws exceptions if any condition is not met.
        /// </summary>
        /// <param name="destination">Destination to validate.</param>
        protected virtual void ValidateNavigationPreconditions(string destination)
        {
            if (string.IsNullOrEmpty(destination))
                throw new ArgumentException("Destination cannot be empty or null.");
            if (FuelLevel < MinimumSafeFuelLevel)
                throw new InvalidOperationException($"Insufficient fuel (<{MinimumSafeFuelLevel}%) for navigation.");
            if (Speed < 10)
                throw new InvalidOperationException("Speed too low (<10 km/h) for safe navigation.");
        }

        /// <summary>
        /// Navigates the vehicle to the specified destination.
        /// Must be implemented by derived classes.
        /// </summary>
        /// <param name="destination">Destination to navigate to.</param>
        /// <returns>Status message about navigation.</returns>
        public abstract string NavigateRoute(string destination);
    }
}