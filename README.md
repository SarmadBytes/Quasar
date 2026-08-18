# Quasar

[![License](https://img.shields.io/github/license/quasar/Quasar.svg)](LICENSE)

**Conference / lab PoC fork of Quasar** — a Windows remote-administration tool used here as an **authorized demonstration and training appliance**, not as a stealth RAT.

This tree is based on upstream Quasar **1.4.0** (MaxXor) plus conference-oriented hardening: attended-by-default, consent prompts, public-demo builder preset, net472, GitHub Actions, a stable protobuf type map, and protocol docs.

**Authorized lab and conference use only.** Do not connect to machines you do not own. See [docs/CONFERENCE_USE.md](docs/CONFERENCE_USE.md) and [Plan.md](Plan.md).

## Screenshots

![remote-shell](Images/remote-shell.png)

![remote-desktop](Images/remote-desktop.png)

![remote-files](Images/remote-files.png)

## What this PoC demonstrates

* TCP + **TLS 1.2** (IPv4 and IPv6)
* Length-prefixed **protobuf-net** messages (no QuickLZ; README in upstream was stale)
* Remote desktop (JPEG frames), file manager, remote shell, registry, task manager
* Attended tray icon and **consent** before desktop / shell / files
* Reverse proxy (SOCKS5) — **unauthenticated**; keep it off conference Wi-Fi

Closed-workshop modules (keylogger, credential recovery, stealth install) are **off and not compiled** unless you set `EnableRedModules=true`. Do not expand them.

Webcam UI from older Quasar is not in this tree (`DoWebcamStop` is an unused leftover).

## Supported runtimes and operating systems

* **.NET Framework 4.7.2** (Visual Studio 2022 / 2026 with .NET desktop development)
* Windows 10 / 11 and current Windows Server (32- and 64-bit)
* Older clients: [upstream v1.3.0](https://github.com/quasar/Quasar/releases/tag/v1.3.0.0)

## Compiling

Open `Quasar.sln` in Visual Studio 2022+ **or**:

```bat
dotnet restore Quasar.sln
dotnet build Quasar.sln -c Debug
dotnet test Quasar.Common.Tests\Quasar.Common.Tests.csproj -c Debug
```

Restore NuGet packages if you use the IDE. Output is under `bin\`. CI is GitHub Actions (`.github/workflows/build.yml`).

## Building a client

| Build configuration | Usage | Description |
| ------------------- | ----- | ----------- |
| Debug | Laptop / localhost talk | Uses [Settings.cs](Quasar.Client/Config/Settings.cs) (`localhost:4782`, attended). Run `Client.exe` directly. |
| Release | Lab VMs | Start `Quasar.exe` and use the client builder. Click **Conference PoC preset** unless you are in a closed workshop. |

Release clients are IL-patched by the builder (`client.bin`). Protect `quasar.p12` with a password; the file is gitignored.

Closed workshop only:

```bat
msbuild Quasar.Client\Quasar.Client.csproj /p:Configuration=Release /p:EnableRedModules=true
```

## Documentation

* [Plan.md](Plan.md) — modernization phases
* [docs/CONFERENCE_USE.md](docs/CONFERENCE_USE.md) — stage rules and happy path
* [docs/PROTOCOL.md](docs/PROTOCOL.md) — TLS, framing, handshake, message catalog
* [ROADMAP.md](ROADMAP.md) — upstream ideas (web UI, net8, CLI) not all implemented

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). Prefer small, reviewable changes.

## License

Quasar is distributed under the [MIT License](LICENSE).  
Third-party licenses are located [here](Licenses).

Upstream: [github.com/quasar/Quasar](https://github.com/quasar/Quasar).
