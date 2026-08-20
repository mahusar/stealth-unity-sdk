# Xst.Rpc

Built from the [xst-dotnet](https://github.com/mahusar/xst-dotnet) repository.
This is a binary drop, not source — edit it there, not here.

To refresh it after changing the library:

```
cd <xst-dotnet>
dotnet build src/Xst.Rpc/Xst.Rpc.csproj -c Release
copy src\Xst.Rpc\bin\Release\netstandard2.0\Xst.Rpc.dll  <this folder>
copy src\Xst.Rpc\bin\Release\netstandard2.0\Xst.Rpc.xml  <this folder>
```

`Xst.Rpc.xml` is the doc file; it only feeds IntelliSense and is safe to omit.

## Notes

- Targets `netstandard2.0`. This project's API Compatibility Level is
  .NET Standard 2.0, so it loads as-is.
- Newtonsoft.Json is **not** copied here on purpose. Unity supplies it through
  the `com.unity.nuget.newtonsoft-json` package and a second copy in Assets
  would collide.
- Everything in the project goes through `Core.RpcHandler.Client`, which owns
  the one `XstClient` instance. Do not construct your own.
