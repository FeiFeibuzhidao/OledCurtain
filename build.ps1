# Build OledCurtain using the built-in Windows .NET Framework C# compiler (no extra SDKs needed).
param(
    [string]$OutDir = (Join-Path $PSScriptRoot 'dist')
)

$ErrorActionPreference = 'Stop'

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) {
    throw "csc.exe not found at $csc"
}

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$src = Join-Path $PSScriptRoot 'src\OledCurtain.cs'
$out = Join-Path $OutDir 'OledCurtain.exe'

& $csc /nologo /target:winexe /optimize+ /platform:x64 /out:$out /r:System.Windows.Forms.dll /r:System.Drawing.dll $src
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

$info = Get-Item $out
Write-Host ("Built {0} ({1} bytes)" -f $info.FullName, $info.Length) -ForegroundColor Green
