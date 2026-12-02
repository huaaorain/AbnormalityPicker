param(
    [string]$GameManaged = (Join-Path $PSScriptRoot "..\..\LobotomyCorp\LobotomyCorp_Data\Managed"),
    [string]$Dotnet = (Get-Command dotnet -ErrorAction Stop).Source,
    [string]$CscDll
)

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$Sources = @(Get-ChildItem -LiteralPath (Join-Path $ProjectRoot "src\AbnormalityPicker") -Filter "*.cs" -File |
    Sort-Object Name | Select-Object -ExpandProperty FullName)
$RuntimeDir = Join-Path $ProjectRoot "runtime\AbnormalityPicker"
$Output = Join-Path $RuntimeDir "AbnormalityPicker.dll"
if (!$CscDll) {
    $SdkVersion = & $Dotnet --version
    $CscDll = Join-Path (Split-Path -Parent $Dotnet) "sdk\$SdkVersion\Roslyn\bincore\csc.dll"
}

$References = @('mscorlib', 'System', 'System.Core', 'System.Xml', 'Assembly-CSharp') |
    ForEach-Object { Join-Path $GameManaged "$_.dll" }

$RequiredPaths = @(
    $Dotnet,
    $CscDll
) + $Sources + $References

foreach ($RequiredPath in $RequiredPaths) {
    if (-not (Test-Path -LiteralPath $RequiredPath)) {
        throw "Required path not found: $RequiredPath"
    }
}

New-Item -ItemType Directory -Force -Path $RuntimeDir | Out-Null

$References += @(
    Get-ChildItem -LiteralPath $GameManaged -Filter "UnityEngine*.dll" |
        Sort-Object Name |
        Select-Object -ExpandProperty FullName
)

$Arguments = @(
    $CscDll,
    "/nologo",
    "/noconfig",
    "/nostdlib+",
    "/target:library",
    "/platform:anycpu",
    "/optimize+",
    "/langversion:5",
    "/warn:4",
    "/out:`"$Output`""
)

foreach ($Reference in $References) {
    $Arguments += "/reference:$Reference"
}
$Arguments += $Sources

& $Dotnet @Arguments
if ($LASTEXITCODE -ne 0) {
    throw "AbnormalityPicker compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Built: $Output"
