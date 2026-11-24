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
