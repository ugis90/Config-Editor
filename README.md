# Config Editor

Windows Forms tool for `config.xml`: edit version, uptime, generate passwords for selected users via `generate_passwords.sh` and bash.

Stack: .NET 8, WinForms, `System.Xml.Linq` for XML, `System.Diagnostics.Process` to start the bash script. `Nullable` and implicit usings are on in the csproj.

## Build

Needs the [.NET 8 SDK](https://dotnet.microsoft.com/download). Password generation needs `bash` available (Git for Windows).

```
cd ConfigEditor
dotnet build
dotnet run
```

Or open `ConfigEditor.csproj` in Visual Studio / Rider and run from there.
