param(
    [string]$Version = "0.1.0"
)

$ErrorActionPreference = "Stop"
$ProjectRoot = Split-Path -Parent $PSScriptRoot
$RuntimeDir = Join-Path $ProjectRoot "runtime\AbnormalityPicker"
$DllPath = Join-Path $RuntimeDir "AbnormalityPicker.dll"
$InfoPath = Join-Path $RuntimeDir "Info\cn\Info.xml"
$LicensePath = Join-Path $ProjectRoot "LICENSE"
$DistDir = Join-Path $ProjectRoot "dist"
$ZipPath = Join-Path $DistDir "AbnormalityPicker-$Version.zip"

foreach ($RequiredPath in @($DllPath, $InfoPath, $LicensePath)) {
    if (-not (Test-Path -LiteralPath $RequiredPath)) {
        throw "Package input not found: $RequiredPath"
    }
}

New-Item -ItemType Directory -Force -Path $DistDir | Out-Null
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

if (Test-Path -LiteralPath $ZipPath) {
    Remove-Item -LiteralPath $ZipPath -Force
}

$Archive = [System.IO.Compression.ZipFile]::Open(
    $ZipPath,
    [System.IO.Compression.ZipArchiveMode]::Create)

try {
    $Files = @(
        @{
            Source = $DllPath
            Entry = "AbnormalityPicker/AbnormalityPicker.dll"
        },
        @{
            Source = $InfoPath
            Entry = "AbnormalityPicker/Info/cn/Info.xml"
        },
        @{
            Source = $LicensePath
            Entry = "AbnormalityPicker/LICENSE"
        }
    )

    foreach ($File in $Files) {
        $Entry = $Archive.CreateEntry(
            $File.Entry,
            [System.IO.Compression.CompressionLevel]::Optimal)
        $Input = [System.IO.File]::OpenRead($File.Source)
        $Output = $Entry.Open()
        try {
            $Input.CopyTo($Output)
        }
        finally {
            $Output.Dispose()
            $Input.Dispose()
        }
    }
}
finally {
    $Archive.Dispose()
}

$Archive = [System.IO.Compression.ZipFile]::OpenRead($ZipPath)
try {
    $Entries = @($Archive.Entries | ForEach-Object { $_.FullName } | Sort-Object)
}
finally {
    $Archive.Dispose()
}

$ExpectedEntries = @(
    "AbnormalityPicker/AbnormalityPicker.dll",
    "AbnormalityPicker/Info/cn/Info.xml"
    "AbnormalityPicker/LICENSE"
)
if (($Entries -join "`n") -ne ($ExpectedEntries -join "`n")) {
    throw "Unexpected package entries: $($Entries -join ', ')"
}

Write-Host "Packaged: $ZipPath"
