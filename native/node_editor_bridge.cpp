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

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_begin_create(float r, float g, float b, float a, float thickness)
{
    return ed::BeginCreate(ImVec4(r, g, b, a), thickness) ? 1 : 0;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_query_new_link(int* start_id, int* end_id)
{
    ed::PinId start, end;
    if (!ed::QueryNewLink(&start, &end)) return 0;
    *start_id = static_cast<int>(start.Get());
    *end_id = static_cast<int>(end.Get());
    return 1;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_query_new_node(int* pin_id)
{
    ed::PinId pin;
    if (!ed::QueryNewNode(&pin)) return 0;
    *pin_id = static_cast<int>(pin.Get());
    return 1;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_accept_new_item() { return ed::AcceptNewItem() ? 1 : 0; }
IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_reject_new_item() { ed::RejectNewItem(); }
IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_end_create() { ed::EndCreate(); }

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_begin_delete() { return ed::BeginDelete() ? 1 : 0; }

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_query_deleted_link(int* link_id, int* start_id, int* end_id)
{
    ed::LinkId link;
    ed::PinId start, end;
    if (!ed::QueryDeletedLink(&link, &start, &end)) return 0;
    *link_id = static_cast<int>(link.Get());
    *start_id = static_cast<int>(start.Get());
    *end_id = static_cast<int>(end.Get());
    return 1;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_query_deleted_node(int* node_id)
{
    ed::NodeId node;
    if (!ed::QueryDeletedNode(&node)) return 0;
    *node_id = static_cast<int>(node.Get());
    return 1;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_accept_deleted_item(int delete_dependencies)
{
    return ed::AcceptDeletedItem(delete_dependencies != 0) ? 1 : 0;
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_reject_deleted_item() { ed::RejectDeletedItem(); }
IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_end_delete() { ed::EndDelete(); }

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_delete_node(int id)
{
    return ed::DeleteNode(ed::NodeId(id)) ? 1 : 0;
}

IMGUI_NODE_EDITOR_EXPORT int imgui_node_editor_delete_link(int id)
{
    return ed::DeleteLink(ed::LinkId(id)) ? 1 : 0;
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_push_style_color(int style_color, float r, float g, float b, float a)
{
    ed::PushStyleColor(static_cast<ed::StyleColor>(style_color), ImVec4(r, g, b, a));
}

IMGUI_NODE_EDITOR_EXPORT void imgui_node_editor_pop_style_color(int count)
{
    ed::PopStyleColor(count);
}
