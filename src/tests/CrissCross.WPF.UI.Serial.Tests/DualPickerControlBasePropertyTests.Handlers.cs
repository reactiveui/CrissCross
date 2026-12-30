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

/// <summary>Checks the less used members of <c>DualPickerControlBase</c>.</summary>
public sealed partial class DualPickerControlBasePropertyTests
{
    /// <summary>A colour handler can be added and removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorChanged_CanBeFollowedAndLeft()
    {
        Plain picker = new();
        var raised = 0;
        EventHandler<RoutedEventArgs> handler = (_, _) => raised++;
        picker.ColorChanged += handler;
        picker.ColorChanged -= handler;
        await Assert.That(raised).IsEqualTo(0);
    }

    /// <summary>A picker of the test's own.</summary>
    private sealed class Plain : DualPickerControlBase;
}
