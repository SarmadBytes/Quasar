# Quasar Conference PoC Modernization

## Summary

This repo is upstream **Quasar 1.4.0** (MaxXor, last meaningful work ~2020) plus a small password-recovery/file-transfer delta. It still builds as four .NET Windows projects: [Quasar.Server](Quasar.Server/Quasar.Server.csproj) (operator console + builder), [Quasar.Client](Quasar.Client/Quasar.Client.csproj) (reverse-connect agent), [Quasar.Common](Quasar.Common/Quasar.Common.csproj) (TLS + protobuf protocol), and thin tests.

**Goal:** keep a **permanent, repeatable conference PoC** that you can demo for years: it must compile on current Visual Studio, survive a live talk, look intentional (attended/consent), and be safe enough to run in a lab without becoming a better covert implant.

**Recommended product framing:** authorized remote-admin / red-vs-blue training appliance, not a stealth RAT. Public demos use attended mode, consent prompts, localhost or lab C2, and harvesting/stealth **off**. Closed workshops may enable original modules behind an explicit compile/runtime flag — we will not improve those modules’ effectiveness.

This document is the working plan. Implementation follows the phases below.

---

## What I can help with

- Make the 2020 tree build and run on current Windows / VS / .NET.
- Reliability for live demos: reconnect, error handling, tests around protocol and handlers.
- Operator UX (WinForms cleanup now; WPF or web console later).
- Lab safety: operator auth, audit log, attended-by-default, consent UI (already on [ROADMAP.md](ROADMAP.md)).
- Protocol documentation and a stable message registry (today [TypeRegistry](Quasar.Common/Messages/TypeRegistry.cs) indexes types by reflection order).
- CI (replace AppVeyor), demo scripts, and blue-team companion material (high-level detections, lab IOCs).
- Optional later: .NET 8 Windows retarget, plugin host, documented reverse-proxy, CLI listener.

## What I will not help with

- AV/EDR evasion, packing, FUD builder tricks, process injection, AMSI/ETW tampering.
- Expanding keylogger, browser/FTP password recovery, stealth install, or covert persistence.
- Exploit PoCs, unauthorized-access playbooks, or “how to use this against machines you do not own.”

---

## Current-state constraints (why phases exist)

- Originally targeted **net452** + WinForms; [appveyor.yml](appveyor.yml) is VS2019-era. Phase 1 retargets **net472**.
- README still claims QuickLZ; transport is TLS 1.2 + protobuf; desktop is JPEG ([UnsafeStreamCodec](Quasar.Common/Video)).
- Trust root is `quasar.p12` with an **empty password**; debug skips cert pin and identification signature ([QuasarServer.IdentifyClient](Quasar.Server/Networking/QuasarServer.cs), [Client.ValidateServerCertificate](Quasar.Client/Networking/Client.cs)).
- Client settings are IL-patched by [ClientBuilder](Quasar.Server/Build/ClientBuilder.cs) (Mono.Cecil).
- Tests cover almost none of the protocol ([Quasar.Common.Tests](Quasar.Common.Tests)).
- Crash restart via hidden batch ([Program.cs](Quasar.Client/Program.cs)) is demo-fragile.

```mermaid
flowchart LR
  subgraph today [Today]
    FrmMain --> QuasarServer
    QuasarServer -->|"TLS plus protobuf"| QuasarClient
    QuasarClient --> Handlers
  end
  subgraph target [Conference target]
    Console[OperatorConsole] --> Auth[OperatorAuth]
    Auth --> Listener
    Listener -->|"same protocol plus consent"| Agent
    Agent --> AttendedUI[AttendedClientUI]
    Listener --> AuditLog
  end
```

---

## Phase 0 — Ethics, lab safety, and PoC contract (do this first)

**Outcome:** a demo you are willing to show on a conference stage without looking like malware ops.

