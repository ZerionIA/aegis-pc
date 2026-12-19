param(
    [Parameter(Mandatory=$true)][string]$Version,
    [Parameter(Mandatory=$true)][string]$Sha256,
    [string]$OutputDir = "artifacts/manifests"
)
$ErrorActionPreference = 'Stop'
$hashUpper = $Sha256.Trim().ToUpperInvariant()
$hashLower = $Sha256.Trim().ToLowerInvariant()
$setupName = "Aegis-$Version-Setup.exe"
$tag = "v$Version"
$installerUrl = "https://github.com/ZerionIA/aegis-pc/releases/download/$tag/$setupName"
$releaseDate = (Get-Date).ToUniversalTime().ToString("yyyy-MM-dd")

$wingetDir = Join-Path $OutputDir "winget/z/ZerionIA/Aegis/$Version"
$scoopDir = Join-Path $OutputDir "scoop"
New-Item -ItemType Directory -Force $wingetDir | Out-Null
New-Item -ItemType Directory -Force $scoopDir | Out-Null

@"
PackageIdentifier: ZerionIA.Aegis
PackageVersion: $Version
DefaultLocale: en-US
ManifestType: version
ManifestVersion: 1.6.0
"@ | Set-Content (Join-Path $wingetDir "ZerionIA.Aegis.yaml") -Encoding utf8

@"
PackageIdentifier: ZerionIA.Aegis
PackageVersion: $Version
InstallerLocale: en-US
Platform:
- Windows.Desktop
MinimumOSVersion: 10.0.19041.0
InstallerType: nullsoft
Scope: user
InstallModes:
- interactive
- silent
UpgradeBehavior: install
ReleaseDate: $releaseDate
Installers:
- Architecture: x64
  InstallerUrl: $installerUrl
  InstallerSha256: $hashUpper
ManifestType: installer
ManifestVersion: 1.6.0
"@ | Set-Content (Join-Path $wingetDir "ZerionIA.Aegis.installer.yaml") -Encoding utf8

@"
PackageIdentifier: ZerionIA.Aegis
PackageVersion: $Version
PackageLocale: en-US
Publisher: Zerionia
PublisherUrl: https://zerionia.com
PublisherSupportUrl: https://github.com/ZerionIA/aegis-pc/issues
PrivacyUrl: https://github.com/ZerionIA/aegis-pc/blob/main/PRIVACY.md
Author: Zerionia
PackageName: Aegis PC Monitor
PackageUrl: https://zerionia.com/apps/aegis
License: MIT
LicenseUrl: https://github.com/ZerionIA/aegis-pc/blob/main/LICENSE
ShortDescription: Free, open-source Windows PC hardware monitor, customizable live FPS game HUD, and session analyzer.
Description: >-
  Aegis is a lightweight, 100% local Windows hardware monitoring app built with .NET and WPF.
  Features a passive click-through in-game HUD, live FPS and 1% low via Intel PresentMon (ETW, no DLL injection),
  50+ auto-detected games, Ctrl+Alt+F8 stutter markers, extended SSD/NVMe & fan sensors, and shareable PNG session cards.
Moniker: aegis
Tags:
- hardware-monitoring
- fps
- hud
- overlay
- gaming
- pc-monitor
- open-source
ReleaseNotesUrl: https://github.com/ZerionIA/aegis-pc/releases/tag/$tag
ManifestType: defaultLocale
ManifestVersion: 1.6.0
"@ | Set-Content (Join-Path $wingetDir "ZerionIA.Aegis.locale.en-US.yaml") -Encoding utf8

@"
PackageIdentifier: ZerionIA.Aegis
PackageVersion: $Version
PackageLocale: fr-FR
Publisher: Zerionia
PublisherUrl: https://zerionia.com
PublisherSupportUrl: https://github.com/ZerionIA/aegis-pc/issues
PrivacyUrl: https://github.com/ZerionIA/aegis-pc/blob/main/PRIVACY.md
Author: Zerionia
PackageName: Aegis PC Monitor
PackageUrl: https://zerionia.com/apps/aegis
License: MIT
LicenseUrl: https://github.com/ZerionIA/aegis-pc/blob/main/LICENSE
ShortDescription: Monitoring PC Windows gratuit et open source : HUD en jeu personnalisable, FPS en direct et bilans de session.
Tags:
- monitoring
- gaming
- fps
- hud
- open-source
ReleaseNotesUrl: https://github.com/ZerionIA/aegis-pc/releases/tag/$tag
ManifestType: locale
ManifestVersion: 1.6.0
"@ | Set-Content (Join-Path $wingetDir "ZerionIA.Aegis.locale.fr-FR.yaml") -Encoding utf8

@"
{
    "version": "$Version",
    "description": "Free, open-source Windows PC hardware monitor, customizable live FPS game HUD, and session analyzer.",
    "homepage": "https://zerionia.com/apps/aegis",
    "license": "MIT",
    "architecture": {
        "64bit": {
            "url": "$installerUrl",
            "hash": "$hashLower"
        }
    },
    "installer": {
        "args": ["/S"]
    },
    "uninstaller": {
        "file": "Uninstall.exe",
        "args": ["/S"]
    },
    "checkver": {
        "github": "https://github.com/ZerionIA/aegis-pc"
    },
    "autoupdate": {
        "architecture": {
            "64bit": {
                "url": "https://github.com/ZerionIA/aegis-pc/releases/download/v`$version/Aegis-`$version-Setup.exe"
            }
        },
        "hash": {
            "url": "`$baseurl/SHA256SUMS.txt"
        }
    }
}
"@ | Set-Content (Join-Path $scoopDir "aegis.json") -Encoding utf8

Write-Output "Generated Winget and Scoop manifests for Aegis $Version in $OutputDir"
