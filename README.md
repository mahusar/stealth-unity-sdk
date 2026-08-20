Stealth (XST) SDK & Wallet UI for Unity engine, providing seamless integration with the StealthCoind daemon. Includes an RPC-powered wallet interface and a modular SDK for developers to use in their Unity projects.

## Stealth Unity SDK
- Lightweight RPC wrapper for Stealth (XST)
- Async JSON-RPC calls (getbalance, getnewaddress, sendtoaddress, etc.)
- Can be used in any Unity project

The RPC layer is [xst-dotnet](https://github.com/mahusar/xst-dotnet), a
`netstandard2.0` JSON-RPC client for the Stealth daemon, shipped here as a
binary drop inside the Unity package. Amounts are `decimal` throughout, so
XST's 6 decimal places survive a round trip intact.
### Installation
- Option 1, recommended: Package Manager -> **Add package from git URL**

  ```
  https://github.com/mahusar/stealth-unity-sdk.git?path=/Packages/com.mahusar.xst-unity
  ```

  `com.unity.nuget.newtonsoft-json` is a declared dependency and resolves
  automatically, so there is nothing else to install. Append `#v1.1.0` to pin a
  release instead of tracking the default branch.
- Option 2: For the wallet, install the package as above, then import
  `StealthUnityWallet-v1.1.0.unitypackage` from the
  [releases](https://github.com/mahusar/stealth-unity-sdk/releases) page. That
  drops the scene and its UI into `Assets/`. The wallet needs the package; the
  package does not need the wallet.
- Option 3: Clone this repository for the whole project. This is the demo and
  the dev harness, not the SDK.

Prebuilt wallet binaries for Windows, macOS and Linux are on the releases page
too, if you only want to run it.
### Usage
Create a settings asset with **Create -> Stealth XST -> Settings**, point the
connection at it, then use the client. Credentials are passed at call time and
never stored in the asset.

```csharp
using Xst.Unity;

XstConnection.Configure(settings, "rpcuser", "rpcpassword");

decimal balance = await XstConnection.Client.GetBalanceAsync();
string  address = await XstConnection.Client.GetNewAddressAsync();
```

`XstConnection.Client` is the full xst-dotnet client - 103 typed RPC wrappers,
with `InvokeAsync` for the rest. One client for the whole app; do not construct
your own, a client per call exhausts sockets under load.

Failures arrive as typed exceptions. `XstErrors.Describe` turns one into the
short line you would show a user, carrying the daemon's own error code:

```csharp
catch (Exception ex) { status.text = XstErrors.Describe(ex); }
```

The wallet scene instead goes through `Core.RpcHandler`, which keeps its older
MonoBehaviour-per-call surface and delegates to the above.

Configure your StealthCoin.conf to allow RPC connections.

 StealthCoin.conf should include:
- rpcuser=yourusername
- rpcpassword=yourpassword
- rpcallowip=127.0.0.1
- rpcbind=127.0.0.1
- rpcport=xxxx
  
 Use the provided functions to interact with the Stealth network:
- GetNewAddress() – Generates a new XST address
- FetchBalance() – Get the wallet balance
- SendTransaction() – Sends XST to a specified address
- etc.
### Requirements
- Unity 2021.3 or above for the package; the wallet scene is built in Unity
  6000.0.71f1
- Api Compatibility Level: .NET Standard 2.0
- Newtonsoft.Json via `com.unity.nuget.newtonsoft-json` (3.2.2), resolved by the
  package
- TextMeshPro, part of `com.unity.ugui` (2.0.0), needed by the wallet UI only
- StealthCoind daemon v3.3.5.0
## Stealth Wallet UI
- Fixed 1280x720 windowed wallet application
- UI for balance, transactions, and wallet management
- Direct communication with StealthCoind daemon
- Standalone build

![Alt text](Assets/StealthUnity-SDK/Wallet/Sprites/StealthUnitySDK-Wallet.png)

https://www.youtube.com/watch?v=P87PanqQ6WM 
