using System.Numerics;
using ImGuiNET;
using ImGuiNodeEditor.Native;

namespace Numos.Natives.Tests;

[TestFixture]
[NonParallelizable]
public sealed class NodeEditorPackageTests
{
    [Test]
    public void PackagedEditorUsesTheHostImGuiContext()
    {
        string path = Path.Combine(Path.GetTempPath(), $"node-editor-native-test-{Guid.NewGuid():N}.json");
        nint context = ImGui.CreateContext();
        try
        {
            var io = ImGui.GetIO();
            io.DisplaySize = new Vector2(800, 600);
            io.DeltaTime = 1f / 60;
            io.Fonts.AddFontDefault();
            io.Fonts.GetTexDataAsRGBA32(out nint pixels, out _, out _);
            Assert.That(pixels, Is.Not.Zero);

            using var editor = new NodeEditor(path);
            for (int frame = 0; frame < 3; frame++)
            {
                ImGui.NewFrame();
                ImGui.SetNextWindowSize(new Vector2(700, 500));
                ImGui.Begin("Package test");
                editor.Begin("PackageTest");
                NodeEditor.SetNodePosition(1, new Vector2(40, 60));
                NodeEditor.BeginNode(1);
                ImGui.TextUnformatted("Node");
                NodeEditor.EndNode();
                NodeEditor.End();
                ImGui.End();
                ImGui.Render();
            }

            Assert.That(ImGui.GetDrawData().TotalVtxCount, Is.GreaterThan(0));
            Assert.That(NodeEditor.GetNodePosition(1), Is.EqualTo(new Vector2(40, 60)));
        }
        finally
        {
            ImGui.DestroyContext(context);
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
