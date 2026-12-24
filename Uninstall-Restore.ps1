$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$desktop = [Environment]::GetFolderPath('Desktop')
$codexLnk = Join-Path $desktop 'Codex.lnk'
$backupLnk = Join-Path $root 'backup\Codex.original.lnk'

Get-Process -Name "CodexDragonBoot" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue

if (Test-Path $backupLnk) {
  Copy-Item -LiteralPath $backupLnk -Destination $codexLnk -Force
  Write-Host "[+] Restored original Desktop\Codex.lnk cleanly!" -ForegroundColor Green
} else {
  if (Test-Path $codexLnk) { Remove-Item -LiteralPath $codexLnk -Force }
  Write-Host "[+] Removed Codex Dragon Boot desktop shortcut." -ForegroundColor Green
}

Write-Host "[+] Done. Original OpenAI Codex installation was never modified." -ForegroundColor Cyan
