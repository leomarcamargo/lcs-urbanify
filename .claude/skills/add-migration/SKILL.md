---
name: add-migration
description: Create an EF Core migration for a service with dotnet ef and review the result. Use after any change to an entity, entity configuration or DbContext.
---

# Add a migration

1. Restore the tool: `dotnet tool restore`.
2. Generate, naming the change in PascalCase (`AddRideDistance`). The data project is also the startup project, because
   it has a design-time factory in `Factories/`, so nothing needs to be running:

   ```shell
   dotnet ef migrations add <Name> --project src/Services/<Service>/src/Rotamo.<Service>.Infrastructure.Data --startup-project src/Services/<Service>/src/Rotamo.<Service>.Infrastructure.Data --output-dir Migrations
   ```

3. Read the generated migration. Look for dropped columns or tables, a drop and add where a rename was meant, new
   required columns on tables with data, and missing indexes.
4. **Never edit the generated files.** If something is wrong, run `dotnet ef migrations remove` with the same
   `--project` and `--startup-project`, change the model or the mapping, and generate again. Remove only a migration
   that is not committed yet.
5. If existing local data cannot be migrated, tell the maintainer that the local database must be recreated.
6. Build and run the service tests: `dotnet test --solution src/Services/<Service>/Rotamo.<Service>.slnx`.

`Rotamo.Setup` applies the migration on the next start. Never call `Migrate()` from a service.

A service without a design-time factory needs one first: copy the pattern of
`src/Services/Rides/src/Rotamo.Rides.Infrastructure.Data/Factories/RidesDbContextFactory.cs`.
