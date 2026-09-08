#include "imgui_node_editor.h"
#include <string>

#if defined(_WIN32)
#define IMGUI_NODE_EDITOR_EXPORT extern "C" __declspec(dllexport)
#else
#define IMGUI_NODE_EDITOR_EXPORT extern "C" __attribute__((visibility("default")))
#endif

namespace ed = ax::NodeEditor;

struct EditorBinding
{
    std::string settings_path;
    ed::EditorContext* context;
};

IMGUI_NODE_EDITOR_EXPORT void* imgui_node_editor_create(
    void* imgui_context,
    const char* settings_path,
    ImGuiMemAllocFunc allocate,
    ImGuiMemFreeFunc release,
    void* allocator_data)
{
    ImGui::SetAllocatorFunctions(allocate, release, allocator_data);
    ImGui::SetCurrentContext(static_cast<ImGuiContext*>(imgui_context));

    auto* editor = new EditorBinding;
    editor->settings_path = settings_path == nullptr ? "" : settings_path;
    ed::Config config;
    config.SettingsFile = editor->settings_path.empty() ? nullptr : editor->settings_path.c_str();
    editor->context = ed::CreateEditor(&config);
    return editor;
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_destroy(void* handle)
{
    auto* editor = static_cast<EditorBinding*>(handle);
    ed::DestroyEditor(editor->context);
    delete editor;
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_begin(void* handle, const char* id)
{
    auto* editor = static_cast<EditorBinding*>(handle);
    ed::SetCurrentEditor(editor->context);
    ed::Begin(id);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_end() { ed::End(); }
IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_begin_node(int id) { ed::BeginNode(ed::NodeId(id)); }
IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_end_node() { ed::EndNode(); }

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_begin_pin(int id, int output)
{
    ed::BeginPin(ed::PinId(id), output ? ed::PinKind::Output : ed::PinKind::Input);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_end_pin() { ed::EndPin(); }

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_link(
    int id,
    int from,
    int to,
    float r,
    float g,
    float b,
    float a,
    float thickness)
{
    ed::Link(ed::LinkId(id), ed::PinId(from), ed::PinId(to), ImVec4(r, g, b, a), thickness);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_flow(int id, int forward)
{
    ed::Flow(ed::LinkId(id), forward ? ed::FlowDirection::Forward : ed::FlowDirection::Backward);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_push_style_var_float(int style_variable, float value)
{
    ed::PushStyleVar(static_cast<ed::StyleVar>(style_variable), value);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_pop_style_var(int count)
{
    ed::PopStyleVar(count);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_set_node_position(int id, float x, float y)
{
    ed::SetNodePosition(ed::NodeId(id), ImVec2(x, y));
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_get_node_position(int id, float* x, float* y)
{
    const auto position = ed::GetNodePosition(ed::NodeId(id));
    *x = position.x;
    *y = position.y;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_get_selected_node()
{
    ed::NodeId id;
    return ed::GetSelectedNodes(&id, 1) ? static_cast<int>(id.Get()) : 0;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_get_selected_link()
{
    ed::LinkId id;
    return ed::GetSelectedLinks(&id, 1) ? static_cast<int>(id.Get()) : 0;
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_navigate_to_content(float duration)
{
    ed::NavigateToContent(duration);
}

IMGUI_NODE_EDITOR_EXPORT float imgui_node_editor_get_current_zoom() { return ed::GetCurrentZoom(); }

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_select_node(int id, int append)
{
    ed::SelectNode(ed::NodeId(id), append != 0);
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_navigate_to_selection(int zoom_in, float duration)
{
    ed::NavigateToSelection(zoom_in != 0, duration);
}
