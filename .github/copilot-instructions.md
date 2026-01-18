**Overview**
- **Purpose:** This repo is an ASP.NET Core Web API that implements a Go game engine. Core runtime lives under the `GoEngine` project.

**High-level architecture**
-- **Host:** the project is an ASP.NET Core Web API located at [GoEngine/GoEngine.csproj](GoEngine/GoEngine.csproj). The host starts in [GoEngine/MainProgram.cs](GoEngine/MainProgram.cs) and maps controllers with `app.MapControllers()`.
- **API surface:** Lightweight controllers live in [GoEngine/controller/ServerController.cs](GoEngine/controller/ServerController.cs). Endpoints are TODO stubs but show intended routes (e.g. `api/go/game/{id}/play`).
- **Game domain:** Domain logic is in `GoEngine/modules`:
  - shared model: [modules/shared/model/NodeBoard.cs](GoEngine/modules/shared/model/NodeBoard.cs), [modules/shared/model/Node.cs](GoEngine/modules/shared/model/Node.cs), [modules/shared/enum/NodeValuesEnum.cs](GoEngine/modules/shared/enum/NodeValuesEnum.cs)
  - game logic: [modules/game/model/Game.cs](GoEngine/modules/game/model/Game.cs) and [modules/game/model/Player.cs](GoEngine/modules/game/model/Player.cs)
  - client representation: [modules/client/PlayerClient.cs](GoEngine/modules/client/PlayerClient.cs) and interface [modules/shared/interface/IClient.cs](GoEngine/modules/shared/interface/IClient.cs)
- **Lifecycle & coordination:** `GameService` ([GoEngine/service/GameService.cs](GoEngine/service/GameService.cs)) is a static in-memory registry of games (ConcurrentDictionary) and is used to create/manage games without DI.

**Important patterns & conventions (project-specific)**
- **Service registry & DI:** `IGameService` is the primary abstraction for game lifecycle and coordination. `GameService` implements `IGameService`, holds the in-memory `ConcurrentDictionary<long, Game>`, and is registered in the DI container in [MainProgram.cs](GoEngine/MainProgram.cs) (registered as a singleton in the current code). Controllers receive `IGameService` via constructor injection (see [controller/ServerController.cs](GoEngine/controller/ServerController.cs)).
- **Internal visibility:** Most domain classes are `internal` and live under the `GoEngine.modules` namespace. When adding new domain code, keep it internal unless it must be public for testing or cross-assembly use.
- **Immutability hints:** `NodeBoard.GetSimpleBoard()` returns a cloned `int[,]` to avoid external mutation. The code intends to treat past `NodeBoard` states as immutable (see `Game.boardHistory`). Prefer returning copies/DTOs rather than direct object references.
- **IDs & concurrency:** `GameService.GetNextGameId()` uses a lock around a static counter. Game pool uses `ConcurrentDictionary` for thread safety—follow the same pattern if adding global counters.
- **Domain => primitive mapping:** `NodeValuesEnum` maps ints to board values; `NodeBoard` reconstructs `Node` objects from `int[,]` arrays. When extending board logic, keep the conversion functions consistent.

**Developer workflows & commands**
- Build/run from the `GoEngine` project directory. Typical commands:

  - Restore & build:

    dotnet restore
    dotnet build GoEngine/GoEngine.csproj

  - Run locally (development):

    dotnet run --project GoEngine/GoEngine.csproj

  Note: This project targets .NET 10 as an ASP.NET Core Web API. Run with the .NET SDK; no MAUI workloads are required. If `dotnet run` fails, ensure the .NET 10 SDK is installed and available on PATH.

**API & error-handling expectations**
- Controllers currently return TODO stubs and need to translate domain exceptions to proper HTTP responses. Domain code throws `Exception` for validation (e.g., invalid move, out-of-turn). When implementing controller actions, catch domain exceptions and return appropriate status codes (400/409/500) with minimal DTOs.

**Integration points & extension hooks**
- `IClient` is the abstraction used by `Game` and `GameService`. Any external player (UI, bot, network client) should implement `IClient` (see [modules/shared/interface/IClient.cs](GoEngine/modules/shared/interface/IClient.cs)).
- `GameService.CreateNewGame(int boardSize, IClient p1, IClient p2)` is the canonical entrypoint to create games from controllers or bots.
- Future websocket or real-time features are hinted in [controller/ServerController.cs](GoEngine/controller/ServerController.cs) — treat HTTP endpoints as the control plane, and plan websockets for live moves.

**Files to inspect first when changing behavior**
- [GoEngine/service/GameService.cs](GoEngine/service/GameService.cs) — global game lifecycle
- [GoEngine/modules/game/model/Game.cs](GoEngine/modules/game/model/Game.cs) — game rules and turn management
- [GoEngine/modules/shared/model/NodeBoard.cs](GoEngine/modules/shared/model/NodeBoard.cs) — board construction, chains
- [GoEngine/controller/ServerController.cs](GoEngine/controller/ServerController.cs) — API routes and intended contract

**Examples (how to wire new API -> domain call)**
- Controller action pattern (draft):

  - Parse request -> validate -> find/create `IClient` -> call `GameService.CreateNewGame(...)` or `game.PlayMove(...)` -> catch exceptions -> return DTO.

  See `ServerController.cs` for the route names to match.

**Testing & next steps**
- There are currently no unit tests in the repo. When adding tests, keep domain classes internal but use `InternalsVisibleTo` for test assemblies, or create public DTO adapters.
- When adding persistence or networked bots, replace `GameService`'s in-memory storage with a backed implementation but preserve method signatures where possible.

If any section is unclear or you want me to expand examples (controller DTOs, a sample play flow, or a migration to DI), tell me which part to iterate on.
