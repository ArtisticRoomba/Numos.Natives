using System.Numerics;
using System.Runtime.InteropServices;
using ImGuiNET;

namespace ImGuiNodeEditor.Native;

/// <summary>
/// Identifies a scalar imgui-node-editor style setting.
/// </summary>
public enum NodeEditorStyleVariable
{
    /// <summary>
    /// Controls the distance between animated flow markers.
    /// </summary>
    FlowMarkerDistance = 11,

    /// <summary>
    /// Controls the speed of animated flow markers.
    /// </summary>
    FlowSpeed = 12,

    /// <summary>
    /// Controls how long an animated flow marker remains visible.
    /// </summary>
    FlowDuration = 13
}

/// <summary>
/// Provides a managed binding to an imgui-node-editor context that shares the caller's current ImGui context.
/// </summary>
public sealed class NodeEditor : IDisposable
{
    private const string Library = "imgui_node_editor_native";
    private nint _handle;

    /// <summary>
    /// Creates a node editor and loads its layout from the supplied settings path when the file exists.
    /// </summary>
    /// <param name="settingsPath">The UTF-8 path used for persistent layout settings, or an empty string to disable persistence.</param>
    /// <exception cref="InvalidOperationException">The native editor could not be created.</exception>
    public NodeEditor(string settingsPath)
    {
        ArgumentNullException.ThrowIfNull(settingsPath);
        GetAllocatorFunctions(out nint allocate, out nint release, out nint user);
        _handle = Create(ImGui.GetCurrentContext(), settingsPath, allocate, release, user);
        if (_handle == 0) throw new InvalidOperationException("Could not create the node editor.");
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_handle == 0) return;

