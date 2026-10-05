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
    /// Controls the padding, in pixels, between a node's border and its content.
    /// </summary>
    NodePadding = 0,

    /// <summary>
    /// Controls a node's corner radius in pixels.
    /// </summary>
    NodeRounding = 1,

    /// <summary>
    /// Controls a node's border thickness in pixels.
    /// </summary>
    NodeBorderWidth = 2,

    /// <summary>
    /// Controls a hovered node's border thickness in pixels.
    /// </summary>
    HoveredNodeBorderWidth = 3,

    /// <summary>
    /// Controls a selected node's border thickness in pixels.
    /// </summary>
    SelectedNodeBorderWidth = 4,

    /// <summary>
    /// Controls a pin's corner radius in pixels.
    /// </summary>
    PinRounding = 5,

    /// <summary>
    /// Controls a pin's border thickness in pixels.
    /// </summary>
    PinBorderWidth = 6,

    /// <summary>
    /// Controls how strongly a link's bezier curve is pulled along the pin directions.
    /// </summary>
    LinkStrength = 7,

    /// <summary>
    /// Controls how long the animated scroll-to-content/selection navigation takes, in seconds.
    /// </summary>
    ScrollDuration = 10,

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
    FlowDuration = 13,

    /// <summary>
    /// Controls which corners of a pin's background rectangle are rounded (an <c>ImDrawFlags</c> corner mask).
    /// </summary>
    PinCorners = 17,

    /// <summary>
    /// Controls the radius of a circular socket drawn at a pin; zero (the default) disables it.
    /// </summary>
    PinRadius = 18,

    /// <summary>
    /// Controls the length of a directional arrow/stub drawn outward from a pin; zero (the default) disables it.
    /// </summary>
    PinArrowSize = 19,

    /// <summary>
    /// Controls the width of a directional arrow/stub drawn outward from a pin; zero (the default) disables it.
    /// </summary>
    PinArrowWidth = 20,

    /// <summary>
    /// Controls a group's corner radius in pixels.
    /// </summary>
    GroupRounding = 21,

    /// <summary>
    /// Controls a group's border thickness in pixels.
    /// </summary>
    GroupBorderWidth = 22,

    /// <summary>
    /// Controls whether links connected to a hovered/selected node or pin are highlighted.
    /// </summary>
    HighlightConnectedLinks = 23,

    /// <summary>
    /// Controls whether a new link snaps to start along the line defined by the source pin's direction.
    /// </summary>
    SnapLinkToPinDir = 24,

    /// <summary>
    /// Controls the gap, in pixels, between a hovered node and its border.
    /// </summary>
    HoveredNodeBorderOffset = 25,

    /// <summary>
    /// Controls the gap, in pixels, between a selected node and its border.
    /// </summary>
    SelectedNodeBorderOffset = 26
}

/// <summary>
/// Identifies a color imgui-node-editor style setting.
/// </summary>
public enum NodeEditorStyleColor
{
    /// <summary>
    /// The canvas background.
    /// </summary>
    Bg = 0,

    /// <summary>
    /// The background grid.
    /// </summary>
    Grid = 1,

    /// <summary>
    /// A node's body fill.
    /// </summary>
    NodeBg = 2,

    /// <summary>
    /// A node's border.
    /// </summary>
    NodeBorder = 3,

    /// <summary>
    /// A hovered node's border.
    /// </summary>
    HovNodeBorder = 4,

    /// <summary>
    /// A selected node's border.
    /// </summary>
    SelNodeBorder = 5,

    /// <summary>
    /// The fill of the drag-selection rectangle drawn over nodes.
    /// </summary>
    NodeSelRect = 6,

    /// <summary>
    /// The border of the drag-selection rectangle drawn over nodes.
    /// </summary>
    NodeSelRectBorder = 7,

    /// <summary>
    /// A hovered link's border.
    /// </summary>
    HovLinkBorder = 8,

    /// <summary>
    /// A selected link's border.
    /// </summary>
    SelLinkBorder = 9,

    /// <summary>
    /// A highlighted link's border (e.g. connected to a hovered/selected node or pin).
    /// </summary>
    HighlightLinkBorder = 10,

    /// <summary>
    /// The fill of the drag-selection rectangle drawn over links.
    /// </summary>
    LinkSelRect = 11,

    /// <summary>
    /// The border of the drag-selection rectangle drawn over links.
    /// </summary>
    LinkSelRectBorder = 12,

