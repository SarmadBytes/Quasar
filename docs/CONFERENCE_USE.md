# Conference and lab use

Quasar in this fork is an **authorized conference / lab demonstration platform**. It is not a product for covert administration of machines you do not own.

## Rules

- Use only on systems you own or have written permission to control (your demo VMs, a conference lab VLAN).
- Do not point a client at a host on the public internet during a talk unless that host is your dedicated lab C2.
- Do not enable install, startup persistence, hidden files, keylogger, or credential recovery on a public stage.
- Never commit `quasar.p12`, `settings.xml` with secrets, or built client binaries.

## Public demo profile (default)

The builder **Conference PoC preset** sets:

- Host `127.0.0.1:4782` (change to your lab IP if the operator and client are different VMs)
- Attended mode (tray icon visible)
- Install, startup, hide flags, and keylogger **off**

Public client builds **do not compile** keylogger capture, credential recovery, stealth attributes, or Zone.Identifier stripping unless you opt in at compile time (closed workshop only):

```text
msbuild Quasar.Client/Quasar.Client.csproj /p:Configuration=Release /p:EnableRedModules=true
```

Do not improve those modules. They exist only so a closed workshop can show historical RAT behavior.

## Consent

In attended mode the lab user must click **Yes** before remote desktop, remote shell, or file manager start. Unattended mode auto-grants consent and is for closed workshops, not the main stage.

## Listener and reverse proxy

- Prefer binding the operator listener to a lab address. Set **Bind address** in Settings (empty = all interfaces). For a single-laptop demo use `127.0.0.1`.
- Default listen port is **4782**.
- The SOCKS reverse proxy (default **3128**) has **no authentication**. Do not expose it on a conference LAN. Leave it unused on stage.

## Certificates

- Release server requires `quasar.p12`. Create it from the certificate dialog and set a **non-empty PKCS#12 password**.
- The password is stored with Windows DPAPI in `settings.xml` (`CertificatePasswordProtected`). It is not portable across machines or user accounts.
- Back up the PFX offline. Losing it means existing Release clients cannot be trusted/replaced with a new CA.
- `*.p12` is gitignored. Debug builds use a dummy certificate and skip pinning — Debug is localhost testing only.

## Suggested 10-minute happy path

1. Build **Debug** Server and Client (Visual Studio or `dotnet build`).
2. Start `Quasar.exe`. Read the authorized-use dialog.
3. Start listening on `4782`.
4. Start `Client.exe` on the same machine (Debug hosts `localhost:4782`).
5. Confirm the tray icon shows a connection.
6. Open Remote Desktop → the lab UI prompts for consent → Accept → Start.
7. Open File Manager → consent → list a folder.
8. Disconnect the client. Confirm the tray shows reconnecting, then reconnect or exit.

Tag a known-good tree before each event: `poc-YYYY`.
