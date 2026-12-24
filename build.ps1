$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$fx = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$csc = Join-Path $fx 'csc.exe'
if (!(Test-Path $csc)) { throw "Microsoft .NET Framework 4.x csc.exe not found at $csc" }

$outExe = Join-Path $root 'CodexDragonBoot.exe'
$srcCs  = Join-Path $root 'src\CodexBootLauncher.cs'

& $csc /nologo /optimize+ /target:winexe "/out:$outExe" `
  /reference:System.Web.Extensions.dll `
  /reference:System.Windows.Forms.dll `
  /reference:System.Drawing.dll `
  /reference:System.Xaml.dll `
  "/reference:$fx\WPF\WindowsBase.dll" `
  "/reference:$fx\WPF\PresentationCore.dll" `
  "/reference:$fx\WPF\PresentationFramework.dll" `
  $srcCs

if ($LASTEXITCODE -ne 0) { throw "Build failed with exit code $LASTEXITCODE" }
Write-Host "Built: $outExe ($((Get-Item $outExe).Length) bytes)"

$t = Start-Process -FilePath $outExe -ArgumentList '--self-test' -WorkingDirectory $root -Wait -PassThru -WindowStyle Hidden
if ($t.ExitCode -ne 0) { throw "Self-test failed with exit code $($t.ExitCode)" }
Get-Content (Join-Path $root 'qa\self-test.json')
