---
name: verify
description: Run the repository checks (build, tests, format, licenses, vulnerable packages, Compose file, hooks) and report a short summary. Use before presenting a change as done or before asking to commit.
---

# Verify

Docker must be running for the tests. Run from the repository root, in this order, and stop at a build failure.

1. `dotnet restore Rotamo.slnx`
2. `dotnet build Rotamo.slnx --no-restore`
3. `dotnet test --solution Rotamo.slnx --no-build`
4. `dotnet format Rotamo.slnx --verify-no-changes --no-restore`
5. `dotnet tool restore`
6. `dotnet nuget-license --input Rotamo.slnx --include-transitive --error-only --allowed-license-types .github/licenses/allowed-licenses.json --override-package-information .github/licenses/package-overrides.json`
7. `pwsh -NoProfile -File .github/licenses/update-report.ps1`, then `git status --short docs/licenses.md`. A change is
   expected only when a package or a license changed, and then it belongs to the same pull request.
8. `dotnet list Rotamo.slnx package --vulnerable --include-transitive`
9. `dotnet aspire publish -o deploy/compose`, then `git status --short deploy/compose`. A change is expected only when
   the AppHost changed, and then it belongs to the same pull request.
10. If `.claude/hooks/` changed: `pwsh -NoProfile -File .claude/hooks/tests/test-hooks.ps1`

For changed C# files, also run the `code-conventions-reviewer` agent: no command above checks those rules.

## Report

One line per step: passed, failed (with the relevant output) or skipped (with the reason). Never report a step that
did not run as passed.
