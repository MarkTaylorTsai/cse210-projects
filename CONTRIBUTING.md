# Contributing

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
2. Create a branch, make your change, and add or update tests in `tests/Cse210.Projects.Tests`.
3. Before opening a pull request, run:

   ```bash
   dotnet format cse210-projects.sln
   dotnet build cse210-projects.sln
   dotnet test cse210-projects.sln
   ```

Keep each assignment in its own project under `csharp-prep/`, `prepare/`, `prove/` or `final/`,
with its own namespace (for example `Cse210.Prove.Develop05`), so the test project can
reference all of them.
