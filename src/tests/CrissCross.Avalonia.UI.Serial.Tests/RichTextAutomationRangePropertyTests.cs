// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextAutomationRange</c>.</summary>
public sealed class RichTextAutomationRangePropertyTests
{
    /// <summary>The text of the editor.</summary>
    private const string Words = "some words here";

    /// <summary>The furthest a position is asked for.</summary>
    private const int Furthest = 30;

    /// <summary>Checks a range keeps inside the text, reads it, selects it and scrolls to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StartAndEndAndGetTextAndSelectAndScrollIntoViewAndGetBoundingRectangles_AgreeWithTheEditor() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Furthest], Gen.Int[0, Furthest], Gen.Bool, Drawn.Of).Sample(
            static (start, length, top) =>
            {
                RichTextBox editor = new() { Text = Words };
                using ControlHost host = new(editor);
                RichTextBoxAutomationPeer peer = new(editor);
                var from = Math.Min(start, Words.Length);
                var range = peer.GetRange(from, Math.Min(length, Words.Length - from));
                range.Select();
                range.ScrollIntoView(top);
                range.ScrollIntoView();
                var selected = peer.SelectionRange;
                return Every.One(
                    range.Start >= 0 && range.End >= range.Start && range.End <= Words.Length,
                    selected.Start == range.Start && selected.End == range.End,
                    range.GetText() == Words[range.Start..range.End],
                    range.GetText(0).Length == 0,
                    range.GetBoundingRectangles() is not null);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
