# Aegis PC Monitor v1.0 — Turnkey Launch & Growth Kit

> Everything you need to launch **Aegis 1.0.0** and drive organic downloads across Reddit, X, TikTok / YouTube Shorts, Product Hunt, Hacker News, AlternativeTo, and PC creators.

---

## 0. Pre-Launch Checklist (15 minutes)

1. **Tag and publish `v1.0.0`** (non-prerelease!) so GitHub Actions builds the LZMA-compressed installer, `SHA256SUMS.txt`, and `aegis.json`.
2. **Update GitHub repo metadata** (English description + high-search topics):
   ```powershell
   gh repo edit ZerionIA/aegis-pc `
     --description "Free, open-source Windows PC hardware monitor, customizable live FPS game HUD (PresentMon ETW), and shareable session reports. No ads, no account." `
     --add-topic "fps,hud,overlay,presentmon,librehardwaremonitor,csharp,dotnet,windows11,pc-gaming"
   ```
3. **Record a 15-second native MP4/GIF** showing:
   - The sleek Aegis HUD bar at the top of a real game (e.g., League of Legends or CS2) showing live FPS + CPU/GPU °C.
   - Pressing `Ctrl+Alt+F8` to mark a stutter.
   - Opening Aegis and clicking **Export PNG Card** to reveal the 1200×630 summary card.
4. **Submit Winget PR** to `microsoft/winget-pkgs` using the generated manifests from `artifacts/manifests/winget/`.

---

## 1. Reddit Launch Posts (English — Native Video Attached!)

> **Rule of thumb:** Upload the 15-second demo clip **directly as a Reddit video** (never just a link post — native video gets 5–10× more reach), then put the GitHub & website links in the first comment. Wait 2–3 days between subreddits and respond personally to every comment.

