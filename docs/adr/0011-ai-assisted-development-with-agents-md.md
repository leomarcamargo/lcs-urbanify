# 11. Structure AI-assisted development with AGENTS.md and the `.claude` folder

## Status

Accepted (December 2026)

## Context

The project is developed with coding assistants. Without written context, each session rediscovers the commands and the
conventions, and gets them wrong in different ways. One long instruction file is loaded in full every time and mixes
what always matters with what matters for one kind of change. An instruction is also only advice: some mistakes, such
as editing a generated file, have to be prevented.

## Decision

We will keep the tool-neutral instructions in `AGENTS.md`, short enough to load always, and have `CLAUDE.md` import it.
Under `.claude/` we will keep rules that load when matching files are touched, skills for tasks done on demand, review
agents, permissions that require approval for anything that publishes, and hooks that format edited code and block
changes to generated files and secrets. Rules and skills are added only for patterns that already exist in the code.

## Consequences

A new session knows how to build, test and where things go, and the same conventions apply to people through
`CONTRIBUTING.md`. These files are code that has to be kept up to date, or they mislead with confidence. Permissions and
hooks are specific to one tool, need PowerShell 7 and reduce mistakes without being a security boundary.
