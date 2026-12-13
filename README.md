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

### Versioning

`Directory.Build.props` 是唯一的版本入口：

| 属性 | 取值 | 说明 |
|---|---|---|
| `VersionPrefix` | `1.0.0` | 包版本（`PackageVersion`）与 `Version` |
| `AssemblyVersion` | `major.minor.0.0` | 由 `VersionPrefix` 推导，**补丁号变化不改变程序集绑定标识** |
| `FileVersion` | 同 `AssemblyVersion` | 默认跟随 `AssemblyVersion` |
| `InformationalVersion` | `1.0.1+<commit>` | 构建时自动附加 SourceLink 的 commit |

CI 通过 `-p:Version=1.0.1` 只影响包版本与 `InformationalVersion`，不影响 `AssemblyVersion`；
需要提升 `AssemblyVersion` 时，修改 `Directory.Build.props` 里 `VersionPrefix` 的 major/minor（至少保留 `major.minor` 两段）。

### Pack locally

```cmd
pack.cmd
```

Packages (`*.nupkg` + `*.snupkg`) are written to `artifacts/`.

### Publish

CI 使用 **Trusted Publishing**（GitHub OIDC），无需保存任何 API key。在 nuget.org 的 Trusted Publishing 策略中配置：

| 字段 | 值 |
|---|---|
| Publisher | GitHub Actions |
| Repository Owner | `stone6409` |
| Repository | `StoneToolkit` |
| Workflow | `pack.yml` |
| Glob Patterns | `StoneToolkit.*` |

打 tag 即可自动发布：

```cmd
git tag v1.0.0
git push origin v1.0.0
```

本地手动发布仍需 nuget.org API key：

```cmd
dotnet nuget push artifacts\*.nupkg --api-key %NUGET_API_KEY% --source https://api.nuget.org/v3/index.json --skip-duplicate
dotnet nuget push artifacts\*.snupkg --api-key %NUGET_API_KEY% --source https://api.nuget.org/v3/index.json --skip-duplicate
```

Push in dependency order: `Common` → `Extension` / `Web` / `WpfCommon` → `WpfControl` → `WpfCustomControl` / `WpfUserControl` → `OpenAi` / `WpfShape`.
