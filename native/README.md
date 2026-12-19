# Native dependencies

The graph uses [imgui-node-editor](https://github.com/thedmd/imgui-node-editor), pinned to
`021aa0ea4da13fed864bafb2a92d4c5205076866`. The files under `node-editor/` are unmodified upstream sources; its MIT
license is included there.

`imgui/` contains unmodified Dear ImGui `947aa9c9722bd6ff740dd757da609ff41f4d3ba3` sources and license (1.91.6 docking),
matching ImGui.NET **1.91.6.1** ABI, including `IMGUI_DISABLE_OBSOLETE_FUNCTIONS=1`. Upgrade these together.
`node_editor_bridge.cpp` exposes generic node-editor operations through a small C ABI. The private ImGui code adopts the host
context and allocator. This also works on Windows, where the packaged cimgui DLL does not export the C++ functions used
by the extension. Private symbols stay hidden to avoid interposing the host's ImGui implementation.

The plots use [ImPlot v1.1](https://github.com/epezent/implot/tree/819f200639455a58b6b3d4156b70e4271aeb2d00).
The `implot/` directory contains the upstream sources and MIT license for that revision.
`implot_bridge.cpp` supplies a C ABI for the plot context, primary axis labels, and line, scatter, and bar plots.
The `imgui_node_editor_native` library contains the node editor and ImPlot.
CMake sets `IMPLOT_CUSTOM_NUMERIC_TYPES=(float)(double)` to compile ImPlot only for `float` and `double`.

Package builds run CMake and a C++17 compiler, then stage the result under the NuGet `runtimes/{rid}/native` layout.
Applications consume the resulting package and do not compile this source.
