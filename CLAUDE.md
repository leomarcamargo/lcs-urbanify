@AGENTS.md

## Claude Code

Rules in `.claude/rules/` load when a matching file is read or edited:

- `code-organization.md`: any `.cs` file.
- `dependencies.md`: `.csproj` files and `Directory.Packages.props`.
- `persistence.md`: persistence projects.

Skills in `.claude/skills/`:

- `verify`: run before presenting a change as done.
- `add-migration`: any change to an EF Core model.
- `new-service`: add a microservice.
- `write-adr`: record an architecture decision.

Agents in `.claude/agents/`:

- `code-conventions-reviewer`: after writing C# and before asking to commit, give it the list of changed files.

Hooks in `.claude/hooks/` (PowerShell 7) format edited `.cs` files and block edits to migrations, the generated
Compose file and secrets. When a hook blocks a change, use the generator; do not work around it.

If you create a project or delegate work to a subagent, pass on the code rules above.
