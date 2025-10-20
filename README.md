# 🚗 Autonomous Vehicle Simulation System

> A console-based simulation demonstrating object-oriented design principles and safety-critical system architecture inspired by ISO 26262 standards.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

---

## 📋 Table of Contents

- [Overview](#-overview)
- [Key Features](#-key-features)
- [Technical Highlights](#-technical-highlights)
- [Getting Started](#-getting-started)
- [Project Structure](#-project-structure)
- [Usage Examples](#-usage-examples)
- [Design Patterns](#-design-patterns)
- [Future Roadmap](#-future-roadmap)
- [Contributing](#-contributing)
- [Author](#-author)

---

## 🎯 Overview

This project simulates an autonomous vehicle system with multiple vehicle types, each implementing unique behaviors and safety constraints. Built as part of a Software Engineering assessment, it showcases practical application of design patterns, SOLID principles, and safety-critical system design.

### Why This Project?

- **Academic Excellence**: Demonstrates mastery of OOP concepts and architectural patterns
- **Industry Standards**: Applies ISO 26262 safety principles to software design
- **Real-World Skills**: Shows problem-solving abilities relevant to automotive software engineering

---

## ✨ Key Features

### 🚘 Vehicle Types

| Vehicle | Speed Range | Special Features |
|---------|-------------|------------------|
| **🚗 Car** | 0–180 km/h | Standard acceleration and handling |
| **🚚 Truck** | 0–120 km/h | Cargo capacity management, reduced acceleration |
| **🚌 Bus** | 0–100 km/h | Passenger load affects performance metrics |
| **🚓 Emergency Vehicle** | 0–200 km/h | Emergency override mode, priority handling |

### 🛡️ Safety-Critical Features

- **Input Validation**: Comprehensive speed and fuel level checks
- **Error Handling**: Graceful exception management for edge cases
- **Safety Constraints**: Emergency vehicle operation monitoring (triggers error if <10 km/h without emergency mode)
- **State Management**: Prevents invalid state transitions

### 🏗️ Architecture Highlights

- **Dependency Injection**: Uses interfaces (`ILogger`, `ITimeProvider`) for testability
- **Design Patterns**: Template Method and Strategy patterns
- **SOLID Principles**: Clean separation of concerns and single responsibility
- **Extensibility**: Easy to add new vehicle types or behaviors

---

## 🔧 Technical Highlights

```
💡 Object-Oriented Design
   ├── Inheritance hierarchy for vehicle types
   ├── Polymorphic behavior implementation
   └── Encapsulation of vehicle-specific logic

🎨 Design Patterns
   ├── Template Method: Shared vehicle behavior
   ├── Strategy Pattern: Flexible validation logic
   └── Dependency Injection: Testable architecture

🧪 Quality Assurance
   ├── Automated test scenarios
   ├── Edge case validation
   └── Console-based verification
```

---

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) or higher
- A code editor (VS Code, Visual Studio, or Rider)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/NickiMash17/autonomous-vehicle-simulation.git
   cd autonomous-vehicle-simulation
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Run the simulation**
   ```bash
   dotnet run
   ```

---

## 📁 Project Structure

```
autonomous-vehicle-simulation/
│
├── Program.cs                      # Application entry point
│
├── Models/                         # Vehicle domain models
│   ├── Vehicle.cs                  # Abstract base class
│   ├── Car.cs                      # Standard car implementation
│   ├── Truck.cs                    # Truck with cargo management
│   ├── Bus.cs                      # Bus with passenger handling
│   └── EmergencyVehicle.cs         # Emergency vehicle with override
│
├── Interfaces/                     # Abstraction layer
│   ├── ILogger.cs                  # Logging contract
│   └── ITimeProvider.cs            # Time simulation contract
│
├── Services/                       # Infrastructure services
│   ├── ConsoleLogger.cs            # Console output implementation
│   └── SimulationTimeProvider.cs   # Time control for testing
│
└── README.md                       # Project documentation
```

---

## 💻 Usage Examples

### Sample Output

```
╔════════════════════════════════════════════════╗
║   Autonomous Vehicle Simulation - Starting    ║
╚════════════════════════════════════════════════╝

[✓] Car initialized
    └── Speed: 120 km/h | Fuel: 75% | Status: Active

[✓] Truck initialized
    └── Speed: 80 km/h | Fuel: 80% | Cargo: 5000 kg

[✓] Bus initialized
    └── Speed: 60 km/h | Fuel: 90% | Passengers: 30

[✓] Emergency Vehicle initialized
    └── Speed: 160 km/h | Mode: EMERGENCY | Priority: HIGH

════════════════════════════════════════════════
Simulation Complete - All Systems Operational
════════════════════════════════════════════════
```

### Code Example

```csharp
// Initialize vehicles with dependency injection
ILogger logger = new ConsoleLogger();
ITimeProvider timeProvider = new SimulationTimeProvider();

var emergencyVehicle = new EmergencyVehicle(logger, timeProvider);
emergencyVehicle.ActivateEmergencyMode();
emergencyVehicle.SetSpeed(160);

// Simulation handles safety constraints automatically
```

---

## 🎨 Design Patterns

### Template Method Pattern
The abstract `Vehicle` class defines the skeleton of vehicle operations, allowing subclasses to override specific steps while maintaining consistent behavior.

### Strategy Pattern
Validation and logging strategies can be swapped at runtime, enabling flexible testing scenarios and different operational modes.

### Dependency Injection
Interfaces like `ILogger` and `ITimeProvider` allow for easy mocking and testing without tight coupling to concrete implementations.

---

## 🗺️ Future Roadmap

- [ ] **GUI Dashboard**: Build visual interface using WPF or .NET MAUI
- [ ] **Unit Testing**: Implement comprehensive test suite with xUnit
- [ ] **AI Integration**: Add autonomous decision-making algorithms
- [ ] **Telemetry System**: Log simulation data to database
- [ ] **Multi-threading**: Simulate concurrent vehicle operations
- [ ] **REST API**: Expose simulation controls via web API
- [ ] **Docker Support**: Containerize application for easy deployment

---

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request. For major changes, please open an issue first to discuss what you would like to change.

---

## 👩‍💻 Author

**Nicolette**  
Software Engineering Student | Full-Stack Developer | AI/ML Enthusiast

📍 South Africa  
🔗 [GitHub](https://github.com/NickiMash17) | [LinkedIn](https://linkedin.com/in/nicolette-mashaba/) | [Portfolio](https://nicolette-portfolio.surge.sh/)

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 🏷️ Keywords

`C#` `OOP` `.NET8` `Autonomous-Vehicles` `Software-Engineering` `ISO-26262` `Design-Patterns` `Safety-Critical-Systems` `Console-Application` `Academic-Project`

---

<div align="center">

**⭐ If you found this project helpful, please consider giving it a star!**

Made with ❤️ and ☕ by Nicolette

</div>