# OHS Resource Center — Coding Challenge

## Requirements

This project targets **.NET 8**. Open it with any of:

- **Visual Studio 2022, version 17.8 or newer** (free Community edition is fine)
- **VS Code** + the *C# Dev Kit* extension
- **JetBrains Rider** 2023.3+
- The **.NET 8 SDK** with the `dotnet` CLI alone

> ⚠️ Visual Studio 2019 (v16) and 2017 (v15) **cannot** open a .NET 8 project — use VS 2022 17.8+.
> Check your version in Visual Studio under **Help → About Microsoft Visual Studio**.
> Confirm the SDK with: `dotnet --version` (should print 8.x or newer).

## Setup

```bash
dotnet restore
dotnet build
```

## Run the app

```bash
dotnet run --project OHSRCChallenge.App
```

## Run the tests

```bash
dotnet test
dotnet test --logger "console;verbosity=detailed"
```

## Structure

```
OHSRCChallenge/
├── OHSRCChallenge.App/
│   ├── Models/                        # Provided — do not modify
│   ├── Data/                          # Provided — do not modify
│   ├── Repositories/
│   │   ├── Interfaces/                # Provided — do not modify
│   │   └── Implementations/           # ← IMPLEMENT THESE
│   │       ├── GenericRepository.cs
│   │       ├── CommitteeRepository.cs
│   │       └── UnitOfWork.cs
│   ├── Services/
│   │   └── CommitteeAnalysisService.cs  # ← IMPLEMENT THIS
│   └── Program.cs                     # Provided — runs sample data
└── OHSRCChallenge.Tests/
    ├── CommitteeAnalysisServiceTests.cs  # 11 tests for Part 1 & 2
    └── CommitteeRepositoryTests.cs       # 10 tests for Part 3
```

## Parts

### Part 1 — FindOvercommittedMembers
Implement in `Services/CommitteeAnalysisService.cs`

### Part 2 — FindSharedCommittees
Implement in `Services/CommitteeAnalysisService.cs`

### Part 3 — Repository Layer
Implement in `Repositories/Implementations/`:
- `GenericRepository.cs`
- `CommitteeRepository.cs`
- `UnitOfWork.cs`

## Expected console output (after implementation)

```
─── Part 1: Members in more than 2 active committees ────
  Carol (4 committees):
    - Health & Safety
    - Finance Review
    - Risk Management
    - Governance Board

  Alice (3 committees):
    - Health & Safety
    - Finance Review
    - Audit Committee

  Eve (3 committees):
    - Finance Review
    - Policy Review
    - Governance Board

─── Part 2: Shared committees — Alice (1) and Carol (3) ──
  - Finance Review
  - Health & Safety

─── Part 3: Repository layer (EF Core in-memory) ─────────
  GetAllActiveAsync      → 3 active committees (expected: 3)
  GetActiveByIdAsync(1)  → Finance Review (expected: Finance Review)
  GetActiveByIdAsync(4)  → null  ✓ correctly excluded (soft-deleted)
  SoftDeleteAsync(3)     → True (expected: true)
  GetAllActiveAsync after delete → 2 (expected: 2)
  SoftDeleteAsync(3) again      → False  (expected: false)
```

## Rules
- ✅ LINQ and standard .NET 8 libraries allowed
- ✅ Googling syntax (not solutions) allowed
- ❌ No external NuGet packages for the logic
- ❌ No AI-generated implementations
