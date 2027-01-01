// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for the kept outline pen of <see cref="PathIcon"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class PathIconTests
{
    /// <summary>The pen is remade when the brush changes and kept while it does not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OutlineFor_FollowsTheBrush()
    {
        var pen = PathIcon.OutlineFor(null, Brushes.Black);
        var changed = PathIcon.OutlineFor(pen, Brushes.Red);

        await Assert.That(ReferenceEquals(PathIcon.OutlineFor(pen, Brushes.Black), pen)).IsTrue();
        await Assert.That(ReferenceEquals(changed, pen)).IsFalse();
        await Assert.That(ReferenceEquals(changed.Brush, Brushes.Red)).IsTrue();
        await Assert.That(PathIcon.OutlineFor(pen, null).Brush).IsNull();
    }
}
