// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the foreground of an icon source.</summary>
public sealed partial class IconSourcePropertyTests
{
    /// <summary>The foreground of a user's own icon source keeps the brush it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Foreground_KeepsTheBrush()
    {
        OwnSource source = new() { Foreground = Brushes.Red };
        await Assert.That(ReferenceEquals(source.Foreground, Brushes.Red) && source.CreateIconElement() is SymbolIcon).IsTrue();
    }

    /// <summary>An icon source of the test's own.</summary>
    private sealed class OwnSource : IconSource
    {
        /// <inheritdoc/>
        public override IIconElement CreateIconElement() => new SymbolIcon();
    }
}
