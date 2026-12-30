// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using Editor = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using Editor = CrissCross.Avalonia.UI.Controls.RichTextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks points lead to the nearest text, before and after the editor is shown.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RichTextViewGeometryTests
{
    /// <summary>A font size.</summary>
    private const double FontSize = 10;

    /// <summary>The middle of a line, or of a letter.</summary>
    private const double Middle = 0.5;

    /// <summary>Checks an estimate finds the line and column, for every line ending, and stays on its line.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Estimate_FindsTheLineAndColumn()
    {
        const int most = 5;
        var letter = RichTextViewGeometry.EstimateLetterSize(FontSize);
        var lines = Gen.String[Gen.Char['a', 'z'], 0, most].Array[1, most];
        var ending = Gen.OneOf("\n", "\r\n");
        Gen.Select(lines, ending, Gen.Int[0, most], Gen.Int[0, most + 1], Drawn.Of).Sample((all, end, line, column) =>
        {
            var text = string.Join(end, all);
            var expected = text.Length;
            if (line < all.Length)
            {
                expected = Math.Min(column, all[line].Length);
                for (var index = 0; index < line; index++)
                {
                    expected += all[index].Length + end.Length;
                }
            }

            return RichTextViewGeometry.EstimatePosition(text, new(column * letter.Width, (line + Middle) * letter.Height), FontSize) == expected;
        });

        await Assert.That(RichTextViewGeometry.EstimatePosition("ab\ncd", new(-1, -1), FontSize)).IsEqualTo(0);
        await Assert.That(RichTextViewGeometry.EstimateLetterSize(0)).IsEqualTo(new(1, 1));
    }

    /// <summary>Checks an editor that was never shown answers from the estimate.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HiddenEditor_UsesTheEstimate()
    {
        const string text = "ab";
        var editor = new Editor { FontSize = FontSize };
        await Assert.That(editor.GetPositionFromPoint(default, snapToText: false)!.Offset).IsEqualTo(0);
        editor.SetHtml(text);
        var letter = RichTextViewGeometry.EstimateLetterSize(FontSize);
        await Assert.That(editor.GetPositionFromPoint(new(letter.Width, 0), snapToText: false)!.Offset).IsEqualTo(1);
        await Assert.That(editor.GetPositionFromPoint(new(letter.Width * (text.Length + 1), 0), snapToText: false)).IsNull();
    }

    /// <summary>Checks a point beside a wrapped line finds the nearest end of that line.</summary>
    /// <param name="mode">The view of the editor.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(RichTextEditMode.Edit)]
    [Arguments(RichTextEditMode.Display)]
    public async Task PointBesideAWrappedLine_FindsThatLine(RichTextEditMode mode)
    {
        const double width = 120;
        const double outside = -50;
        var editor = new Editor { Width = width, EditMode = mode, TextWrapping = TextWrapping.Wrap };
        editor.SetHtml("several words that are much too long to fit on one line");
        using var host = new ControlHost(editor);
        var line = editor.GetAutomationUnitRanges(pages: false)[1];
        var letter = editor.GetAutomationRangeRectangles(line.Start, 1)[0];
        var place = host.Window.TranslatePoint(letter.Center, editor)!.Value;

        await Assert.That(line.Start).IsGreaterThan(0);
        await Assert.That(editor.GetPositionFromPoint(place.WithX(outside), snapToText: true)!.Offset).IsEqualTo(line.Start);
        await Assert.That(editor.GetPositionFromPoint(place.WithX(outside), snapToText: false)).IsNull();
    }
}