    /// <summary>
    /// The highlight rectangle drawn behind a pin during interaction.
    /// </summary>
    PinRect = 13,

    /// <summary>
    /// The border of the highlight rectangle drawn behind a pin during interaction.
    /// </summary>
    PinRectBorder = 14,

    /// <summary>
    /// An animated flow link.
    /// </summary>
    Flow = 15,

    /// <summary>
    /// An animated flow marker.
    /// </summary>
    FlowMarker = 16,

    /// <summary>
    /// A group's body fill.
    /// </summary>
    GroupBg = 17,

    /// <summary>
    /// A group's border.
    /// </summary>
    GroupBorder = 18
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

    /// <summary>
    /// Begins interactive link/node creation for the current frame.
    /// </summary>
    /// <remarks>
    /// The canonical usage is the standard imgui-node-editor create loop: call <see cref="BeginCreate"/>, then while
    /// <see cref="QueryNewLink"/> or <see cref="QueryNewNode"/> keeps returning <see langword="true"/>, validate the
    /// proposed connection and call <see cref="AcceptNewItem"/> (draws a green accept cue and, once the mouse
    /// releases, returns <see langword="true"/> so the caller can perform the real connection) or
    /// <see cref="RejectNewItem"/> (draws a red reject cue), then call <see cref="EndCreate"/> once done for the
    /// frame.
    /// </remarks>
    /// <param name="color">The normalized RGBA color for the in-progress drag cue.</param>
    /// <param name="thickness">The in-progress drag cue's thickness in pixels.</param>
    /// <returns><see langword="true"/> when a new link or node is being created this frame.</returns>
    public static bool BeginCreate(Vector4 color, float thickness = 1f)
    {
        return BeginCreateNative(color.X, color.Y, color.Z, color.W, thickness) != 0;
    }

    /// <summary>
    /// Queries whether the user is dragging out a new link between two pins.
    /// </summary>
    /// <param name="startPinId">The pin the drag started from.</param>
    /// <param name="endPinId">The pin currently under the cursor.</param>
    /// <returns><see langword="true"/> when a new link is being proposed.</returns>
    public static bool QueryNewLink(out int startPinId, out int endPinId)
    {
        if (QueryNewLinkNative(out startPinId, out endPinId) != 0) return true;
        startPinId = 0;
        endPinId = 0;
        return false;
    }

    /// <summary>
    /// Queries whether the user is dragging a new link out to empty canvas, proposing a new node.
    /// </summary>
    /// <param name="pinId">The pin the drag started from.</param>
    /// <returns><see langword="true"/> when a new node is being proposed.</returns>
    public static bool QueryNewNode(out int pinId)
    {
        if (QueryNewNodeNative(out pinId) != 0) return true;
        pinId = 0;
        return false;
    }

    /// <summary>
    /// Accepts the currently queried new link or node.
    /// </summary>
    /// <returns><see langword="true"/> once the mouse is released and the caller should perform the connection.</returns>
    public static bool AcceptNewItem()
    {
        return AcceptNewItemNative() != 0;
    }

    /// <summary>
    /// Rejects the currently queried new link or node.
    /// </summary>
    public static void RejectNewItem()
    {
        RejectNewItemNative();
    }

    /// <summary>
    /// Ends interactive link/node creation for the current frame.
    /// </summary>
    public static void EndCreate()
    {
        EndCreateNative();
    }

    /// <summary>
    /// Begins interactive node/link deletion for the current frame.
    /// </summary>
    /// <remarks>
    /// The canonical usage mirrors <see cref="BeginCreate"/>: call <see cref="BeginDelete"/>, then while
    /// <see cref="QueryDeletedLink"/> or <see cref="QueryDeletedNode"/> keeps returning <see langword="true"/>,
    /// decide whether to allow it and call <see cref="AcceptDeletedItem"/> or <see cref="RejectDeletedItem"/>, then
    /// call <see cref="EndDelete"/> once done for the frame.
    /// </remarks>
    /// <returns><see langword="true"/> when a node or link is queued for deletion this frame.</returns>
    public static bool BeginDelete()
    {
        return BeginDeleteNative() != 0;
    }

