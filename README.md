# Numos.Natives

`Numos.Natives` packages a generic native binding for `imgui-node-editor`. Raylib doesn't have this, so here I am.

The package is pinned to ImGui.NET 1.91.6.1. The node editor shares the host ImGui context, so ImGui ABI versions must
move together. `native/README.md` records the exact upstream revisions and compile definitions.

## Build a local package

On Linux or macOS, run:

```bash
./eng/pack.sh
```

Because why would you be building on anything else. Smile.