$ErrorActionPreference = 'Stop'
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $compiler)) { throw "Missing .NET Framework compiler: $compiler" }
$output = Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Force -Path $output | Out-Null
$exe = Join-Path $output 'DigitShift Screen Saver.exe'
& $compiler /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 /out:$exe `
  /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll `
  (Join-Path $PSScriptRoot 'DigitShiftScreenSaver.cs')
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Copy-Item -LiteralPath $exe -Destination (Join-Path $output 'DigitShift Screen Saver.scr') -Force
Write-Host "Created: $exe and $(Join-Path $output 'DigitShift Screen Saver.scr')"
