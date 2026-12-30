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

/// <summary>Checks the foreground of an icon.</summary>
public sealed partial class IconElementPropertyTests
{
    /// <summary>The foreground of an icon keeps the brush it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Foreground_KeepsTheBrush()
    {
        ProbeIcon icon = new() { Foreground = Brushes.Red };
        await Assert.That(ReferenceEquals(icon.Foreground, Brushes.Red)).IsTrue();
    }
}