### A) `r/pcmasterrace` & `r/pcgaming` (Show & Tell)
**Title:**
> I built a free, open-source Windows PC monitor & live FPS game HUD with zero ads, zero accounts, and zero DLL injection (C# / .NET 10 + PresentMon)

**Body / First Comment:**
> Hey everyone! I got tired of choosing between bloated RGB/vendor suites that require cloud accounts and clunky sensor tables with paywalled overlays, so I built **Aegis** — a lightweight, MIT-licensed native Windows monitor.
>
> **What’s inside v1.0:**
> - **Customizable passive HUD** (horizontal top bar or compact vertical corner block, click-through, never steals focus, adapts to 3 themes).
> - **Live FPS & 1% low via Intel PresentMon (ETW)** — no DLL injection or modifying game files.
> - **50+ auto-detected games + 1-click active window picker** (auto-records sessions and even ignores the League of Legends client until the actual match starts).
> - **Extended sensors** (CPU/GPU/RAM, VRAM, CPU/GPU power, NVMe/SSD temps, fans via LibreHardwareMonitor + officially signed PawnIO).
> - **`Ctrl+Alt+F8` stutter marker** + **1200×630 shareable PNG session cards** (plus CSV & SVG HTML reports).
> - **100% local**, MIT open source, no account, no ads, optional usage counter is OFF by default.
>
> **Honest caveats:** Because the HUD doesn't inject DLLs, use **Borderless / Windowed** mode in games (exclusive fullscreen can hide external overlays). The `.exe` installer isn't Authenticode-signed yet (applying for SignPath Foundation open-source signing — SHA-256 checksums and full source are right on GitHub).
>
> - GitHub (MIT): https://github.com/ZerionIA/aegis-pc
> - Website & Guide: https://zerionia.com/apps/aegis
>
> Would genuinely love brutal feedback on what sensors or HUD layouts you’d want next!

### B) `r/leagueoflegends` (Ultra-targeted angle!)
**Title:**
> I made a lightweight open-source HUD & session tracker that actually ignores the LoL client and only records real matches (+ live FPS & stutter markers)

**Body:**
> Most monitoring tools either don't know when a League match actually starts or record 40 minutes of you sitting in champion select / queue.
>
> I built **Aegis** (free, open-source, MIT) to handle League cleanly:
> - Detects `LeagueClientUx` as *"waiting for match"* without creating fake sessions, and automatically starts recording when `League of Legends.exe` launches.
> - Passive click-through top HUD bar (CPU, GPU, RAM, temps, live PresentMon FPS) — zero DLL injection, works cleanly in Borderless mode.
> - Press `Ctrl+Alt+F8` during a teamfight FPS drop to drop a marker on the graph and inspect whether CPU, GPU, RAM, or thermals spiked.
> - Export a clean PNG summary card of your match thermals & FPS to drop in Discord.
>
> Source & download: https://github.com/ZerionIA/aegis-pc (100% open source, zero memory reading, zero Vanguard/anti-cheat tampering).

### C) `r/opensource` & `r/software`
**Title:**
> Aegis 1.0 (MIT) — Open-source Windows hardware monitor, live PresentMon FPS HUD, and local session analyzer

*(Reuse the bullet points above, emphasizing the isolated unprivileged UI + separate collector pipe architecture, SQLite local storage, 100+ automated tests, and zero telemetry by default.)*

---

## 2. Short-Form Video Scripts (TikTok / YouTube Shorts / Instagram Reels)

### Script 1 — "Stop installing 3 bloated apps" (25 sec — FR & EN)
- **0–3s (Hook, fast cut to game HUD):**
  - *FR:* "Arrête d’installer 3 logiciels lourds avec un compte obligatoire juste pour voir tes FPS et tes températures en jeu."
  - *EN:* "Stop installing 3 bloated vendor apps that force a login just to see your FPS and temps in-game."
- **3–12s (Demo HUD live):**
  - *FR:* "J’ai codé **Aegis**, un monitoring Windows 100 % gratuit et open source. Un HUD ultra-propre en haut de ton écran : FPS en direct, 1% low, CPU, GPU, VRAM, SSD — sans injection DLL."
  - *EN:* "I built **Aegis**, a 100% free, open-source Windows monitor. Clean live HUD at the top of your screen: real-time FPS, 1% low, CPU, GPU, VRAM, SSD — zero DLL injection."
- **12–20s (Killer feature — Stutter marker + PNG Card):**
  - *FR:* "T’as un lag en pleine game ? `Ctrl+Alt+F8` pose un marqueur. À la fin, tu exportes ta carte bilan PNG prête pour Discord."
  - *EN:* "Hit a lag spike mid-game? Press `Ctrl+Alt+F8` to drop a marker. After the match, export a clean PNG summary card straight to Discord."
- **20–25s (CTA):**
  - *FR:* "Zéro compte, zéro pub, 100 % local. Lien sur GitHub et `zerionia.com/apps/aegis` en bio !"
  - *EN:* "No account, no ads, 100% local. Free on GitHub and `zerionia.com/apps/aegis` — link in bio!"

### Script 2 — "Le détail qui change tout sur LoL" (20 sec — FR)
- **Hook (0–3s):** "Pourquoi 99 % des trackers PC buggent sur League of Legends ?"
- **Body (3–15s):** "Parce qu’ils enregistrent ton client pendant que t’attends en file ! Aegis détecte le client LoL comme 'en attente' et lance le suivi uniquement quand la vraie partie démarre, avec un HUD discret en haut de l’écran."
- **CTA (15–20s):** "Gratuit et open source — teste Aegis 1.0 via le lien en bio."

### Script 3 — "Build in public / Dev flex" (25 sec — EN/FR)
- Show the clean C# / WPF codebase → show the live 1200×630 PNG session card export → show the 100+ green automated tests → *"Built an alternative to HWiNFO + Afterburner overlays in native .NET 10, open-source under MIT. Star it on GitHub!"*

---

## 3. X / Twitter Launch Thread (EN + FR)

### English Thread (`@ZerioniaHQ`)
**Tweet 1 (attach 15s HUD + PNG Card video):**
> Launching **Aegis 1.0** — a free, open-source Windows PC monitor & live FPS game HUD.
>
> - Customizable HUD (horizontal bar or compact block, 3 themes)
> - Live FPS & 1% low via Intel PresentMon (zero DLL injection)
> - 50+ auto-detected games + 1-click picker
> - Extended SSD/NVMe & fan sensors
> - Shareable PNG session cards
>
> 100% local. No account. No ads. MIT license.
> Download & code: https://zerionia.com/apps/aegis

**Tweet 2 (attach PNG Session Card example):**
> Felt a stutter mid-match? Hit `Ctrl+Alt+F8` to flag it on your timeline.
>
> After the game, inspect CPU/GPU/RAM spikes, compare sessions before/after a driver update, or export a 1200×630 PNG card for Discord.

**Tweet 3:**
> Built natively in C# / .NET 10 / WPF with an isolated collector process (unprivileged UI) and 100+ automated tests.
>
> GitHub: https://github.com/ZerionIA/aegis-pc
> Stars, issues & PRs welcome!

### Version française (`@ZerioniaHQ`)
> **Aegis 1.0 est disponible !** Monitoring PC Windows gratuit, léger et open source :
> - HUD personnalisable en jeu (barre horizontale ou bloc compact, 3 thèmes)
> - FPS et 1% low en direct via PresentMon (sans injection DLL)
> - 50+ jeux reconnus + ajout en 1 clic
> - Capteurs SSD/NVMe, VRAM, Watts et ventilateurs
> - Cartes de session PNG partageables sur Discord
>
> 100 % local, sans compte, sans pub, licence MIT.
> Télécharger : https://zerionia.com/apps/aegis · GitHub : https://github.com/ZerionIA/aegis-pc

---

## 4. Product Hunt & Hacker News (`Show HN`)

### Product Hunt
- **Tagline (≤60 chars):** `Open-source Windows PC monitor, live FPS HUD & session cards`
- **Topics:** `Open Source`, `Developer Tools`, `Gaming`, `Windows`, `Hardware`
- **Maker Comment:** Share why you stripped out bloat/AI/accounts to build a fast native WPF tool with honest hardware telemetry, ETW frame pacing, and shareable PNG cards.

### Hacker News (`Show HN`)
- **Title:** `Show HN: Aegis – Open-source Windows hardware monitor and PresentMon FPS HUD (C#/.NET 10)`
- **URL:** `https://github.com/ZerionIA/aegis-pc`
- **Comment:** Focus on technical engineering choices: isolated collector over `CurrentUserOnly` named pipe (unprivileged UI), PresentMon stdout streaming into a rolling 1% low window without DLL hooks, SQLite corrupt-DB quarantine, formula-safe CSV exports, and zero-telemetry-by-default privacy.

---

## 5. Software Directories (High-Intent SEO Backlinks)

Submit Aegis 1.0 to:
1. **[AlternativeTo](https://alternativeto.net/)** — List as a **Free & Open Source (MIT)** alternative to:
   - *HWiNFO*, *MSI Afterburner*, *NZXT CAM*, *AIDA64 Extreme*, *CapFrameX*, *RivaTuner Statistics Server (RTSS)*
2. **[MajorGeeks](https://www.majorgeeks.com/)** & **[Softpedia](https://www.softpedia.com/)** — Submit the official GitHub Release `.exe` + SHA-256.
3. **[Awesome Windows](https://github.com/Awesome-Windows/Awesome)** — Open a clean PR under *System Utilities / Monitoring*.

---

## 6. Micro-Creator Outreach Template (YouTube / Twitch Hardware & Gaming — 5k to 50k subs)

**Subject (FR):** Outil open-source gratuit pour tes vidéos Windows / Optimisation PC (Aegis 1.0)
> Salut [Prénom/Pseudo],
>
> Je suis tes vidéos sur [sujet récent de sa chaîne, ex: l'optimisation Windows / benchmarks GPU], super clair.
>
> Je viens de sortir **Aegis 1.0**, un outil Windows 100 % gratuit et open source (sans compte, sans pub) qui remplace les overlays lourds : HUD personnalisable avec FPS/1% low en direct via PresentMon (sans injection DLL), capteurs CPU/GPU/VRAM/NVMe, détection auto de 50+ jeux, marqueur de lag `Ctrl+Alt+F8` et export de carte PNG pour Discord.
>
> Si tu prépares une vidéo *"Top logiciels gratuits Windows"* ou *"Optimiser son PC gaming"*, n’hésite pas à le tester : https://zerionia.com/apps/aegis (code source complet sur GitHub : https://github.com/ZerionIA/aegis-pc).
>
> Aucun sponsoring attendu, juste ravi d’avoir ton avis d’expert si tu y jettes un œil !
> — [Ton prénom], Zerionia

**Subject (EN):** Free open-source PC monitor & live FPS HUD for your next Windows utilities video
> Hey [Name],
>
> Loved your recent video on [specific video topic].
>
> I just released **Aegis 1.0**, a lightweight, 100% free & MIT open-source Windows hardware monitor and in-game HUD (no account, no ads, no DLL injection). It streams live FPS & 1% low via Intel PresentMon, auto-tracks 50+ games, monitors CPU/GPU/VRAM/NVMe temps, and exports clean 1200×630 PNG session cards for Discord.
>
> If you ever cover underrated free Windows apps or PC gaming utilities, feel free to check it out: https://zerionia.com/apps/aegis (GitHub: https://github.com/ZerionIA/aegis-pc).
>
> Would love any honest feedback if you try it!
> — [Your Name], Zerionia
