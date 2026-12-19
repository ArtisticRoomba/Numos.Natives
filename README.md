# Numos.Natives

`Numos.Natives` packages a generic native binding for [`imgui-node-editor`](https://github.com/thedmd/imgui-node-editor). Raylib doesn't have this, so here I am.

The package uses ImGui.NET 1.91.6.1. The node editor and ImPlot use the same host ImGui context, so their ImGui ABI
versions must agree. [Native dependencies](native/README.md) records the upstream revisions and compiler definitions.

The package includes the native library for Linux, macOS, and Windows on x64 and ARM64. On Linux ARM64,
applications must supply a `cimgui` binary that matches the ImGui.NET 1.91.6.1 ABI.

## Build a local package

On Linux or macOS, run:

```bash
./eng/pack.sh
```

Because why would you be building on anything else. Smile.
