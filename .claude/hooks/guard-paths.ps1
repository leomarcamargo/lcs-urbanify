#requires -Version 7
# PreToolUse hook for Edit and Write: blocks manual changes to generated files and to secrets.
# Exit code 2 blocks the tool call and the message on stderr is shown to the agent.

$ErrorActionPreference = 'Stop'

function Stop-ToolCall([string] $Reason) {
    [Console]::Error.WriteLine($Reason)
    exit 2
}

try {
    $path = ([Console]::In.ReadToEnd() | ConvertFrom-Json).tool_input.file_path
    if (-not $path) { exit 0 }

    # Resolves "..", and gives Windows and Linux the same separator.
    $path = [IO.Path]::GetFullPath($path.Replace('\', '/')).Replace('\', '/')
}
catch {
    # A guard that cannot read its input must not let the change through.
    Stop-ToolCall "guard-paths could not read the hook input: $_"
}

if ($path -match '[./]Infrastructure\.Data/Migrations/') {
    Stop-ToolCall 'Migrations are generated. Change the model and use "dotnet ef migrations add" (skill add-migration).'
}

if ($path -match '/deploy/compose/docker-compose\.yaml$') {
    Stop-ToolCall 'The Compose file is generated. Change the AppHost and run "dotnet aspire publish -o deploy/compose".'
}

$name = Split-Path $path -Leaf
$isEnvironmentFile = $name -match '^\.env(\..+)?$' -and $name -ne '.env.example'

if ($isEnvironmentFile -or $name -eq 'secrets.json' -or $path -match '/(Microsoft/UserSecrets|\.microsoft/usersecrets)/') {
    Stop-ToolCall 'This file holds secrets. Ask the maintainer to change it.'
}

exit 0
