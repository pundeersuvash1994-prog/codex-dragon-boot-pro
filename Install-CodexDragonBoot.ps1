param([switch]$SkipPreview)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$exe = Join-Path $root 'CodexDragonBoot.exe'
$cfg = Join-Path $root 'config.json'

if (!(Test-Path $exe)) {
  Write-Host "[*] Compiling CodexDragonBoot.exe..." -ForegroundColor Cyan
  & (Join-Path $root 'build.ps1')
}

$desktop = [Environment]::GetFolderPath('Desktop')
$codexLnk = Join-Path $desktop 'Codex.lnk'
$backupDir = Join-Path $root 'backup'
New-Item -ItemType Directory -Force -Path $backupDir | Out-Null

# Safely back up existing Desktop\Codex.lnk before replacing (100% reversible!)
if ((Test-Path $codexLnk) -and !(Test-Path (Join-Path $backupDir 'Codex.original.lnk'))) {
  Copy-Item -LiteralPath $codexLnk -Destination (Join-Path $backupDir 'Codex.original.lnk')
  Write-Host "[+] Backed up original Desktop\Codex.lnk" -ForegroundColor Green
}

$wsh = New-Object -ComObject WScript.Shell
$sc = $wsh.CreateShortcut($codexLnk)
$sc.TargetPath = $exe
$sc.WorkingDirectory = $root
$sc.Description = "Codex Desktop (Dragon Boot Pro Fullscreen)"
$sc.Save()

# Also create a Preview-Only shortcut inside install folder
$prevLnk = Join-Path $root 'Preview-Boot-Animation.lnk'
$sc2 = $wsh.CreateShortcut($prevLnk)
$sc2.TargetPath = $exe
$sc2.Arguments = "--preview"
$sc2.WorkingDirectory = $root
$sc2.Description = "Preview Codex Dragon Boot Animation"
$sc2.Save()

Write-Host ""
Write-Host "=========================================================" -ForegroundColor Cyan
Write-Host "  Codex Dragon Boot Pro Installed Successfully!" -ForegroundColor Green
Write-Host "  Desktop shortcut updated: $codexLnk" -ForegroundColor White
Write-Host "  Run Uninstall-Restore.bat anytime to restore original." -ForegroundColor Gray
Write-Host "=========================================================" -ForegroundColor Cyan
if (!$SkipPreview) {
  Write-Host "Double-click Codex on your desktop to experience fullscreen DWM fusion boot!" -ForegroundColor Yellow
}
