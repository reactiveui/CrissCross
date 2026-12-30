// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DynamicScrollBar</c>.</summary>
public sealed partial class DynamicScrollBarPropertyTests
{
    /// <summary>The scroll bar is large while the pointer is over it or the content scrolls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShouldShow_WhilePointedAtOrScrolling()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (over, scrolling) => DynamicScrollBar.ShouldShow(over, scrolling) == (over || scrolling));
        await Task.CompletedTask;
    }
}
