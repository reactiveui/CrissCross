// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextSelection</c>.</summary>
public sealed class TextSelectionTests
{
    /// <summary>Verifies selecting the positions already selected keeps the pointers, and other positions replace them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_TheSamePositions_KeepsThePointers()
    {
        const int First = 1;
        const int Last = 4;
        const int Further = 5;
        var document = new FlowDocument();
        document.SetText("one two");
        var selection = new TextSelection(document);
        selection.Select(First, Last);
        var start = selection.Start;
        var end = selection.End;

        selection.Select(First, Last);

        await Assert.That(ReferenceEquals(selection.Start, start)).IsTrue();
        await Assert.That(ReferenceEquals(selection.End, end)).IsTrue();

        selection.Select(First, Further);

        await Assert.That(selection.Start.Offset).IsEqualTo(First);
        await Assert.That(selection.End.Offset).IsEqualTo(Further);
    }
}