- Document in Plan.md / README: authorized lab and conference use only; no third-party systems.
- **Attended-by-default:** invert [Settings.UNATTENDEDMODE](Quasar.Client/Config/Settings.cs) so public builds show a tray icon and connection state (roadmap “basic client GUI”).
- **Consent prompts** before remote desktop, shell, and file access (TeamViewer-style; already listed in ROADMAP).
- **Public-demo profile:** `INSTALL=false`, `STARTUP=false`, `ENABLELOGGER=false`, hide flags off; builder defaults to this profile.
- **Gate, do not enhance:** keylogger, password recovery, stealth attributes, Zone.Identifier strip — keep code for closed workshops behind `#if RED_MODULES` or a builder checkbox that defaults off; no new browsers, no better decryptors.
- Lab bind: prefer listen on lab interface; document that reverse proxy ([ReverseProxyServer](Quasar.Server/ReverseProxy/ReverseProxyServer.cs)) is unauthenticated today and must not be exposed on a conference LAN without a later auth task.
- Protect `quasar.p12` (password on PKCS#12, never commit the PFX).

**Deliverable:** `docs/CONFERENCE_USE.md` + builder “Conference PoC” preset.

---

## Phase 1 — Build, toolchain, and CI (unblock every later phase)

**Outcome:** clone → restore → build Debug/Release on VS 2022/2026.

- Retarget **net472** first (lowest-risk Windows compatibility; still WinForms). Defer net8 to Phase 5.
- Replace [appveyor.yml](appveyor.yml) with GitHub Actions (or equivalent): `dotnet`/`msbuild`, Debug+Release, tests, artifacts from `bin/`.
- Pin NuGet versions; restore ILRepack, Mono.Cecil, protobuf-net, BouncyCastle on a clean agent.
- Fix README QuickLZ / webcam lies; document Debug vs Release client ([README.md](README.md) “Building a client”).
- Add `.editorconfig` and a minimal analyzers set; do not mass-reformat (CONTRIBUTING forbids drive-by style PRs — land format as its own explicit commit if you want it).

**Success:** CI green on `master`; a speaker can build Server + Debug client in under 10 minutes.

---

## Phase 2 — Live-demo reliability

**Outcome:** a 30–45 minute talk does not die on reconnect, exceptions, or a minimized RD window.

- Replace silent `catch` in networking/proxy with logged failures (file or demo console).
- Fix known demo killers already in tree: RD minimize ([FrmRemoteDesktop](Quasar.Server/Forms/FrmRemoteDesktop.cs)), disconnect TODOs on reverse proxy / password form / remote execution.
- Reconnect: jitter already exists in [QuasarClient.ConnectLoop](Quasar.Client/Networking/QuasarClient.cs); add visible “reconnecting” on both sides; avoid object reuse TODOs (`Client` / `QuasarClient`).
- Crash policy: for PoC, prefer a visible error over hidden batch restart in [Quasar.Client/Program.cs](Quasar.Client/Program.cs).
- Cap message size / harden framing (5 MB limit is already there; log oversize instead of dying quietly).
- Stabilize protobuf subtype IDs: replace reflection-order [TypeRegistry](Quasar.Common/Messages/TypeRegistry.cs) with an explicit map so Server/Client never drift mid-talk.

**Tests to add (highest ROI):** handshake accept/reject, length-prefix roundtrip, file chunk >2 GB offset math ([FileSplit](Quasar.Common/IO/FileSplit.cs)), settings encrypt/decrypt.

---

## Phase 3 — Protocol documentation (conference-grade)

**Outcome:** slides and a wiki page that match the code.

- Document wire format: TLS 1.2, 4-byte LE length, protobuf `IMessage`.
- Document handshake: pin → `ClientIdentification` → RSA verify → `ClientIdentificationResult` ([QuasarServer.OnClientRead](Quasar.Server/Networking/QuasarServer.cs)).
- Message catalog from [Quasar.Common/Messages](Quasar.Common/Messages) (note `DoWebcamStop` is an orphan).
- Sequence diagrams for desktop, file transfer, reverse proxy.
- This also unblocks a future non-C# client (ROADMAP “transparent protocol”) without writing one yet.

**Deliverable:** `docs/PROTOCOL.md`.

---

## Phase 4 — Operator UX (WinForms, incremental)

**Outcome:** a console that looks acceptable on a projector.

- Main list: DPI, column persist, connection quality, last-seen, attended/consent state.
- Remote desktop: hardware-friendlier drawing where possible; keep WinForms in this phase (WPF is Phase 5+).
- Builder: Conference preset; warn if logger/install/startup enabled; refuse empty PFX password.
- Settings: no plaintext No-IP password in [settings.xml](Quasar.Server/Models/Settings.cs) (DPAPI or OS secret store).
- About/disclaimer splash: “Authorized lab use only.”

---

## Phase 5 — Platform modernization (.NET 8 Windows)

**Outcome:** long-term maintainability without a full rewrite on day one.

- Retarget Server/Client/Common to **net8.0-windows** (WinForms still supported).
- Replace `RSACryptoServiceProvider` / obsolete cert APIs; keep TLS 1.2+ (prefer 1.3 where the OS allows).
- Revisit ILRepack vs `PublishSingleFile`.
- Keep Mono.Cecil builder or move settings out of IL (JSON sidecar + signature) — sidecar is easier to explain on stage and easier to rotate for each event.
- Expand tests; optional WPF remote-desktop view if WinForms painting stays a bottleneck.

**Risk:** P/Invoke and unsafe JPEG codec ([AllowUnsafeBlocks](Quasar.Common/Quasar.Common.csproj)) need a Windows-only TFM and smoke tests.

---

## Phase 6 — Roadmap items that help conferences (after the stack is modern)

Pick based on the talk, not all at once:

- **CLI listener** — headless C2 for a second demo box (ROADMAP).
- **Web operator UI** — easier on mixed attendee laptops; larger security surface (auth, CSRF, bind localhost).
- **Cross-platform agent** — only if you need Linux/macOS victims in the lab; large effort; do not start before Phase 5.
- **Windows service install** — skip for public PoC (looks like persistence malware). Fine as a documented workshop-only flag later.
- **Permissioned clients** — useful for a two-operator demo; not urgent.

---

## Phase 7 — Plugin host (optional)

v1.4.0 changelog mentions under-the-hood plugin work that never shipped. For conferences, plugins should load **signed, allowlisted** assemblies for extra demo modules (e.g. a fake “inventory” plugin), not arbitrary payloads. Requires the stable type registry from Phase 2.

---

## Phase 8 — Blue-team companion (high conference value)

If the talk is detection/response, ship a **sibling** `docs/DETECTION.md` (high-level, no exploit steps):

- Mutex pattern, typical Run-key/task names, TLS to a private CA, protobuf after identify, AppData log dir shape.
- Lab YARA/Sigma **for the unmodified PoC build** so SOC talks have artifacts.
- Explicitly: do not include bypass guidance.

---

## Phase 9 — Conference kit

- Scripted 10-minute happy path: listen → Debug client on localhost → desktop → file list → disconnect.
- Snapshot VM pair (operator + victim) with a lab PFX.
- Checklist: firewall, port 4782, dummy cert vs real PFX, attended UI visible to the audience.
- Freeze a `poc-YYYY` tag before each event so last year’s demo still builds.

---

## Suggested execution order for the first month of work

1. Land [Plan.md](Plan.md) (this document).
2. Phase 0 public-demo defaults + disclaimer docs.
3. Phase 1 net472 + CI + README truth.
4. Phase 2 handshake tests + reconnect UX + stop hidden crash-loop for PoC builds.
5. Phase 3 protocol doc for your slide deck.

Do not start net8, web UI, or plugins until 1–4 are boringly solid.

---

## Risks

- Shipping a public fork that is easier to build also makes abuse easier — mitigate with attended defaults, no stealth, no harvest in Release PoC, and a loud license/disclaimer.
- net452 will keep rotting; Phase 1 is a bridge, Phase 5 is the real shelf life.
- Builder IL patching is brittle on new compilers — Phase 5 sidecar config avoids a bad live surprise.
