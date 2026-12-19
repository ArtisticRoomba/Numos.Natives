using System.Runtime.InteropServices;
using ImGuiNET;

namespace ImPlot.Native;

/// <summary>
/// Owns the ImPlot context for an ImGui host.
/// </summary>
/// <remarks>
/// The caller must use one UI thread and keep the ImGui context current for all operations.
/// The caller can use the same plot context in each frame.
/// The caller must call <see cref="Dispose"/> before it releases the ImGui context.
/// </remarks>
public sealed partial class PlotContext : IDisposable
{
    private const string Library = "imgui_node_editor_native";
    private readonly nint _host;
    private nint _handle;
    private bool _sparkline;
    private static PlotContext? _active;

    /// <summary>
    /// Allocates a plot context for the current ImGui context.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// There is no current ImGui context, or ImPlot cannot allocate the plot context.
    /// </exception>
    public PlotContext()
    {
        _host = ImGui.GetCurrentContext();
        if (_host == 0) throw new InvalidOperationException("Create an ImGui context before you create a plot context.");
        GetAllocatorFunctions(out nint allocate, out nint release, out nint user);
        _handle = Create(_host, allocate, release, user);
        if (_handle == 0) throw new InvalidOperationException("Could not create the ImPlot context.");
    }

    /// <summary>
    /// Closes an active plot in this context and releases the ImPlot context.
    /// </summary>
    public void Dispose()
    {
        if (_handle == 0) return;
        if (_active == this) EndPlot();
        Destroy(_handle);
        _handle = 0;
    }

    /// <summary>
    /// Opens a plot in the current ImGui window with the default ImPlot axes and flags.
    /// </summary>
    /// <param name="title">The plot title and ID. No two plots in an ImGui ID scope can have the same ID.</param>
    /// <param name="xLabel">The primary x-axis label, or <see langword="null"/> for no label.</param>
    /// <param name="yLabel">The primary y-axis label, or <see langword="null"/> for no label.</param>
    /// <param name="width">
    /// The frame width in ImGui pixels. The default is the available width minus one pixel,
    /// with the ImPlot style minimum.
    /// </param>
    /// <param name="height">The frame height in ImGui pixels. Zero selects the ImPlot style default.</param>
    /// <returns>
    /// <see langword="true"/> if the plot opens, or <see langword="false"/> if the plot does not open.
    /// </returns>
    /// <remarks>
    /// If this method returns <see langword="true"/>, the caller must call <see cref="EndPlot"/> in a
    /// <see langword="finally"/> block.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="title"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// A plot is active, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public bool BeginPlot(string title, string? xLabel = null, string? yLabel = null, float width = -1, float height = 0)
    {
        CheckContext();
        ArgumentNullException.ThrowIfNull(title);
        if (_active != null) throw new InvalidOperationException("End the current plot before you start another.");
        if (Begin(_host, _handle, title, width, height) == 0) return false;
        _active = this;
        Axes(xLabel, yLabel);
        return true;
    }

    /// <summary>
    /// Opens a plot without axes, a legend, or mouse input.
    /// </summary>
    /// <param name="id">The plot ID within the current ImGui ID scope.</param>
    /// <param name="width">The width in ImGui pixels.</param>
    /// <param name="height">The height in ImGui pixels.</param>
    /// <returns>True when the plot opens. In that case, close it with <see cref="EndPlot"/>.</returns>
    public bool BeginSparkline(string id, float width, float height)
    {
        CheckContext();
        ArgumentNullException.ThrowIfNull(id);
        if (_active != null) throw new InvalidOperationException("End the current plot before you start another.");
        if (BeginCompact(_host, _handle, id, width, height) == 0) return false;
        _active = this;
        _sparkline = true;
        return true;
    }

    /// <summary>
    /// Sets the primary axis limits for this frame and locks both axes against plot input.
    /// </summary>
    /// <param name="xMin">The lower x limit.</param>
    /// <param name="xMax">The upper x limit.</param>
    /// <param name="yMin">The lower y limit.</param>
    /// <param name="yMax">The upper y limit.</param>
    /// <remarks>
    /// Call this after opening the plot and before adding any series.
    /// Each pair of limits must be finite and in strictly increasing order.
    /// </remarks>
    public void SetAxisLimits(double xMin, double xMax, double yMin, double yMax)
    {
        CheckActive();
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(xMin, xMax);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(yMin, yMax);
        if (!double.IsFinite(xMin) || !double.IsFinite(xMax) || !double.IsFinite(yMin) || !double.IsFinite(yMax))
            throw new ArgumentException("Plot limits must be finite.");
        Limits(xMin, xMax, yMin, yMax);
    }

    /// <summary>
    /// Closes the plot that <see cref="BeginPlot"/> opened.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// This context has no active plot, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public void EndPlot()
    {
        CheckActive();
        if (_sparkline)
        {
            EndCompact();
            _sparkline = false;
        }
        else End();
        _active = null;
    }

    /// <summary>
    /// Shows a line with equal intervals between x coordinates in the active plot.
    /// </summary>
    /// <param name="label">The legend label and series ID.</param>
    /// <param name="values">The y coordinates. If the span is empty, this call adds no line.</param>
    /// <param name="step">The interval between x coordinates, in x-axis units.</param>
    /// <param name="start">The first x coordinate, in x-axis units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// This context has no active plot, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public void PlotLine(string label, ReadOnlySpan<float> values, double step = 1, double start = 0)
    {
        CheckSeries(label);
        if (!values.IsEmpty) Line(label, values, values.Length, step, start);
    }

