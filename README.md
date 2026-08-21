# Stealth Unity SDK

Stealth (XST) integration for Unity, plus a working wallet built on it. The SDK
is a Unity package you install from a git URL. The wallet is a separate download
that uses it, so a project that only wants RPC never pulls in a scene, a UI or
sprites.

| What | Where it lives | What it is |
|---|---|---|
| `com.mahusar.xst-unity` | `Packages/` | the SDK - settings, one pooled client, error text |
| Wallet UI | `Assets/StealthUnity-SDK/` | a 1280x720 standalone wallet, and the dev harness |

The RPC layer is [xst-dotnet](https://github.com/mahusar/xst-dotnet), a
`netstandard2.0` client for the Stealth daemon, shipped inside the package as a
binary drop. Amounts are `decimal` all the way through, so XST's 6 decimal
places survive the round trip.

## Install

Package Manager, **Add package from git URL**:

    https://github.com/mahusar/stealth-unity-sdk.git?path=/Packages/com.mahusar.xst-unity

`com.unity.nuget.newtonsoft-json` is a declared dependency and resolves by
itself, so there is nothing else to install. Append `#v1.1.0` to pin a release
instead of tracking the default branch.

For the wallet, install the package first, then import
`StealthUnityWallet-v1.1.0.unitypackage` from the
[releases](https://github.com/mahusar/stealth-unity-sdk/releases) page. That
drops the scene and its UI into `Assets/`. The wallet needs the package, the
package does not need the wallet.

Cloning this repository gets you the whole project, which is the demo and the
dev harness rather than the SDK. Prebuilt wallet binaries for Windows, macOS and
Linux are on the releases page too, if you only want to run it.

## Usage

Make a settings asset with **Create -> Stealth XST -> Settings** and point the
connection at it. Credentials are passed at call time and never stored in the
asset.

    using Xst.Unity;

    XstConnection.Configure(settings, "rpcuser", "rpcpassword");

    decimal balance = await XstConnection.Client.GetBalanceAsync();
    string  address = await XstConnection.Client.GetNewAddressAsync();

`XstConnection.Client` is the whole xst-dotnet client, 103 typed RPC wrappers
with `InvokeAsync` for the rest. One client serves the whole app - do not build
your own, a client per call exhausts sockets under load.

Failures arrive as typed exceptions. `XstErrors.Describe` turns one into the
short line you would show a user, carrying the daemon's own error code:

    catch (Exception ex) { status.text = XstErrors.Describe(ex); }

The wallet scene goes through `Core.RpcHandler` instead, which keeps its older
MonoBehaviour-per-call surface and delegates to the above.

The daemon refuses to send less than 0.01 XST and answers error -101, "Send
amount too small". Check the amount before you call, or the user sees that
message with no idea why.

## Daemon setup

`StealthCoin.conf` needs:

    rpcuser=yourusername
    rpcpassword=alongrandompassword
    rpcallowip=127.0.0.1
    rpcbind=127.0.0.1
    rpcport=46502

## Requirements

| What | Version |
|---|---|
| Unity | 2021.3+ for the package, the wallet scene is built in 6000.0.71f1 |
| Api Compatibility Level | .NET Standard 2.0 |
| Newtonsoft.Json | `com.unity.nuget.newtonsoft-json` 3.2.2, resolved by the package |
| TextMeshPro | part of `com.unity.ugui` 2.0.0, wallet UI only |
| StealthCoind | v3.3.5.0 |

## Wallet

A fixed 1280x720 windowed application that talks straight to StealthCoind. It
shows the balance, generates addresses, lists and inspects transactions,
validates addresses, sends to normal and stealth addresses, and locks or unlocks
the wallet.

![Alt text](Assets/StealthUnity-SDK/Wallet/Sprites/StealthUnitySDK-Wallet.png)

https://www.youtube.com/watch?v=P87PanqQ6WM
