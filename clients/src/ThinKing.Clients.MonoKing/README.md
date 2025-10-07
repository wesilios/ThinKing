# ♔ ThinKing Clients MonoKing

**MonoKing** is a console-based chess client built with .NET 8, Spectre.Console, and Clean Architecture principles. It provides a rich terminal UI for playing chess with beautiful Unicode pieces, real-time game state management, and comprehensive move tracking.

## 🎯 Features

- **Rich Console UI** - Beautiful chess board rendering with Unicode pieces and colors
- **Real-time Game State** - Live tracking of player connections, moves, and captured pieces
- **Multiple Scenarios** - Support for different game states and mock data scenarios
- **Clean Architecture** - Dependency injection, logging, and modular design
- **UCI Move Notation** - Standard chess move input and display
- **Interactive Menus** - Easy-to-use command selection and navigation

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 SDK
- Windows Terminal or compatible console (for best Unicode support)

### Running the Application

```bash
# From the project directory
cd clients/src/ThinKing.Clients.MonoKing
dotnet run
```

### Configuration

Edit `appsettings.json` to customize the client:

```json
{
  "ChessClient": {
    "ServerEndpoint": "https://localhost:5001",
    "PlayerName": "Your Name",
    "PreferredColor": "Auto",
    "DebugMode": false,
    "RefreshIntervalMs": 1000,
    "ConnectionTimeoutSeconds": 30
  }
}
```

## 🎮 Usage

### Main Menu Options

1. **Play Move** - Enter UCI notation moves (e.g., e2e4, d7d8q)
2. **Show Game Info** - Display detailed game status and player information
3. **Show Captured Pieces** - View captured pieces and point values
4. **Refresh Board** - Manually refresh the board display
5. **Change Scenario** - Switch between different mock game scenarios
6. **Quit** - Exit the application

### Mock Game Scenarios

- **StartingPosition** - Standard chess starting position
- **OnePlayerConnected** - Single player waiting for opponent
- **TwoPlayersConnected** - Both players connected and ready
- **MidGameWithCaptures** - Active game with captured pieces
- **EndGamePosition** - Simple king and pawn endgame

## 🏗️ Architecture

### Project Structure

```
ThinKing.Clients.MonoKing/
├── Infrastructure/           # DI container and configuration
├── Services/                # Business logic and game state
│   ├── Abstractions/        # Service interfaces
│   ├── ChessApplication.cs  # Main application orchestrator
│   ├── GameStateService.cs  # Game state management
│   └── MockDataService.cs   # Mock data generation
├── UI/                      # User interface components
│   ├── Components/          # UI component implementations
│   │   ├── BoardRenderer.cs      # Chess board rendering
│   │   ├── GameInfoRenderer.cs   # Game status display
│   │   ├── CapturedPiecesRenderer.cs # Captured pieces display
│   │   ├── InputHandler.cs       # User input processing
│   │   └── ChessUI.cs            # Main UI orchestrator
│   └── Services/            # UI-specific services
│       ├── ConsoleService.cs     # Spectre.Console wrapper
│       └── IConsoleService.cs    # Console service interface
└── Program.cs               # Application entry point
```

### Dependencies

The project uses the **ThinKing.Ascendants.Bridge** shared library which contains:

- **Chess Domain Models** - `Piece`, `Board`, `Game`, `Player`, `Move`, `Position`
- **Enums** - `PieceType`, `PlayerColor`, `GameStatus`
- **Value Objects** - Immutable chess-specific data structures
- **Exceptions** - Chess-specific error handling

### Design Patterns

- **Dependency Injection** - All services registered in DI container
- **Service Layer Pattern** - Business logic separated from UI
- **Repository Pattern** - Mock data service abstracts data access
- **Observer Pattern** - Game state change notifications
- **Command Pattern** - User input handling and command processing

## 🎨 Board Rendering Example
```
╔═════════════════════╗
║** MonoKing Client **║
╚═════════════════════╝
╭───────────────────────────────────────────────────────────╮
│ Game ID: DEMO-GAME-001  Player: White (Alice) ●           │
│ Status: Ongoing         Full Move: 7 | Half Move Clock: 0 │
╰───────────────────────────────────────────────────────────╯
     A   B   C   D   E   F   G   H
 8   ♜       ♝   ♛           ♞   ♜   8
 7   ♟   ♟   ♟           ♚   ♟   ♟   7
 6               ♟                   6
 5           ♝       ♞               5
 4                   ♙               4
 3               ♙                   3
 2   ♙   ♙   ♙       ♙   ♙   ♙   ♙   2
 1   ♖   ♘   ♗   ♕   ♔   ♗       ♖   1
     A   B   C   D   E   F   G   H
╭────────────────────────────────╮
│ CAPTURED PIECES                │
│                                │
│ Alice (White): ♟ ♟ +2 Points  │
│ Bob (Black): ♘ ♗ +6 Points    │
╰────────────────────────────────╯
╭─────────────────────╮
│ Last Move: f7f8     │
╰─────────────────────╯
```

## 🛠️ Development

### Building the Project

```bash
# Build the solution
dotnet build

# Build specific project
dotnet build clients/src/ThinKing.Clients.MonoKing/ThinKing.Clients.MonoKing.csproj

# Run tests (when available)
dotnet test
```

### Adding New Features

1. **New UI Components** - Implement `IRenderable` interface and register in DI
2. **New Services** - Create interface in `Abstractions/` and implementation
3. **New Mock Scenarios** - Add to `MockGameScenario` enum and implement in `MockDataService`
4. **New Commands** - Add to menu options in `InputHandler` and handle in `ChessUI`

### Code Style

- Follow Clean Architecture principles
- Use dependency injection for all services
- Implement interfaces for testability
- Use async/await for I/O operations
- Follow C# naming conventions

## 🔮 Future Enhancements

- **gRPC Integration** - Connect to ThinKing server for real multiplayer games
- **Move Validation** - Client-side move validation and legal move highlighting
- **Game History** - PGN export and move history navigation
- **Themes** - Customizable board colors and piece sets
- **Sound Effects** - Audio feedback for moves and captures
- **Time Controls** - Chess clock implementation
- **Analysis Mode** - Position analysis and engine integration

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is part of the ThinKing Platform and follows the same Apache-2.0 License.

---

**Think. Move. Rule.** ♔
