# Quasar protocol (conference PoC)

This document matches the code in `Quasar.Common` after the conference modernization. It is the slide-deck source for the wire format. Both Server and Client must use the same build; protobuf subtype tags are a **stable explicit list** in [`TypeRegistry.KnownMessageTypes`](../Quasar.Common/Messages/TypeRegistry.cs). Append new types at the **end** of that array only.

## Transport

```
TCP (IPv4 or dual-stack IPv6)
  └── TLS 1.2 (server certificate; no client certificate)
        └── frames
```

- Default listen port: **4782**
- Optional bind address (empty = all interfaces)
- TCP keep-alive: 25s / 25s
- Server backlog: 1000

### TLS trust

Release clients **pin** the embedded server certificate (`X509Certificate.Equals`). Debug clients skip validation (localhost only).

The operator CA lives in `quasar.p12` (password-protected PKCS#12). The builder embeds the **public** cert and an RSA-SHA256 signature of `SHA256(UTF8(cert thumbprint))`.

## Frame format

Inside TLS, each message is:

```
[int32 little-endian payload length][protobuf-net body]
```

| Field | Size | Notes |
|-------|------|--------|
| Length | 4 bytes | Size of the protobuf body only, little-endian |
| Body | `length` bytes | `Serializer.Serialize` / `Deserialize` of `IMessage` |
| Max length | 5,242,880 bytes (5 MB) | See `ProtocolConstants.MaxMessageSize` |
| Recv buffer | 16 KiB | Assembly of frames is a header→payload state machine |

Invalid or oversized lengths disconnect the socket and are logged to `%AppData%\QuasarPoC\quasar-poc.log`.

There is **no QuickLZ** (or other) transport compression. Remote desktop uses JPEG block-diff in `UnsafeStreamCodec`, not the TCP codec.

Application AES-256-CBC+HMAC (`Aes256`) encrypts **Release client settings** and optional keylog files. It is not a second layer on every frame.

## Handshake

```mermaid
sequenceDiagram
  participant C as Client
  participant S as Server
  C->>S: TCP connect
  C->>S: TLS 1.2 ClientHello / pin cert
  C->>S: ClientIdentification
  Note over S: Id length 64, RSA verify signature
  S->>C: ClientIdentificationResult Result=true
  Note over C,S: other IMessage types allowed
```

1. Client connects outbound (reverse connect). Hosts rotate via `HostsManager`.
2. TLS completes. Release client compares the peer cert to `Settings.SERVERCERTIFICATE`.
3. Client sends `ClientIdentification` immediately (`QuasarClient.OnClientState`).
4. Until identified, the server accepts **only** `ClientIdentification`. Anything else disconnects (`QuasarServer.OnClientRead`).
5. `HandshakeRules.IsValidClientId`: `Id` must be 64 characters (SHA-256 hex of CPU + motherboard + BIOS manufacturer).
6. Release: verify `Signature` with the server cert public key over `SHA256(UTF8(EncryptionKey))`. Debug: skip verify.
7. Success: `client.Identified = true`, send `ClientIdentificationResult { Result = true }`, raise connected.
8. Client waits for that result before dispatching other messages.

## Consent (attended PoC)

Before remote desktop, remote shell, or file manager, the server sends `AskConsent` (`RequestId`, `ConsentFeature`). The attended client shows a Yes/No dialog and replies `AskConsentResponse`. Unattended mode auto-grants. Timeout: 60 seconds.

## Message catalog

Infrastructure types are not on the wire: `IMessage`, `IMessageProcessor`, `MessageHandler`, `MessageProcessorBase`, `TypeRegistry`, `HandshakeRules`.

| Group | Messages |
|-------|----------|
| Handshake | `ClientIdentification`, `ClientIdentificationResult` |
| Consent | `AskConsent`, `AskConsentResponse` |
| Status | `SetStatus`, `SetUserStatus`, `SetStatusFileManager` |
| Lifecycle | `DoClientDisconnect`, `DoClientReconnect`, `DoClientUninstall`, `DoAskElevate`, `DoShutdownAction` |
| Desktop / input | `GetDesktop`, `GetDesktopResponse`, `GetMonitors`, `GetMonitorsResponse`, `DoMouseEvent`, `DoKeyboardEvent` |
| Files | `GetDrives`, `GetDrivesResponse`, `GetDirectory`, `GetDirectoryResponse`, `FileTransferRequest`, `FileTransferChunk`, `FileTransferCancel`, `FileTransferComplete`, `DoPathDelete`, `DoPathRename` |
| Shell | `DoShellExecute`, `DoShellExecuteResponse` |
| Processes | `GetProcesses`, `GetProcessesResponse`, `DoProcessStart`, `DoProcessEnd`, `DoProcessResponse` |
| TCP table | `GetConnections`, `GetConnectionsResponse`, `DoCloseConnection` |
| Registry | `DoLoadRegistryKey`, `GetRegistryKeysResponse`, CRUD key/value + responses |
| Startup | `GetStartupItems`, `GetStartupItemsResponse`, `DoStartupItemAdd`, `DoStartupItemRemove` |
| Sysinfo | `GetSystemInfo`, `GetSystemInfoResponse` |
| Closed-workshop | `GetPasswords`, `GetPasswordsResponse`, `GetKeyloggerLogsDirectory`, `GetKeyloggerLogsDirectoryResponse` |
| UI | `DoShowMessageBox`, `DoVisitWebsite` |
| Reverse proxy | `ReverseProxyConnect`, `ReverseProxyConnectResponse`, `ReverseProxyData`, `ReverseProxyDisconnect` |
| Orphan | `DoWebcamStop` (no webcam handler in this tree) |

Dispatch: `MessageHandler` runs every registered `IMessageProcessor` where `CanExecute(msg)` and `CanExecuteFrom(sender)`.

## Feature sequences

### Remote desktop

```mermaid
sequenceDiagram
  participant O as Operator UI
  participant S as Server
  participant C as Client
  O->>C: AskConsent RemoteDesktop
  C->>O: AskConsentResponse
  O->>C: GetMonitors
  C->>O: GetMonitorsResponse
  loop while streaming
    O->>C: GetDesktop
    C->>O: GetDesktopResponse JPEG
    O->>C: DoMouseEvent / DoKeyboardEvent
  end
```

### File transfer

Chunks are 65,535 bytes (`FileSplit.MaxChunkSize`). `FileSize` is `long` (files larger than 2 GB). At most two concurrent transfers on the client.

```mermaid
sequenceDiagram
  participant S as Server
  participant C as Client
  S->>C: FileTransferRequest
  loop until EOF
    C->>S: FileTransferChunk offset plus data
  end
  C->>S: FileTransferComplete
```

Upload is the reverse: server sends chunks with `SendBlocking`.

### Reverse proxy

The operator listens locally (default **3128**, no SOCKS auth). Incoming SOCKS5 / HTTP CONNECT is forwarded as `ReverseProxyConnect`; payload as `ReverseProxyData`. Do not expose this port on a conference LAN.

## Debug vs Release

| | Debug | Release |
|--|-------|---------|
| Client hosts | `localhost:4782` | Builder-encrypted host list |
| Cert pin | skipped | required |
| Identification signature | skipped | required |
| Settings | plaintext in `Settings.cs` | AES with cert thumbprint |
| Builder | disabled in UI | patches `client.bin` via Mono.Cecil |

See also [CONFERENCE_USE.md](CONFERENCE_USE.md) and [Plan.md](../Plan.md).
