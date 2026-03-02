# RefTab

Compact WPF desktop app with engineering reference tables:
- Armaduras para laje
- Comprimento de ancoragem (Lb)
- Tabela de bitolas
- Conversao de unidades

The window stays topmost and auto-expands/collapses based on cursor position.

## Requirements (for development)
- Windows
- .NET 10 SDK (or compatible preview SDK that supports `net10.0-windows`)

## Run locally
```bash
dotnet run
```

## Build
```bash
dotnet build -c Release
```

## Publish as a single EXE
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

Output file:
`bin/Release/net10.0-windows/win-x64/publish/RefTab.exe`

Notes:
- This is self-contained: users do not need to install the .NET runtime.
- The EXE is large because it includes the runtime.

## Project structure
- `MainWindow.xaml` and `MainWindow.xaml.cs`: UI + behavior (animation, auto hide/show)
- `ViewModels/MainViewModel.cs`: table data source
- `Models/*.cs`: table row models

## License
Add your preferred license (MIT is common for open-source sharing).
