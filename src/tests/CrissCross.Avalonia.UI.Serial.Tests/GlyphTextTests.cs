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

/// <summary>Tests for <see cref="GlyphText"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class GlyphTextTests
{
    /// <summary>A font size.</summary>
    private const double Size = 16;

    /// <summary>The layout is kept while the look stays the same and remade when it changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task For_RemakesTheLayoutOnlyWhenTheLookChanges()
    {
        var look = new GlyphAppearance("A", FontFamily.Default, FontStyle.Normal, FontWeight.Normal, Size, Brushes.Black);
        var first = default(GlyphText).For(in look);
        var bigger = look with { Size = Size + Size };
        var red = look with { Foreground = Brushes.Red };

        await Assert.That(ReferenceEquals(first.For(in look).Text, first.Text)).IsTrue();
        await Assert.That(ReferenceEquals(first.For(in bigger).Text, first.Text)).IsFalse();
        await Assert.That(ReferenceEquals(first.For(in red).Text, first.Text)).IsFalse();
    }
}
