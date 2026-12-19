using System.Numerics;
using ImGuiNET;
using ImGuiNodeEditor.Native;
using ImPlot.Native;

namespace Numos.Natives.Tests;

[TestFixture]
[NonParallelizable]
public sealed class PlotPackageTests
{
    [Test]
    public void PlotsAndNodesDrawInTheSameHostWindow()
    {
        nint host = ImGui.CreateContext();
        try
        {
            var io = ImGui.GetIO();
            io.DisplaySize = new Vector2(800, 600);
            io.DeltaTime = 1f / 60;
            io.Fonts.AddFontDefault();
            io.Fonts.GetTexDataAsRGBA32(out nint pixels, out _, out _);
            Assert.That(pixels, Is.Not.Zero);

            using var plot = new PlotContext();
            using var editor = new NodeEditor("");
            Assert.Throws<InvalidOperationException>(() => plot.EndPlot());
            for (int frame = 0; frame < 3; frame++)
            {
                ImGui.NewFrame();
                ImGui.SetNextWindowSize(new Vector2(700, 500));
                ImGui.Begin("Natives");
                int before = ImGui.GetWindowDrawList().VtxBuffer.Size;
                Assert.That(plot.BeginPlot("Pressure", "Time (s)", "Pressure (kPa)", height: 225), Is.True);
                try
                {
                    Assert.Throws<InvalidOperationException>(() => plot.BeginPlot("Nested"));
                    Assert.Throws<ArgumentException>(() => plot.PlotLine("Mismatch", [1d], [1d, 2d]));
                    plot.PlotLine("Empty", []);
                    plot.PlotLine("ΔP", [5f, 2f, 4f], step: 0.5, start: 1);
                    plot.PlotLine("Sample", [0d, 2d], [3d, 4d]);
                    plot.PlotScatter("Points", [1d, 3d], [2d, 5d]);
                    plot.PlotBars("Bars", [2f, 3f, 4f]);
                }
                finally
                {
                    plot.EndPlot();
                }
                Assert.That(ImGui.GetWindowDrawList().VtxBuffer.Size, Is.GreaterThan(before));
                editor.Begin("Graph");
                NodeEditor.BeginNode(1);
                ImGui.TextUnformatted("Pipe");
                NodeEditor.EndNode();
                NodeEditor.End();
                ImGui.End();
                ImGui.Render();
                Assert.That(ImGui.GetDrawData().TotalVtxCount, Is.GreaterThan(0));
            }

            plot.Dispose();
            Assert.Throws<ObjectDisposedException>(() => plot.BeginPlot("Disposed"));
        }
        finally
        {
            ImGui.DestroyContext(host);
        }
    }

    [Test]
    public void RequiresAHostContext()
    {
        Assert.Throws<InvalidOperationException>(() => new PlotContext());
    }
}
