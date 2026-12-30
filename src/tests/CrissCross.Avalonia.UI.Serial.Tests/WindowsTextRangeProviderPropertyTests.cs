// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsTextRangePropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsTextRangeProvider</c>.</summary>
public sealed class WindowsTextRangeProviderPropertyTests
{
    /// <summary>Checks moving, expanding, searching and selecting agree with the model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task Ranges_AgreeWithAModelOfTwoOffsets()
    {
        var word = Gen.OneOf(Gen.Const("a"), Gen.Const("bb"), Gen.Const("Ab"), Gen.Const("c"));
        var step = Gen.Select(Gen.Int[0, Kinds - 1], Gen.Bool, Gen.Bool, Gen.Int[0, Units.Count - 1], Gen.Int[-Furthest, Furthest], word, Drawn.Of);

        Gen.Select(word.Array[0, Furthest], step.Array[0, Operations], Drawn.Of).Sample(
            static (words, steps) => Follows(string.Join(' ', words), steps),
            threads: 1);

        await Assert.That(Follows("a bb", [])).IsTrue();
    }

    /// <summary>Checks a shown editor gives rectangles, visible ranges and points that agree with its ranges.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task ShownText_HasRectanglesAndVisibleRanges()
    {
        Gen.Int[0, Furthest].Sample(
            static count =>
            {
                var text = string.Join(' ', Enumerable.Repeat("word", count));
                var editor = new RichTextBox { Text = text };
                var window = new Window { Content = editor };
                window.Show();
                try
                {
                    window.UpdateLayout();
                    using var context = SilentAutomationCalls.Context(window);
                    var node = context.Node(new RichTextBoxAutomationPeer(editor));
                    var provider = (IWindowsTextProvider)node.GetPatternProvider(TextPatternId)!;
                    var all = provider.GetDocumentRange();
                    var rectangles = all.GetBoundingRectangles();
                    var visible = provider.GetVisibleRanges();
                    all.ScrollIntoView(true);
                    var isShape = count == 0 ? rectangles.Length == 0 : rectangles.Length >= RectangleValues && rectangles.Length % RectangleValues == 0;
                    var isVisible = count == 0 ? visible.Length <= 1 : visible.Length == 1 && visible[0].GetText(-1) == text;
                    var isPoint = count == 0 || provider.RangeFromPoint(new(rectangles[0] + 1, rectangles[1] + 1)).GetText(-1).Length == 0;
                    return isShape
                        && isVisible
                        && isPoint
                        && all.GetChildren().Length == 0
                        && provider.GetSupportedTextSelection() == WindowsSupportedTextSelection.Single;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: Operations,
            threads: 1);

        await Assert.That(Units.Count).IsEqualTo(RectangleValues);
    }
}