    /// <summary>
    /// Shows a line through the coordinate pairs in the sequence that the spans specify.
    /// </summary>
    /// <param name="label">The legend label and series ID.</param>
    /// <param name="x">The x coordinates. The two spans must have the same length.</param>
    /// <param name="y">The y coordinates. If the spans are empty, this call adds no line.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The coordinate spans have different lengths.</exception>
    /// <exception cref="InvalidOperationException">
    /// This context has no active plot, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public void PlotLine(string label, ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        CheckSeries(label, x.Length, y.Length);
        if (!x.IsEmpty) LineXY(label, x, y, x.Length);
    }

    /// <summary>
    /// Adds a scatter series with one circle for each coordinate pair in the spans.
    /// </summary>
    /// <param name="label">The legend label and series ID.</param>
    /// <param name="x">The x coordinates. The two spans must have the same length.</param>
    /// <param name="y">The y coordinates. If the spans are empty, this call adds no markers.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The coordinate spans have different lengths.</exception>
    /// <exception cref="InvalidOperationException">
    /// This context has no active plot, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public void PlotScatter(string label, ReadOnlySpan<double> x, ReadOnlySpan<double> y)
    {
        CheckSeries(label, x.Length, y.Length);
        if (!x.IsEmpty) Scatter(label, x, y, x.Length);
    }

    /// <summary>
    /// Shows vertical bars. The center of each bar on the x-axis is its zero-based index.
    /// </summary>
    /// <param name="label">The legend label and series ID.</param>
    /// <param name="values">
    /// The y coordinates of the bar ends. Each bar starts at y = 0. If the span is empty, this call adds no bars.
    /// </param>
    /// <param name="width">The width of each bar, in x-axis units.</param>
    /// <exception cref="ArgumentNullException"><paramref name="label"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">
    /// This context has no active plot, or the host ImGui context is not current.
    /// </exception>
    /// <exception cref="ObjectDisposedException">The caller released this context.</exception>
    public void PlotBars(string label, ReadOnlySpan<float> values, double width = 0.67)
    {
        CheckSeries(label);
        if (!values.IsEmpty) Bars(label, values, values.Length, width);
    }

    private void CheckContext()
    {
        ObjectDisposedException.ThrowIf(_handle == 0, this);
        if (ImGui.GetCurrentContext() != _host)
            throw new InvalidOperationException("Make the original ImGui context current.");
    }

    private void CheckActive()
    {
        CheckContext();
        if (_active != this) throw new InvalidOperationException("BeginPlot must return true first.");
    }

    private void CheckSeries(string label, int xCount = 0, int yCount = 0)
    {
        CheckActive();
        ArgumentNullException.ThrowIfNull(label);
        if (xCount != yCount) throw new ArgumentException("The x and y series must have the same length.");
    }

    [LibraryImport("cimgui", EntryPoint = "igGetAllocatorFunctions")]
    private static partial void GetAllocatorFunctions(out nint allocate, out nint release, out nint user);

    [LibraryImport(Library, EntryPoint = "numos_implot_create")]
    private static partial nint Create(nint host, nint allocate, nint release, nint user);

    [LibraryImport(Library, EntryPoint = "numos_implot_destroy")]
    private static partial void Destroy(nint context);

    [LibraryImport(Library, EntryPoint = "numos_implot_begin", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int Begin(nint host, nint context, string title, float width, float height);

    [LibraryImport(Library, EntryPoint = "numos_implot_begin_sparkline", StringMarshalling = StringMarshalling.Utf8)]
    private static partial int BeginCompact(nint host, nint context, string title, float width, float height);

    [LibraryImport(Library, EntryPoint = "numos_implot_axes", StringMarshalling = StringMarshalling.Utf8)]
    private static partial void Axes(string? x, string? y);

    [LibraryImport(Library, EntryPoint = "numos_implot_end")]
    private static partial void End();

    [LibraryImport(Library, EntryPoint = "numos_implot_end_sparkline")]
    private static partial void EndCompact();

    [LibraryImport(Library, EntryPoint = "numos_implot_limits")]
    private static partial void Limits(double xMin, double xMax, double yMin, double yMax);

    [LibraryImport(Library, EntryPoint = "numos_implot_line", StringMarshalling = StringMarshalling.Utf8)]
    private static partial void Line(string label, ReadOnlySpan<float> values, int count, double step, double start);

    [LibraryImport(Library, EntryPoint = "numos_implot_line_xy", StringMarshalling = StringMarshalling.Utf8)]
    private static partial void LineXY(string label, ReadOnlySpan<double> x, ReadOnlySpan<double> y, int count);

    [LibraryImport(Library, EntryPoint = "numos_implot_scatter", StringMarshalling = StringMarshalling.Utf8)]
    private static partial void Scatter(string label, ReadOnlySpan<double> x, ReadOnlySpan<double> y, int count);

    [LibraryImport(Library, EntryPoint = "numos_implot_bars", StringMarshalling = StringMarshalling.Utf8)]
    private static partial void Bars(string label, ReadOnlySpan<float> values, int count, double width);
}
