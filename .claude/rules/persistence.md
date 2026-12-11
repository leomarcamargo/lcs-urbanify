---
paths:
  - "**/*Infrastructure.Data/**"
  - "**/*Infrastructure.Persistence/**"
---

# Persistence

## Mapping

- Each entity has one configuration in `Configurations/` that derives from `EntityConfiguration<T>`, which already maps
  the audit columns (`IAuditable`) and the `rowversion` (`IVersioned`).
- The context applies each configuration explicitly and uses the `domain` schema.
- Register the context with `AddServiceDbContext<TContext>("<service>-db")`.

## Queries

- No query or `Include` whose result nobody reads.
- Do not load the same entity twice in one operation, nor a whole entity only to read a key or one column.
- Do not query again for data the caller already has; pass it along.
- Read-only queries use `AsNoTracking()`. Pass the `CancellationToken`.
- After removing a query or `Include`, check that nothing reads the navigation later: the compiler will not catch it.

## Migrations

- Only `dotnet ef migrations add` writes migrations (skill `add-migration`).
- Never write or edit a migration, its designer file or the model snapshot: no extra SQL, renames or comments.
- If a generated migration is wrong, change the model or the mapping and generate it again.
- If local data cannot be migrated, say that the local database has to be recreated.
- Only `Rotamo.Setup` applies migrations; a service never calls `Migrate()`.
