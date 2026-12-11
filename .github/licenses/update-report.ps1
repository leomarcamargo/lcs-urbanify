#!/usr/bin/env pwsh
#requires -Version 7
# Rewrites the NuGet inventory of docs/licenses.md, between its "inventory" markers, from the packages of Rotamo.slnx.
# Versions are left out on purpose: the file changes only when a package or a license does. CI runs this script and
# fails when the committed file differs.
#
# Needs the solution restored and the local tools restored ("dotnet tool restore").

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true

$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$report = Join-Path $root 'docs/licenses.md'
$start = '<!-- inventory:start -->'
$end = '<!-- inventory:end -->'

Push-Location $root
try {
    $packages = dotnet nuget-license --input Rotamo.slnx --include-transitive `
        --override-package-information .github/licenses/package-overrides.json --output Json | ConvertFrom-Json
}
finally {
    Pop-Location
}

if (-not $packages) {
    throw 'nuget-license returned no packages. Restore the solution first.'
}

# A package referenced in two versions is one row. The ordinal order is the same on every operating system.
$rows = [Collections.Generic.SortedSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($package in $packages) {
    [void] $rows.Add("| $($package.PackageId) | $($package.License) |")
}

$counts = [Collections.Generic.SortedDictionary[string, int]]::new([StringComparer]::Ordinal)
foreach ($row in $rows) {
    $license = $row.Split('|')[2].Trim()
    $counts[$license] = 1 + ($counts.ContainsKey($license) ? $counts[$license] : 0)
}

$inventory = @($start, '', '| License | Packages |', '|---|---|')
$inventory += $counts.GetEnumerator() | ForEach-Object { "| $($_.Key) | $($_.Value) |" }
$inventory += @('', '| Package | License |', '|---|---|')
$inventory += $rows
$inventory += @('', $end)

$content = Get-Content $report -Raw
$from = $content.IndexOf($start)
$to = $content.IndexOf($end)

if ($from -lt 0 -or $to -lt $from) {
    throw "docs/licenses.md must keep the '$start' and '$end' markers."
}

$newLine = $content.Contains("`r`n") ? "`r`n" : "`n"
$updated = $content.Substring(0, $from) + ($inventory -join $newLine) + $content.Substring($to + $end.Length)
Set-Content -Path $report -Value $updated -NoNewline -Encoding utf8NoBOM
