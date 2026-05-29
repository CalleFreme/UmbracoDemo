# UmbracoDemo

This repository is an Umbraco teaching project.

It demonstrates a basic Umbraco site with Git-based source control, uSync-backed backoffice schema serialization, and a minimal integration smoke test.

## Source control model

- Application source is tracked in Git.
- Runtime state is ignored: `/umbraco/Data/TEMP/`, logs, SQLite files, and `/wwwroot/media/`.
- Backoffice schema is serialized with uSync and should be committed once exported.
- Editorial content is not treated as source control by default.

## Backoffice version control

For this project, uSync is already installed. In a fresh Umbraco project, you can add it with:

```bash
dotnet add MySite.csproj package uSync --version 17.*
```

uSync is installed to serialize Umbraco settings such as document types, data types, templates, and related configuration to disk. This means we have a clean, versioned snapshot of the backoffice schema.

Current configuration in [appsettings.json](appsettings.json) limits automatic export-on-save to settings items. That gives students a clean distinction between schema and content.

When you make schema changes in the backoffice:

1. Save the change.
2. Let uSync export the updated files.
3. Commit the generated `uSync` folder changes under `uSync/v17/`.

## Tests

The `tests/UmbracoDemo.Tests` project contains a basic integration smoke test that verifies the application boots and responds without a server error.

Run locally from the repository root:

```bash
dotnet test UmbracoDemo.slnx
```

If you want to repeat this setup in another project, first make sure you have a solution file:

```bash
dotnet new sln -n MySite
dotnet sln MySite.slnx add MySite.csproj
```

Then create a test project:

```bash
dotnet new xunit -o tests/MySite.Tests
dotnet sln MySite.slnx add tests/MySite.Tests/MySite.Tests.csproj
dotnet add tests/MySite.Tests/MySite.Tests.csproj reference MySite.csproj
dotnet add tests/MySite.Tests/MySite.Tests.csproj package Microsoft.AspNetCore.Mvc.Testing --version 10.*
```

Then you can run the tests:

```bash
dotnet test MySite.slnx
```
