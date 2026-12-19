cmake_minimum_required(VERSION 3.20)
project(ImGuiNodeEditorNative LANGUAGES CXX)
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_POSITION_INDEPENDENT_CODE ON)
# Private ImGui code supports platforms whose cimgui binary exports only its C ABI.
# The bridge adopts the host context and allocator; headers and sources must match ImGui.NET exactly.
add_library(imgui_node_editor_native SHARED node_editor_bridge.cpp
        implot_bridge.cpp implot/implot.cpp implot/implot_items.cpp
        node-editor/imgui_node_editor.cpp node-editor/imgui_node_editor_api.cpp
        node-editor/imgui_canvas.cpp node-editor/crude_json.cpp
        imgui/imgui.cpp imgui/imgui_draw.cpp imgui/imgui_tables.cpp imgui/imgui_widgets.cpp)
target_include_directories(imgui_node_editor_native PRIVATE node-editor imgui implot)
# Matches cimgui 970c614802935f51f451aa21ae06e838bdcf9349: this affects ImGuiContext field offsets.
target_compile_definitions(imgui_node_editor_native PRIVATE IMGUI_DISABLE_OBSOLETE_FUNCTIONS=1
        "IMPLOT_CUSTOM_NUMERIC_TYPES=(float)(double)")
set_target_properties(imgui_node_editor_native PROPERTIES CXX_VISIBILITY_PRESET hidden VISIBILITY_INLINES_HIDDEN YES)
if (UNIX AND NOT APPLE)
    target_link_options(imgui_node_editor_native PRIVATE "-Wl,-Bsymbolic")
endif ()
if (MSVC)
    target_compile_options(imgui_node_editor_native PRIVATE /utf-8)
endif ()
install(TARGETS imgui_node_editor_native RUNTIME DESTINATION . LIBRARY DESTINATION .)
