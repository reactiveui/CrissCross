// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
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

/// <summary>Checks the block that draws a symbol.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>The space offered to the icon.</summary>
    private const int Room = 100;

    /// <summary>An icon that has been laid out has a block that draws it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextBlock_DrawsTheSymbol()
    {
        Exposed icon = new() { Symbol = SymbolRegular.Home24 };
        var before = icon.Block;
        icon.Measure(new(Room, Room));
        await Assert.That(before is null && icon.Block is not null).IsTrue();
    }

    /// <summary>A symbol icon whose block the test can read.</summary>
    private sealed class Exposed : SymbolIcon
    {
        /// <summary>Gets the block.</summary>
        internal System.Windows.Controls.TextBlock? Block => TextBlock;
    }
}
