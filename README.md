# StoneToolkit

A collection of WPF and general-purpose base libraries.

## Project Structure

```
StoneToolkit/
├─ src/            Class libraries
└─ samples/        Sample applications
```

## Libraries

| Project | Target Framework | Description |
|---|---|---|
| `StoneToolkit.Common` | netstandard2.0 | Common base types and utility methods |
| `StoneToolkit.Extension` | net9.0-windows; net472 | Extension method collection |
| `StoneToolkit.OpenAi` | net9.0 | OpenAI client wrapper |
| `StoneToolkit.Web` | net9.0 | Web / server-side infrastructure |
| `StoneToolkit.WpfCommon` | net9.0-windows; net472 | Common WPF infrastructure |
| `StoneToolkit.WpfControl` | net9.0-windows; net472 | Custom WPF controls |
| `StoneToolkit.WpfCustomControl` | net9.0-windows | Templated custom controls |
| `StoneToolkit.WpfShape` | net9.0-windows | WPF shape drawing |
| `StoneToolkit.WpfUserControl` | net9.0-windows; net472 | WPF user controls |

## Dependency Graph

```
Common ──┬─→ Extension
         ├─→ Web
         ├─→ WpfCommon ──┬─→ WpfUserControl
         │               │
         └───────────────┴─→ WpfControl ──┬─→ WpfUserControl
                                          └─→ WpfCustomControl

OpenAi    (standalone)
WpfShape  (standalone)
```

## Samples

`samples/` contains a standalone sample application for each feature; all of them reference the libraries under `src/` via `ProjectReference`.

## Build

```cmd
dotnet build StoneToolkit.slnx
```

## NuGet Packages

Each library under `src/` is published as its own package on nuget.org.

| Package | Target Framework |
|---|---|
| `StoneToolkit.Common` | netstandard2.0 |
| `StoneToolkit.Extension` | net9.0-windows; net472 |
| `StoneToolkit.OpenAi` | net9.0 |
| `StoneToolkit.Web` | net9.0 |
| `StoneToolkit.WpfCommon` | net9.0-windows; net472 |
| `StoneToolkit.WpfControl` | net9.0-windows; net472 |
| `StoneToolkit.WpfCustomControl` | net9.0-windows |
| `StoneToolkit.WpfShape` | net9.0-windows |
| `StoneToolkit.WpfUserControl` | net9.0-windows; net472 |

WPF packages require **.NET 9** (`net9.0-windows`) or **.NET Framework 4.7.2**.

### Pack locally

```cmd
pack.cmd
```

Packages (`*.nupkg` + `*.snupkg`) are written to `artifacts/`.

### Publish

```cmd
dotnet nuget push artifacts\*.nupkg --api-key %NUGET_API_KEY% --source https://api.nuget.org/v3/index.json --skip-duplicate
dotnet nuget push artifacts\*.snupkg --api-key %NUGET_API_KEY% --source https://api.nuget.org/v3/index.json --skip-duplicate
```

Push in dependency order: `Common` → `Extension` / `Web` / `WpfCommon` → `WpfControl` → `WpfCustomControl` / `WpfUserControl` → `OpenAi` / `WpfShape`.

Publishing is automated by `.github/workflows/pack.yml` on `v*` tags, using the `NUGET_API_KEY` secret.
