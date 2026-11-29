# Link-install script: create/refresh directory links so the game loads the
# mod DIRECTLY from this project - no copying, no deploy step.
#   Mods\Better Leader and Moral Guide\About          -> junction -> <project>\About
#   Mods\Better Leader and Moral Guide\1.7            -> junction -> <project>\1.7
#   Mods\Better Leader and Moral Guide\LoadFolders.xml -> hardlink -> <project>\LoadFolders.xml
# Usage: powershell -NoProfile -File tools/link-install.ps1
# NOTE: keep this file ASCII-only (PowerShell 5.1 reads no-BOM UTF-8 as ANSI).
# NOTE: building while the game is running will fail (the game locks the DLL
# through the link) - close RimWorld before `dotnet build`.

$src = $PSScriptRoot | Split-Path
$dst = "D:\Steam\steamapps\common\RimWorld\Mods\Better Leader and Moral Guide"

if (-not (Test-Path $dst)) { New-Item -ItemType Directory -Path $dst | Out-Null }

function Ensure-Link($linkPath, $targetPath, $kind) {
    if (Test-Path $linkPath) { Write-Host "exists: $linkPath" ; return }
    if ($kind -eq "J") { cmd /c mklink /J "$linkPath" "$targetPath" | Out-Host }
    else { cmd /c mklink /H "$linkPath" "$targetPath" | Out-Host }
}

Ensure-Link "$dst\About" "$src\About" "J"
Ensure-Link "$dst\1.7" "$src\1.7" "J"
Ensure-Link "$dst\LoadFolders.xml" "$src\LoadFolders.xml" "H"

Write-Host "Link install OK -> $dst (game now loads the project directly)" -ForegroundColor Green
