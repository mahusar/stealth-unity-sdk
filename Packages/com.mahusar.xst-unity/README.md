# Stealth (XST) for Unity

Unity integration for the [Stealth (XST)](https://stealth.org) daemon, built on
[xst-dotnet](https://github.com/mahusar/xst-dotnet).

## Install

Package Manager → **Add package from git URL**:

```
https://github.com/mahusar/stealth-unity-sdk.git?path=/Packages/com.mahusar.xst-unity
```

Append `#v1.1.0` to pin a release instead of tracking the default branch.

`com.unity.nuget.newtonsoft-json` is a declared dependency and resolves
automatically. Requires Unity 2021.3 or newer.

## Use

Create a settings asset with **Create → Stealth XST → Settings**, then point the
connection at it. Credentials are passed at call time and never stored in the
asset.

```csharp
using Xst.Unity;

XstConnection.Configure(settings, "rpcuser", "rpcpassword");

decimal balance = await XstConnection.Client.GetBalanceAsync();
string  address = await XstConnection.Client.GetNewAddressAsync();
```

`XstConnection.Client` is the full `XstClient` from xst-dotnet — 103 typed RPC
wrappers, with `InvokeAsync` for the rest. This package does not re-wrap it.

Errors come back as typed exceptions. `XstErrors.Describe` turns one into the
short line you would show a user, carrying the daemon's own error code:

```csharp
try
{
    await XstConnection.Client.SendToAddressAsync(address, 1.5m);
}
catch (Exception ex)
{
    status.text = XstErrors.Describe(ex);
}
```

## What is in here

| | |
|---|---|
| `XstSettings` | Host, port, TLS, path and timeout, as a `ScriptableObject` |
| `XstConnection` | Owns one pooled `XstClient` for the play session |
| `XstErrors` | Typed exception to display string |
| `Xst.Rpc.dll` | The xst-dotnet client |

One client for the whole app. Do not construct your own — a client per call
exhausts sockets under load.

## Daemon setup

`StealthCoin.conf`:

```
rpcuser=yourusername
rpcpassword=alongrandompassword
rpcallowip=127.0.0.1
rpcbind=127.0.0.1
rpcport=46502
```

## Wallet app

The reference wallet UI is not part of this package. Clone the
[repository](https://github.com/mahusar/stealth-unity-sdk) for the scene, or
take a prebuilt binary from the releases page.
