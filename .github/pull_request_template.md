<!--
Title: <type>(<scope>): <summary> (#<issue>)  e.g. feat(fleet): add idempotent vehicle reservations (#15)
The title becomes the commit message on main (squash merge). See CONTRIBUTING.md.
-->

## Summary

<!-- What changes and why, in a few lines. -->

Closes #

## Definition of done

- [ ] The scope of the story is complete and its acceptance criteria are met.
- [ ] `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` pass locally on `Rotamo.slnx`.
- [ ] New behavior is covered by tests.
- [ ] No new package outside the license allowlist; versions only in `Directory.Packages.props`.
- [ ] No secrets or local-only files committed.
- [ ] Documentation (README, runbook, ADRs) updated where the change requires it.
- [ ] Issue checkboxes updated and a progress comment left on the issue.
