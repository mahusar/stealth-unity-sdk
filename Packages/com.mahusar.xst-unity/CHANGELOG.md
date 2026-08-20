# Changelog

## [1.1.0] - 2026-08-20

First release as a Unity package. Previously distributed as loose files inside
the StealthUnity-SDK project.

- Installable through the Package Manager from a git URL.
- `com.unity.nuget.newtonsoft-json` is now a declared dependency and resolves
  automatically, instead of being a manual setup step.
- Ships `Xst.Rpc.dll` (xst-dotnet) inside the package.
- Settings moved from `PlayerPrefs` strings to an `XstSettings` asset.
  Credentials are supplied at runtime and never stored in the asset.
