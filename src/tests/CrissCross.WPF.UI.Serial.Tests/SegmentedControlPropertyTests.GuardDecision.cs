// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif
using GridViewColumn = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.GridViewColumn;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SegmentedControl</c>.</summary>
public sealed partial class SegmentedControlPropertyTests
{
    /// <summary>A segmented control keeps its items when its state is cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SegmentedControl_KeepsItsItemsWithoutAState()
    {
        var control = new SegmentedControl { SelectionState = new([], null) };
        var items = control.ItemsSource;
        control.SelectionState = null;
        await Assert.That(ReferenceEquals(control.ItemsSource, items)).IsTrue();
    }
}
