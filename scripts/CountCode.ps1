$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')

function Test-OwnSource {
    param([string]$Path)
    if ($Path -match '\\(?:bin|obj|Migrations|lib|SkillBridge\.Tests)\\') { return $false }
    return $true
}

function Count-Lines {
    param([string]$Path)
    if (-not (Test-Path $Path)) { return 0 }
    return (Get-Content -LiteralPath $Path -ErrorAction Stop |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) } |
        Where-Object { $_.TrimStart() -notmatch '^//|^/\*|^\*|^\*/' }).Count
}

$files = Get-ChildItem -LiteralPath $root -Recurse -File |
    Where-Object { Test-OwnSource $_.FullName }

$cSharpFiles = $files | Where-Object { $_.Extension -eq '.cs' }
$razorFiles = $files | Where-Object { $_.Extension -eq '.razor' }
$cssFiles = $files | Where-Object { $_.Extension -eq '.css' }
$jsFiles = $files | Where-Object { $_.Extension -eq '.js' }
$mdFiles = $files | Where-Object { $_.Extension -eq '.md' }
$jsonFiles = $files | Where-Object { $_.Extension -in '.json','.ps1' }

$cSharpLines = 0
foreach ($file in $cSharpFiles) { $cSharpLines += Count-Lines $file.FullName }

$razorCSharpLines = 0
$razorMarkupLines = 0
foreach ($file in $razorFiles) {
    $insideCode = $false
    foreach ($line in Get-Content -LiteralPath $file.FullName) {
        $trimmed = $line.Trim()
        if ($trimmed -match '^@code\s*\{') { $insideCode = $true }
        if (-not [string]::IsNullOrWhiteSpace($trimmed)) {
            if ($insideCode -or $trimmed -match '^@(?:page|using|inject|attribute|implements|inherits|inject)' -or $trimmed -match '@\w') {
                $razorCSharpLines++
            } else {
                $razorMarkupLines++
            }
        }
        if ($insideCode -and $trimmed -eq '}') { $insideCode = $false }
    }
}

$cssLines = ($cssFiles | ForEach-Object { Count-Lines $_.FullName } | Measure-Object -Sum).Sum
$jsLines = ($jsFiles | ForEach-Object { Count-Lines $_.FullName } | Measure-Object -Sum).Sum
$mdLines = ($mdFiles | ForEach-Object { Count-Lines $_.FullName } | Measure-Object -Sum).Sum
$jsonLines = ($jsonFiles | ForEach-Object { Count-Lines $_.FullName } | Measure-Object -Sum).Sum
$testLines = (Get-ChildItem -LiteralPath (Join-Path $root 'SkillBridge.Tests') -Recurse -File -Filter '*.cs' -ErrorAction SilentlyContinue |
    ForEach-Object { Count-Lines $_.FullName } | Measure-Object -Sum).Sum

$totalCSharp = $cSharpLines + $razorCSharpLines
$totalOwn = $totalCSharp + $razorMarkupLines + $cssLines + $jsLines + $mdLines + $jsonLines
$percent = if ($totalOwn -eq 0) { 0 } else { [Math]::Round(($totalCSharp * 100.0) / $totalOwn, 2) }

$result = [PSCustomObject]@{
    CSharpApplicationLines = $cSharpLines
    CSharpInRazorLines = $razorCSharpLines
    TotalCSharpLines = $totalCSharp
    RazorMarkupLines = $razorMarkupLines
    CssLines = $cssLines
    JavaScriptLines = $jsLines
    DocumentationLines = $mdLines
    JsonAndScriptLines = $jsonLines
    TestLines = $testLines
    TotalOwnSourceLines = $totalOwn
    CSharpPercent = $percent
}

$result | Format-List
$result | ConvertTo-Json -Depth 3 | Set-Content -LiteralPath (Join-Path $root 'CODE_STATISTICS.json') -Encoding UTF8
