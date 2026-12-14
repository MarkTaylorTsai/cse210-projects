# CSE 210 Projects – Programming with Classes (C#)

[![CI](https://github.com/MarkTaylorTsai/cse210-projects/actions/workflows/ci.yml/badge.svg)](https://github.com/MarkTaylorTsai/cse210-projects/actions/workflows/ci.yml)

My BYU-Idaho **CSE 210: Programming with Classes** projects in C#, from the
2024 run of the course (the worldwide "cse210-ww-student-template" layout). The
repository covers the C# prep exercises, the weekly learning activities, the
four "Develop" prove projects, the four final-project foundations and my own
final project, a small personal assistant with reminders. Every program builds
on .NET 8, handles bad input without crashing, and has unit tests for its logic.

Author: Mark Tsai

## Assignments

| Folder | Project | Topic | What it does |
| ------ | ------- | ----- | ------------ |
| `csharp-prep` | [Prep1](csharp-prep/Prep1) | Input/output | "Your name is Bond, James Bond." |
| `csharp-prep` | [Prep2](csharp-prep/Prep2) | `if` / `else` | Letter grade with `+`/`-`, pass at 70%. |
| `csharp-prep` | [Prep3](csharp-prep/Prep3) | Loops | Magic number game with guess count and replay. |
| `csharp-prep` | [Prep4](csharp-prep/Prep4) | Lists | Sum, average, largest, smallest positive, sorted list. |
| `csharp-prep` | [Prep5](csharp-prep/Prep5) | Functions | Squares a favourite number. |
| `prepare` | [Learning02](prepare/Learning02) | Classes | `Job` and `Resume`. |
| `prepare` | [Learning03](prepare/Learning03) | Encapsulation | `Fraction` with constructors, getters and setters. |
| `prepare` | [Learning04](prepare/Learning04) | Inheritance | `Assignment`, `MathAssignment`, `WritingAssignment`. |
| `prepare` | [Learning05](prepare/Learning05) | Polymorphism | `Shape` areas for squares, rectangles and circles. |
| `prove` | [Develop02](prove/Develop02) | Abstraction | Journal with random prompts, save and load. |
| `prove` | [Develop03](prove/Develop03) | Encapsulation | Scripture memorizer that hides a few words at a time. |
| `prove` | [Develop04](prove/Develop04) | Inheritance | Mindfulness: breathing, reflection and listing activities with spinner and countdown. |
| `prove` | [Develop05](prove/Develop05) | Polymorphism | Eternal Quest: simple, eternal and checklist goals, score, levels, JSON save/load. |
| `final` | [Foundation1](final/Foundation1) | Abstraction | YouTube videos and comments. |
| `final` | [Foundation2](final/Foundation2) | Encapsulation | Online orders with packing/shipping labels and shipping cost. |
| `final` | [Foundation3](final/Foundation3) | Inheritance | Event planning: lectures, receptions and outdoor gatherings. |
| `final` | [Foundation4](final/Foundation4) | Polymorphism | Exercise tracking: running, cycling and swimming. |
| `final` | [FinalProject](final/FinalProject) | All four | Personal assistant: academic and spiritual tasks, reminders 15 minutes before, JSON save/load. |
| `sandbox` | [Sandbox](sandbox/Sandbox) | – | Scratch project. |

## Tech stack

- C# 12 on **.NET 8 (LTS)**, nullable reference types on, warnings treated as errors
- `System.Text.Json` for saved files (Eternal Quest, final project)
- **xUnit** for tests, `dotnet format` + `.editorconfig` for style
- GitHub Actions for CI

## Quick start

Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), then:

```bash
git clone https://github.com/MarkTaylorTsai/cse210-projects.git
cd cse210-projects
dotnet build cse210-projects.sln
dotnet run --project prove/Develop05      # Eternal Quest
dotnet run --project final/FinalProject   # Personal assistant
```

In VS Code each project also has a launch configuration in the Run and Debug panel.

## Scripts

| Command | What it does |
| ------- | ------------ |
| `dotnet build cse210-projects.sln` | Builds every project and the tests |
| `dotnet test cse210-projects.sln` | Runs the unit tests |
| `dotnet format cse210-projects.sln` | Formats the code (`--verify-no-changes` to check only) |
| `dotnet run --project <folder>/<Name>` | Runs one project |

There are no environment variables or secrets. The journal, Eternal Quest and
the final project write their save files to whatever file name you type, in the
current folder.

## Project structure

```
.
├── Directory.Build.props     # .NET 8, nullable, warnings as errors
├── Directory.Build.targets   # links shared/ConsoleInput.cs into each console program
├── shared/ConsoleInput.cs    # safe number/text input used by all programs
├── csharp-prep/Prep1-5
├── prepare/Learning02-05
├── prove/Develop02-05
├── final/Foundation1-4, FinalProject
├── sandbox/Sandbox
├── tests/Cse210.Projects.Tests   # xUnit tests, one file per folder
└── cse210-projects.sln
```

## Testing

```bash
dotnet test cse210-projects.sln
```

The tests cover grades, list maths, the journal file format (including `|` in
an answer), scripture hiding, the breathing plan and reflection questions, goal
scoring, checklist bonuses and JSON round trips, all four foundations, and the
final project's reminders, task store and time parsing.

## Deployment

These are console programs; there is nothing to deploy. CI checks formatting,
builds and runs the tests on every push and pull request.
