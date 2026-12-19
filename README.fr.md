<div align="center">

<img src="marketing/aegis-site-banner.png" alt="Aegis PC Monitor — Monitoring Windows gratuit, open-source et HUD en jeu" width="100%" />

# Aegis PC Monitor

**Votre PC, en clair.**  
Monitoring matériel Windows gratuit, léger et open source, avec HUD personnalisable en jeu, FPS en direct et cartes de bilan partageables.  
**Sans compte. Sans publicité. Sans bloatware. Sans assistant IA. 100 % local.**

[![Dernière version](https://img.shields.io/github/v/release/ZerionIA/aegis-pc?include_prereleases&style=flat-square&color=c1f68b)](https://github.com/ZerionIA/aegis-pc/releases)
[![Téléchargements](https://img.shields.io/github/downloads/ZerionIA/aegis-pc/total?style=flat-square&color=52daee)](https://github.com/ZerionIA/aegis-pc/releases)
[![Build CI](https://img.shields.io/github/actions/workflow/status/ZerionIA/aegis-pc/ci.yml?style=flat-square&label=build)](https://github.com/ZerionIA/aegis-pc/actions/workflows/ci.yml)
[![Licence : MIT](https://img.shields.io/badge/licence-MIT-blue?style=flat-square)](LICENSE)

**[Télécharger l’installateur Windows (.exe)](https://zerionia.com/apps/aegis/download)** · **[Site officiel](https://zerionia.com/apps/aegis)** · **[English README](README.md)** · **[Signaler un problème](https://github.com/ZerionIA/aegis-pc/issues)**

</div>

---

## Pourquoi Aegis ?

* **HUD discret et personnalisable** : sans bordure, clics traversants, sans prise de focus. Choisissez entre **barre horizontale** ou **bloc vertical compact**, 6 positions, opacité, taille, et couleurs adaptées au thème (`Forêt`, `Minuit`, `Clair`).
* **FPS et 1% low en direct** : flux temps réel via **Intel PresentMon 2.6.0** (ETW, sans injection DLL), avec bilan complet à la fin de la partie (`FPS moyens`, `1% low`, `p99 ms`).
* **Métriques au choix sur le HUD** : FPS, CPU %, GPU %, RAM %, VRAM, CPU °C, GPU °C, SSD/NVMe °C et puissance CPU/GPU (W).
* **50+ jeux reconnus automatiquement + ajout en 1 clic** : League of Legends *(distingue le client LoL de la vraie partie)*, CS2, VALORANT, Fortnite, Apex, Elden Ring, Cyberpunk 2077, Marvel Rivals, Helldivers 2, PoE 2, Warzone, etc., plus un sélecteur direct des fenêtres ouvertes.
* **Marqueur de saccade `Ctrl+Alt+F8`** : notez instantanément un lag en pleine partie pour le retrouver sur la courbe.
* **Cartes de session PNG partageables (1200×630)** : exportez un visuel propre prêt pour Discord, Reddit ou X, en plus des exports **CSV** (protégés contre l’injection de formules) et **rapports HTML avec graphique SVG**.
* **Capteurs étendus** : CPU, GPU, RAM, températures SSD/NVMe, ventilateurs et carte mère via **LibreHardwareMonitor** + pilote officiel signé **PawnIO 2.2.0** inclus.
* **Respect total de la vie privée** : aucune synchro cloud, aucune pub, aucun compte. Le compteur d’usage anonyme est **strictement facultatif et désactivé par défaut** ([PRIVACY.md](PRIVACY.md)).

---

## Installation

1. Téléchargez l’installateur complet **`Aegis-x.y.z-Setup.exe`** depuis **[zerionia.com/apps/aegis/download](https://zerionia.com/apps/aegis/download)** ou **[GitHub Releases](https://github.com/ZerionIA/aegis-pc/releases)**.
2. Le runtime `.NET 10`, `PresentMon 2.6.0` et l’installateur signé de `PawnIO 2.2.0` sont intégrés.
3. Pour jouer (notamment sur LoL), privilégiez **Sans bordure** ou **Fenêtré** afin que le HUD externe passif reste toujours visible.

> **Note SmartScreen** : tant que la signature Authenticode open source n’est pas finalisée (voir [docs/CODE-SIGNING.md](docs/CODE-SIGNING.md)), Windows peut afficher un avertissement éditeur inconnu. Vérifiez la provenance et `SHA256SUMS.txt`. Aegis ne demande jamais de désactiver une protection Windows.

---

## Construire depuis les sources

Prérequis : **Windows x64**, **SDK .NET 10.0.401**, **NSIS 3** pour l’installateur.

```powershell
./scripts/build.ps1
./scripts/package.ps1 -Dotnet dotnet -Makensis 'C:/Program Files (x86)/NSIS/makensis.exe'
```

## Liens utiles

* [Guide de prise en main](docs/PRISE-EN-MAIN.md) · [Comparatif](docs/COMPARATIF.md) · [Historique](CHANGELOG.md)
* [Confidentialité](PRIVACY.md) · [Sécurité](SECURITY.md) · [Feuille de route signature de code](docs/CODE-SIGNING.md) · [Kit de lancement](marketing/LAUNCH-KIT.md)
* Studio **[Zerionia](https://zerionia.com)** · [@ZerioniaHQ](https://x.com/ZerioniaHQ) · `contact@zerionia.com` · Licence **[MIT](LICENSE)**
