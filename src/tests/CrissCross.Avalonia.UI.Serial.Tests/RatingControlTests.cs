// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for the star clip of <see cref="RatingControl"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class RatingControlTests
{
    /// <summary>The clip is kept while it shows the same part of the star.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClipFor_FollowsThePartShown()
    {
        const double width = 8;
        const double height = 16;
        Rect square = new(0, 0, height, height);
        Rect part = new(0, 0, width, height);
        var clip = RatingControl.ClipFor(null, width, height);

        await Assert.That(ReferenceEquals(RatingControl.ClipFor(clip, width, height), clip)).IsTrue();
        await Assert.That(RatingControl.ClipFor(clip, height, height).Bounds).IsEqualTo(square);
        await Assert.That(RatingControl.ClipFor(new EllipseGeometry(), width, height).Bounds).IsEqualTo(part);
    }
}
