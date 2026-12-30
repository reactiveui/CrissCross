// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="DocumentPageWindows"/>.</summary>
public sealed class DocumentPageWindowsTests
{
    /// <summary>The number of segments of the test document.</summary>
    private const int Segments = 6;

    /// <summary>The first segment of the middle paragraph.</summary>
    private const int MiddleSegment = 2;

    /// <summary>The first segment of the last paragraph.</summary>
    private const int LastSegment = 4;

    /// <summary>The character offset of the middle paragraph.</summary>
    private const int MiddleOffset = 10;

    /// <summary>The height of each paragraph of the test document.</summary>
    private const double Height = 100D;

    /// <summary>Checks a window holds the shown paragraphs and one on each side.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Select_KeepsOneParagraphEachSide()
    {
        DocumentPageWindows.Boundary[] boundaries =
        [
            new(0, 0, 0),
            new(MiddleSegment, MiddleOffset, Height),
            new(LastSegment, MiddleOffset + MiddleOffset, Height + Height),
        ];

        var top = DocumentPageWindows.Select(boundaries, Segments, 0, 1, false);
        var bottom = DocumentPageWindows.Select(boundaries, Segments, Height + Height + 1, Height + Height + Height, false);

        await Assert.That(top.First).IsEqualTo(0);
        await Assert.That(top.Count).IsEqualTo(boundaries[2].Segment);
        await Assert.That(bottom.First).IsEqualTo(boundaries[1].Segment);
        await Assert.That(bottom.Count).IsEqualTo(Segments - boundaries[1].Segment);
        await Assert.That(bottom.Top).IsEqualTo(Height);
    }

    /// <summary>Checks segments past the end are not taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Take_StopsAtTheEnd() =>
        await Assert.That(DocumentPageWindows.Take([new(string.Empty, 0)], 1, 1)).IsEmpty();
}
