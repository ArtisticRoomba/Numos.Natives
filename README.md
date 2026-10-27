# Numos.Natives

`Numos.Natives` packages a generic native binding for [`imgui-node-editor`](https://github.com/thedmd/imgui-node-edi). Raylib doesn't have this, so here I am.

The package is pinned to ImGui.NET 1.91.6.1. The node editor shares the host ImGui context, so ImGui ABI versions must
move together. `native/README.md` records the exact upstream revisions and compile definitions.

Prebuilt node-editor libraries are packaged for Linux, macOS, and Windows on x64 and ARM64. ImGui.NET 1.91.6.1 does
not provide its `cimgui` runtime for Linux ARM64, so applications on that RID must supply a matching `cimgui` binary.

## Build a local package

On Linux or macOS, run:

```bash
./eng/pack.sh
```

Because why would you be building on anything else. Smile.
