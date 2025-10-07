# ♔ ThinKing Platform

**Think. Move. Rule.**  
A distributed, high-performance, and cross-platform Chess Engine built with modern .NET, gRPC, and Clean Architecture.

---

## 🧠 Overview

**ThinKing** (a blend of “Think” and “King”) is a **real-time chess engine and multi-client platform** designed for
intelligent gameplay, distributed communication, and seamless interoperability.

---

## Objectives

- **Clean Architecture** – Domain-driven design with clear separation of concerns.
- **High Performance** – Low-latency move transmission using **gRPC streaming**.
- **Engine-Centric** – Extensible engine core supporting **UCI/XBoard** adapters or AI integration.
- **Cross-Platform Clients** – Console and Web-based interfaces for play anywhere.
- **Distributed Ready** – Scalable for multiplayer matchmaking and real-time analysis.

---

## 🏗️ Architecture Overview

The ThinKing Platform follows **Clean Architecture** principles with clear separation between layers:

### 🖥️ Client Layer
- **ThinKing.Clients.MonoKing** - Console-based chess client with rich terminal UI
- **ThinKing.Ascendants.Bridge** - Shared chess domain models and communication layer

### 🌐 Server Layer
- **Domain Layer** - Core chess business logic and entities
- **Application Layer** - Use cases, commands, queries, and handlers (CQRS)
- **Infrastructure Layer** - Data access, repositories, and external services
- **Presentation Layer** - gRPC services and REST API controllers

```
    .
    ├───clients/                          # 🖥️ Client Applications
    │   ├───src/
    │   │   ├───ThinKing.Ascendants.Bridge/    # Shared chess domain models
    │   │   │   ├───Models/                    # Chess entities and value objects
    │   │   │   │   ├───Entities/              # Game, Board, Player, Piece
    │   │   │   │   ├───Enums/                 # PieceType, PlayerColor, GameStatus
    │   │   │   │   └───ValueObjects/          # Position, Move
    │   │   │   └───Exceptions/                # Chess-specific exceptions
    │   │   └───ThinKing.Clients.MonoKing/     # 🎮 Console Chess Client
    │   │       ├───Infrastructure/            # DI container and configuration
    │   │       ├───Services/                  # Business logic and game state
    │   │       ├───UI/                        # Terminal UI components
    │   │       │   ├───Components/            # Board, game info, input handlers
    │   │       │   └───Services/              # Console service abstractions
    │   │       └───Program.cs                 # Application entry point
    │   └───tests/
    └───server/                           # 🌐 Server Infrastructure
        ├───src/
        │   ├───Applications/             # 📋 Application Layer (CQRS)
        │   │   └───ThinKing.Sovereign.Application/
        │   │       ├───Commands/              # Command handlers
        │   │       ├───Queries/               # Query handlers
        │   │       ├───Handlers/              # Business logic handlers
        │   │       └───Interfaces/            # Service contracts
        │   ├───Domains/                  # 🎯 Domain Layer (Core Business Logic)
        │   │   └───ThinKing.Sovereign.Domain/
        │   │       ├───Entities/              # Domain entities
        │   │       ├───ValueObjects/          # Immutable value objects
        │   │       ├───Repositories/          # Repository interfaces
        │   │       └───Exceptions/            # Domain exceptions
        │   ├───Infrastructures/          # 🔧 Infrastructure Layer
        │   │   └───ThinKing.Sovereign.Infrastructure/
        │   │       ├───DataAccess/            # Entity Framework, migrations
        │   │       ├───Repositories/          # Repository implementations
        │   │       └───QueryServices/         # Query service implementations
        │   └───Presentations/            # 🌍 Presentation Layer
        │       ├───ThinKing.Sovereign.Presentation.Api/     # REST API
        │       └───ThinKing.Sovereign.Presentation.Grpc/    # gRPC Services
        └───tests/
```

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- Windows Terminal (recommended for best console experience)

### Quick Start - MonoKing Console Client

```bash
# Clone the repository
git clone <repository-url>
cd ThinKing

# Run the console chess client
cd clients/src/ThinKing.Clients.MonoKing
dotnet run
```

The MonoKing client provides:
- ♔ **Rich Terminal UI** with Unicode chess pieces
- 🎮 **Interactive Gameplay** with UCI move notation
- 📊 **Real-time Game State** tracking
- 🎯 **Multiple Mock Scenarios** for testing
- 🎨 **Beautiful Board Rendering** with Spectre.Console

### Building the Full Solution

```bash
# Build entire solution
dotnet build ThinKing.sln

# Run tests
dotnet test

# Run specific project
dotnet run --project clients/src/ThinKing.Clients.MonoKing
```

## 🎮 MonoKing Console Client Features

The **MonoKing** console client showcases the platform's capabilities:

### ✨ Key Features
- **Beautiful Chess Board** - Unicode pieces with proper coordinates
- **Player Management** - Connection status and player information
- **Move Tracking** - Full move history with UCI notation
- **Captured Pieces** - Real-time capture tracking with point values
- **Game Scenarios** - Multiple mock game states for testing
- **Interactive Menus** - Easy navigation and command selection

### 🎯 Supported Scenarios
- **Full Board** - Complete chess game display
- **Player 1 Connected** - Waiting for second player
- **2 Players Connected** - Both players ready to play
- **Pieces Captured** - Active game with captured pieces
- **Moving Pieces Tracking** - Real-time move visualization

For detailed usage instructions, see [MonoKing Client README](clients/src/ThinKing.Clients.MonoKing/README.md).

## 🛠️ Development Roadmap

### ✅ Completed
- [x] Chess domain models and value objects
- [x] Console UI infrastructure with dependency injection
- [x] Beautiful terminal chess board rendering
- [x] Game state management and mock data scenarios
- [x] Interactive UI components and input handling

### 🚧 In Progress
- [ ] gRPC client-server communication
- [ ] Real multiplayer game support
- [ ] Move validation and legal move checking

### 🔮 Planned
- [ ] Web-based client interface
- [ ] Chess engine integration (UCI protocol)
- [ ] Tournament and matchmaking system
- [ ] Real-time game analysis
- [ ] Mobile client applications

## License

Apache-2.0 License © 2025 Que Nguyen & Contributors
Feel free to fork, extend, and innovate responsibly.

## Acknowledgements

- [Stockfish](https://stockfishchess.org/) – Open source chess engine inspiration
- [gRPC for .NET](https://grpc.io/docs/languages/csharp/)
- Clean Architecture principles by Robert C. Martin
