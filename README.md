# roblox-csharp-library

General-purpose runtime library for [roblox-csharp](https://github.com/Stiexeno/roblox-csharp) projects — reusable utilities that don't belong in any single game. Same shape as the other plugins: C# `stubs/` for typechecking, hand-written `runtime/` Luau for the real implementation (no transpiler extension).

## Install

```sh
roblox-csharp plugin add <org>/roblox-csharp-library
```

## Contents

| Path | What it is |
|---|---|
| `manifest.json` | Plugin metadata. |
| `stubs/math.cs` | `[RobloxBuiltin]` binding to Luau's native `math` global (`math.sqrt`, `math.clamp`, `math.pi`). Emits nothing — call sites resolve to the engine global. Member names mirror Luau 1:1. |
| `stubs/Mathf.cs` | C# typecheck surface for `Mathf`. Bodies never run. |
| `runtime/Mathf.luau` | `System.Math`-compatible facade over Luau's built-in `math` (`Mathf.Sqrt`, `Mathf.Ceiling`, `Mathf.Atan2`, `Mathf.PI`, `Mathf.Sign`). |
| `runtime/init.luau` | Re-exports each emitted utility module (`Mathf`). |

### `math` vs `Mathf`

- `math.*` — direct binding to the Luau global (lowercase, zero indirection). Use for raw Luau access: `math.noise`, `math.clamp`, `math.random`.
- `Mathf.*` — a `System.Math`-style facade (PascalCase, `Mathf.Ceiling`, `Mathf.PI`, `Mathf.Sign`→int).

Why `Mathf`, not `Math`: `System.Math` is not lowered by the transpiler, and the token `Math.X` case-collapses onto the Luau `math` global (silently breaking non-Luau-named members like `Ceiling`/`Truncate`). `Mathf` avoids the collision and routes every call through its runtime module.

## License

MIT.
