#requires -Version 7
# Tests the Claude Code hooks the way Claude Code runs them: a new pwsh process with the hook input on stdin.
# Usage: pwsh -NoProfile -File .claude/hooks/tests/test-hooks.ps1

$ErrorActionPreference = 'Stop'

$hooks = Split-Path $PSScriptRoot -Parent
$root = (Resolve-Path -LiteralPath (Join-Path $hooks '../..')).Path
$script:failures = 0

function Invoke-Hook(
    [string] $Hook,
    [string] $Path) {
    $payload = @{ tool_input = @{ file_path = $Path } } | ConvertTo-Json -Compress
    $payload | pwsh -NoProfile -NonInteractive -File (Join-Path $hooks $Hook) 2>$null | Out-Null
    return $LASTEXITCODE
}

function Assert-Equal(
    $Expected,
    $Actual,
    [string] $Case) {
    if ($Expected -eq $Actual) {
        Write-Output "ok   $Case"
    }
    else {
        Write-Output "FAIL $Case (expected $Expected, got $Actual)"
        $script:failures++
    }
}

$blocked = @(
    'src/Services/Rides/src/Rotamo.Rides.Infrastructure.Data/Migrations/20261210021220_Initial.cs'
    'src/Services/Fleet/src/Rotamo.Fleet.Infrastructure.Data/Migrations/FleetDbContextModelSnapshot.cs'
    'src/Services/Fleet/src/Rotamo.Fleet.Infrastructure.Data/Contexts/../Migrations/Added.cs'
    'deploy/compose/docker-compose.yaml'
    'deploy/compose/.env'
    '.env.local'
    'secrets.json'
)

$allowed = @(
    'src/Platform/Rotamo.Setup/Migrations/MigrationStep.cs'
    'src/Services/Rides/src/Rotamo.Rides.Infrastructure.Data/Contexts/RidesDbContext.cs'
    'deploy/compose/.env.example'
    'deploy/compose/smoke.ps1'
    'AGENTS.md'
)

foreach ($case in $blocked) {
    Assert-Equal 2 (Invoke-Hook 'guard-paths.ps1' "$root/$case") "blocks $case"
}

foreach ($case in $allowed) {
    Assert-Equal 0 (Invoke-Hook 'guard-paths.ps1' "$root/$case") "allows $case"
}

if ($IsWindows) {
    $windowsPath = "$root\deploy\compose\docker-compose.yaml"
    Assert-Equal 2 (Invoke-Hook 'guard-paths.ps1' $windowsPath) 'blocks a path with backslashes'
}

'not json' | pwsh -NoProfile -NonInteractive -File (Join-Path $hooks 'guard-paths.ps1') 2>$null
Assert-Equal 2 $LASTEXITCODE 'blocks when the input cannot be read'

# The formatter changes the edited file and leaves its neighbour alone.
$unformatted = "internal static class Sample`n{`n        public static int Value => 1;`n}`n"
$edited = Join-Path $PSScriptRoot "edited-$PID.cs"
$neighbour = Join-Path $PSScriptRoot "neighbour-$PID.cs"

try {
    Set-Content -LiteralPath $edited -Value $unformatted -NoNewline
    Set-Content -LiteralPath $neighbour -Value $unformatted -NoNewline

    Assert-Equal 0 (Invoke-Hook 'format-cs.ps1' $edited) 'formats a C# file'
    Assert-Equal $true ((Get-Content -LiteralPath $edited -Raw) -match '(?m)^    public static') 'indents the edited file'
    Assert-Equal $unformatted (Get-Content -LiteralPath $neighbour -Raw) 'leaves other files alone'
    Assert-Equal 0 (Invoke-Hook 'format-cs.ps1' "$root/AGENTS.md") 'ignores other file types'
}
finally {
    Remove-Item -LiteralPath $edited, $neighbour -ErrorAction SilentlyContinue
}

if ($script:failures -gt 0) {
    Write-Output "$script:failures case(s) failed."
    exit 1
}

Write-Output 'All hook cases passed.'
exit 0
