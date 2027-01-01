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

/// <summary>Tests for <see cref="ColorHexText"/>.</summary>
public sealed class ColorHexTextTests
{
    /// <summary>The text is made again only when the color or the alpha choice changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task For_ReusesTheTextOfTheSameInput()
    {
        var color = Color.Parse("#01020304");
        var first = default(ColorHexText).For(color, true);

        await Assert.That(first.Value).IsEqualTo("#01020304");
        await Assert.That(ReferenceEquals(first.For(color, true).Value, first.Value)).IsTrue();
        await Assert.That(first.For(color, false).Value).IsEqualTo("#020304");
        await Assert.That(first.For(Colors.White, true).Value).IsEqualTo("#FFFFFFFF");
    }
}
