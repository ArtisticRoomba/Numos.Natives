#include "implot.h"

#if defined(_WIN32)
#define IMPLOT_EXPORT extern "C" __declspec(dllexport)
#else
#define IMPLOT_EXPORT extern "C" __attribute__((visibility("default")))
#endif

IMPLOT_EXPORT ImPlotContext* numos_implot_create(ImGuiContext* host, ImGuiMemAllocFunc allocate,
                                                ImGuiMemFreeFunc release, void* user)
{
    ImGui::SetAllocatorFunctions(allocate, release, user);
    ImPlot::SetImGuiContext(host);
    return ImPlot::CreateContext();
}

IMPLOT_EXPORT void numos_implot_destroy(ImPlotContext* context)
{
    ImPlot::DestroyContext(context);
}

IMPLOT_EXPORT int numos_implot_begin(ImGuiContext* host, ImPlotContext* context,
                                     const char* title, float width, float height)
{
    ImPlot::SetImGuiContext(host);
    ImPlot::SetCurrentContext(context);
    return ImPlot::BeginPlot(title, ImVec2(width, height));
}

IMPLOT_EXPORT void numos_implot_end() { ImPlot::EndPlot(); }

IMPLOT_EXPORT int numos_implot_begin_sparkline(ImGuiContext* host, ImPlotContext* context,
                                               const char* title, float width, float height)
{
    ImPlot::SetImGuiContext(host);
    ImPlot::SetCurrentContext(context);
    ImPlot::PushStyleVar(ImPlotStyleVar_PlotPadding, ImVec2(1, 1));
    if (!ImPlot::BeginPlot(title, ImVec2(width, height),
                          ImPlotFlags_CanvasOnly | ImPlotFlags_NoInputs | ImPlotFlags_NoFrame)) {
        ImPlot::PopStyleVar();
        return 0;
    }
    ImPlot::SetupAxes(nullptr, nullptr, ImPlotAxisFlags_NoDecorations, ImPlotAxisFlags_NoDecorations);
    return 1;
}

IMPLOT_EXPORT void numos_implot_end_sparkline()
{
    ImPlot::EndPlot();
    ImPlot::PopStyleVar();
}

IMPLOT_EXPORT void numos_implot_axes(const char* x, const char* y)
{
    ImPlot::SetupAxes(x, y);
}

IMPLOT_EXPORT void numos_implot_limits(double x_min, double x_max, double y_min, double y_max)
{
    ImPlot::SetupAxesLimits(x_min, x_max, y_min, y_max, ImPlotCond_Always);
}

IMPLOT_EXPORT void numos_implot_line(const char* label, const float* values, int count, double step, double start)
{
    ImPlot::PlotLine(label, values, count, step, start);
}

IMPLOT_EXPORT void numos_implot_line_xy(const char* label, const double* x, const double* y, int count)
{
    ImPlot::PlotLine(label, x, y, count);
}

IMPLOT_EXPORT void numos_implot_scatter(const char* label, const double* x, const double* y, int count)
{
    ImPlot::PlotScatter(label, x, y, count, ImPlotSpec(ImPlotProp_Marker, ImPlotMarker_Circle));
}

IMPLOT_EXPORT void numos_implot_bars(const char* label, const float* values, int count, double width)
{
    ImPlot::PlotBars(label, values, count, width);
}