    /// <summary>
    /// Queries the next link queued for deletion, along with the pins it connected.
    /// </summary>
    /// <param name="linkId">The link queued for deletion.</param>
    /// <param name="startPinId">The link's first pin.</param>
    /// <param name="endPinId">The link's second pin.</param>
    /// <returns><see langword="true"/> when a link is queued for deletion.</returns>
    public static bool QueryDeletedLink(out int linkId, out int startPinId, out int endPinId)
    {
        if (QueryDeletedLinkNative(out linkId, out startPinId, out endPinId) != 0) return true;
        linkId = 0;
        startPinId = 0;
        endPinId = 0;
        return false;
    }

    /// <summary>
    /// Queries the next node queued for deletion.
    /// </summary>
    /// <param name="nodeId">The node queued for deletion.</param>
    /// <returns><see langword="true"/> when a node is queued for deletion.</returns>
    public static bool QueryDeletedNode(out int nodeId)
    {
        if (QueryDeletedNodeNative(out nodeId) != 0) return true;
        nodeId = 0;
        return false;
    }

    /// <summary>
    /// Accepts the currently queried deletion.
    /// </summary>
    /// <param name="deleteDependencies">Whether to also delete items that depend on the accepted item (e.g. a node's links).</param>
    /// <returns><see langword="true"/> when the deletion was accepted.</returns>
    public static bool AcceptDeletedItem(bool deleteDependencies = true)
    {
        return AcceptDeletedItemNative(deleteDependencies ? 1 : 0) != 0;
    }

    /// <summary>
    /// Rejects the currently queried deletion.
    /// </summary>
    public static void RejectDeletedItem()
    {
        RejectDeletedItemNative();
    }

    /// <summary>
    /// Ends interactive node/link deletion for the current frame.
    /// </summary>
    public static void EndDelete()
    {
        EndDeleteNative();
    }

    /// <summary>
    /// Deletes a node programmatically, outside the interactive delete loop.
    /// </summary>
    /// <param name="id">The stable editor-local node identifier.</param>
    /// <returns><see langword="true"/> when the node existed and was deleted.</returns>
    public static bool DeleteNode(int id)
    {
        return DeleteNodeNative(id) != 0;
    }

    /// <summary>
    /// Deletes a link programmatically, outside the interactive delete loop.
    /// </summary>
    /// <param name="id">The stable editor-local link identifier.</param>
    /// <returns><see langword="true"/> when the link existed and was deleted.</returns>
    public static bool DeleteLink(int id)
    {
        return DeleteLinkNative(id) != 0;
    }

    /// <summary>
    /// Pushes a color style value for the current editor.
    /// </summary>
    /// <param name="color">The style setting to override.</param>
    /// <param name="value">The temporary normalized RGBA color.</param>
    public static void PushStyleColor(NodeEditorStyleColor color, Vector4 value)
    {
        PushStyleColorNative((int)color, value.X, value.Y, value.Z, value.W);
    }

    /// <summary>
    /// Restores one or more color values previously pushed with <see cref="PushStyleColor"/>.
    /// </summary>
    /// <param name="count">The number of values to restore.</param>
    public static void PopStyleColor(int count = 1)
    {
        PopStyleColorNative(count);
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

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_begin_create")]
    private static extern int BeginCreateNative(float r, float g, float b, float a, float thickness);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_query_new_link")]
    private static extern int QueryNewLinkNative(out int startId, out int endId);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_query_new_node")]
    private static extern int QueryNewNodeNative(out int pinId);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_accept_new_item")]
    private static extern int AcceptNewItemNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_reject_new_item")]
    private static extern void RejectNewItemNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_end_create")]
    private static extern void EndCreateNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_begin_delete")]
    private static extern int BeginDeleteNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_query_deleted_link")]
    private static extern int QueryDeletedLinkNative(out int linkId, out int startId, out int endId);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_query_deleted_node")]
    private static extern int QueryDeletedNodeNative(out int nodeId);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_accept_deleted_item")]
    private static extern int AcceptDeletedItemNative(int deleteDependencies);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_reject_deleted_item")]
    private static extern void RejectDeletedItemNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_end_delete")]
    private static extern void EndDeleteNative();

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_delete_node")]
    private static extern int DeleteNodeNative(int id);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_delete_link")]
    private static extern int DeleteLinkNative(int id);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_push_style_color")]
    private static extern void PushStyleColorNative(int styleColor, float r, float g, float b, float a);

    [DllImport(Library, CallingConvention = CallingConvention.Cdecl, EntryPoint = "imgui_node_editor_pop_style_color")]
    private static extern void PopStyleColorNative(int count);
}