        Destroy(_handle);
        _handle = 0;
    }

    /// <summary>
    /// Begins a node-editor canvas using the editor owned by this instance.
    /// </summary>
    /// <param name="id">The ImGui identifier for the canvas.</param>
    /// <exception cref="ObjectDisposedException">This editor has been disposed.</exception>
    public void Begin(string id)
    {
        ObjectDisposedException.ThrowIf(_handle == 0, this);
        ArgumentNullException.ThrowIfNull(id);
        BeginNative(_handle, id);
    }

    /// <summary>
    /// Ends the current node-editor canvas.
    /// </summary>
    public static void End()
    {
        EndNative();
    }

    /// <summary>
    /// Begins a node.
    /// </summary>
    /// <param name="id">The stable editor-local node identifier.</param>
    public static void BeginNode(int id)
    {
        BeginNodeNative(id);
    }

    /// <summary>
    /// Ends the current node.
    /// </summary>
    public static void EndNode()
    {
        EndNodeNative();
    }

    /// <summary>
    /// Begins an input or output pin.
    /// </summary>
    /// <param name="id">The stable editor-local pin identifier.</param>
    /// <param name="output">Whether the pin is an output pin.</param>
    public static void BeginPin(int id, bool output)
    {
        BeginPinNative(id, output ? 1 : 0);
    }

    /// <summary>
    /// Ends the current pin.
    /// </summary>
    public static void EndPin()
    {
        EndPinNative();
    }

    /// <summary>
    /// Draws a link between two pins.
    /// </summary>
    /// <param name="id">The stable editor-local link identifier.</param>
    /// <param name="from">The first pin identifier.</param>
    /// <param name="to">The second pin identifier.</param>
    /// <param name="color">The normalized RGBA link color.</param>
    /// <param name="thickness">The link thickness in pixels.</param>
    public static void Link(int id, int from, int to, Vector4 color, float thickness = 1f)
    {
        LinkNative(id, from, to, color.X, color.Y, color.Z, color.W, thickness);
    }

    /// <summary>
    /// Starts or refreshes flow-marker animation for a link.
    /// </summary>
    /// <param name="id">The stable editor-local link identifier.</param>
    /// <param name="forward">Whether markers travel from the first pin toward the second pin.</param>
    public static void Flow(int id, bool forward = true)
    {
        FlowNative(id, forward ? 1 : 0);
    }

    /// <summary>
    /// Pushes a scalar style value for the current editor.
    /// </summary>
    /// <param name="variable">The style setting to override.</param>
    /// <param name="value">The temporary value.</param>
    public static void PushStyleVariable(NodeEditorStyleVariable variable, float value)
    {
        PushStyleVariableNative((int)variable, value);
    }

    /// <summary>
    /// Restores one or more style values previously pushed with <see cref="PushStyleVariable"/>.
    /// </summary>
    /// <param name="count">The number of values to restore.</param>
    public static void PopStyleVariable(int count = 1)
    {
        PopStyleVariableNative(count);
    }

    /// <summary>
    /// Sets a node's position in editor canvas coordinates.
    /// </summary>
    /// <param name="id">The stable editor-local node identifier.</param>
    /// <param name="position">The new canvas position.</param>
    public static void SetNodePosition(int id, Vector2 position)
    {
        SetNodePositionNative(id, position.X, position.Y);
    }

    /// <summary>
    /// Gets a node's position in editor canvas coordinates.
    /// </summary>
    /// <param name="id">The stable editor-local node identifier.</param>
    /// <returns>The current canvas position.</returns>
    public static Vector2 GetNodePosition(int id)
    {
        GetNodePositionNative(id, out float x, out float y);
        return new Vector2(x, y);
    }

    /// <summary>
    /// Gets the first selected node.
    /// </summary>
    /// <returns>The node identifier, or zero when no node is selected.</returns>
    public static int GetSelectedNode()
    {
        return GetSelectedNodeNative();
    }

    /// <summary>
    /// Gets the first selected link.
    /// </summary>
    /// <returns>The link identifier, or zero when no link is selected.</returns>
    public static int GetSelectedLink()
    {
        return GetSelectedLinkNative();
    }

    /// <summary>
    /// Moves the view to contain all submitted content.
    /// </summary>
    /// <param name="duration">The navigation animation duration in seconds.</param>
    public static void NavigateToContent(float duration = 0f)
    {
        NavigateToContentNative(duration);
    }

    /// <summary>
    /// Gets the current canvas zoom level.
    /// </summary>
    /// <returns>The node editor's zoom scale.</returns>
    public static float GetCurrentZoom()
    {
        return GetCurrentZoomNative();
    }

    /// <summary>
    /// Selects a node.
    /// </summary>
    /// <param name="id">The stable editor-local node identifier.</param>
    /// <param name="append">Whether to keep the existing selection.</param>
    public static void SelectNode(int id, bool append = false)
    {
        SelectNodeNative(id, append ? 1 : 0);
    }

    /// <summary>
    /// Moves the view to the current selection.
    /// </summary>
    /// <param name="zoomIn">Whether navigation may zoom in to the selection.</param>
    /// <param name="duration">The navigation animation duration in seconds.</param>
    public static void NavigateToSelection(bool zoomIn = false, float duration = 0f)
    {
        NavigateToSelectionNative(zoomIn ? 1 : 0, duration);
    }

    [DllImport("cimgui", CallingConvention = CallingConvention.Cdecl, EntryPoint = "igGetAllocatorFunctions")]
    private static extern void GetAllocatorFunctions(out nint allocate, out nint release, out nint user);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_create")]
    private static extern nint Create(
        nint context, [MarshalAs(UnmanagedType.LPUTF8Str)] string path, nint allocate, nint release, nint user);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_destroy")]
    private static extern void Destroy(nint handle);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_begin")]
    private static extern void BeginNative(nint handle, [MarshalAs(UnmanagedType.LPUTF8Str)] string id);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_end")]
    private static extern void EndNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_begin_node")]
    private static extern void BeginNodeNative(int id);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_end_node")]
    private static extern void EndNodeNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_begin_pin")]
    private static extern void BeginPinNative(int id, int output);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_end_pin")]
    private static extern void EndPinNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_link")]
    private static extern void LinkNative(
        int id, int from, int to, float r, float g, float b, float a, float thickness);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_flow")]
    private static extern void FlowNative(int id, int forward);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_push_style_var_float")]
    private static extern void PushStyleVariableNative(int variable, float value);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_pop_style_var")]
    private static extern void PopStyleVariableNative(int count);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_set_node_position")]
    private static extern void SetNodePositionNative(int id, float x, float y);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_get_node_position")]
    private static extern void GetNodePositionNative(int id, out float x, out float y);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_get_selected_node")]
    private static extern int GetSelectedNodeNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_get_selected_link")]
    private static extern int GetSelectedLinkNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_navigate_to_content")]
    private static extern void NavigateToContentNative(float duration);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_get_current_zoom")]
    private static extern float GetCurrentZoomNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_select_node")]
    private static extern void SelectNodeNative(int id, int append);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_navigate_to_selection")]
    private static extern void NavigateToSelectionNative(int zoomIn, float duration);
}
