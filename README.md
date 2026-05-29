# UmbracoDemo

This repository is an Umbraco teaching project.

## Source control model

- Application source is tracked in Git.
- Runtime state is ignored: `/umbraco/Data/TEMP/`, logs, SQLite files, and `/wwwroot/media/`.
- Backoffice schema is serialized with uSync and should be committed once exported.
- Editorial content is not treated as source control by default.

## Backoffice version control

uSync is installed to serialize Umbraco settings such as document types, data types, templates, and related configuration to disk.

Current configuration in [appsettings.json](appsettings.json) limits automatic export-on-save to settings items. That gives students a clean distinction between schema and content.

When you make schema changes in the backoffice:

1. Save the change.
2. Let uSync export the updated files.
3. Commit the generated `uSync` folder changes.

## Tests

The `tests/UmbracoDemo.Tests` project contains a basic integration smoke test that verifies the application boots and responds without a server error.

Run locally:

```bash
dotnet test
```