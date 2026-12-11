#requires -Version 7
# PostToolUse hook for Edit and Write: fixes the whitespace of the edited C# file, and of no other file.

$ErrorActionPreference = 'Stop'

$path = ([Console]::In.ReadToEnd() | ConvertFrom-Json).tool_input.file_path
if (-not $path -or $path -notlike '*.cs' -or -not (Test-Path -LiteralPath $path)) { exit 0 }

$root = (Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '../..')).Path
$relative = [IO.Path]::GetRelativePath($root, (Resolve-Path -LiteralPath $path).Path).Replace('\', '/')

# Files outside the repository are not ours to format.
if ($relative.StartsWith('../') -or [IO.Path]::IsPathRooted($relative)) { exit 0 }

# "--folder" skips loading the projects, so the hook takes seconds instead of a build.
$output = dotnet format whitespace $root --folder --include $relative 2>&1

if ($LASTEXITCODE -ne 0) {
    # Exit code 1 reports the problem without blocking: the edit has already happened.
    [Console]::Error.WriteLine("format-cs failed for ${relative}: $output")
    exit 1
}

exit 0
