# Code Signing & SmartScreen Elimination Roadmap

Unsigned Windows installers trigger **Microsoft Defender SmartScreen** (*"Windows protected your PC"*), which causes massive drop-off for first-time users. Here are the two best low-cost / free paths to eliminate SmartScreen for Aegis.

---

## Option 1 — SignPath Foundation (FREE for Open Source)

**[SignPath Foundation](https://signpath.org/)** provides **free Authenticode code signing certificates** (with instant SmartScreen reputation) to qualified open-source projects hosted on GitHub.

### Eligibility Checklist for `ZerionIA/aegis-pc`
- [x] OSI-approved license (`MIT`)
- [x] Public GitHub repository with reproducible CI build (`.github/workflows/release.yml`)
- [x] Published privacy & security policies (`PRIVACY.md`, `SECURITY.md`)
- [ ] Add a `Code Signing Policy` note in `SECURITY.md` stating:
  *"Free code signing provided by SignPath.io, certificate by SignPath Foundation."*
- [ ] Submit application at https://signpath.org/ (usually approved within 1–2 weeks once v1.0.0 is live with community activity).
- [ ] Integrate `signpath/github-action-submit-signing-request` into `.github/workflows/release.yml` to automatically sign `Aegis.exe`, `Aegis.Collector.exe`, `Aegis.Updater.exe`, and `Aegis-VERSION-Setup.exe`.

---

## Option 2 — Microsoft Store Packaging (MSIX, ~$19 One-Time)

Publishing Aegis on the **Microsoft Store** (individual developer account: ~$19 one-time fee, no annual renewal):
1. Microsoft **signs the MSIX package automatically** with its trusted Store certificate — **zero SmartScreen prompt**.
2. Automatic discoverability inside Windows 11's built-in Microsoft Store and via `winget install`.
3. Note: Keep the classic `.exe` installer on GitHub for users who prefer portable/unpacked installs or PawnIO full CPU setup directly in the wizard.

---

## Option 3 — Winget Community Repository (FREE, Do Immediately on v1.0.0)

Even before full Authenticode signing, submitting Aegis to **`microsoft/winget-pkgs`** boosts trust and lets users install with one command:

```powershell
# 1. Build & package v1.0.0 (automatically generates manifests under artifacts/manifests/winget/)
./scripts/package.ps1 -Dotnet dotnet -Makensis 'C:/Program Files (x86)/NSIS/makensis.exe'

# 2. Validate manifests locally
winget validate --manifest artifacts/manifests/winget/z/ZerionIA/Aegis/1.0.0

# 3. Submit PR to microsoft/winget-pkgs using wingetcreate or git
wingetcreate submit artifacts/manifests/winget/z/ZerionIA/Aegis/1.0.0
```
