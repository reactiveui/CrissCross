// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>SegmentedControl</c>.</summary>
public sealed partial class SegmentedControlTests
{
    /// <summary>Clearing the shared state of a segmented control keeps what it showed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task SegmentedControl_WithoutAState_KeepsItsSegments()
    {
        var shown = string.Empty;
        var control = new SegmentedControl { SelectionState = new(new SegmentItem[] { new("day", "Day"), new("week", "Week") }) };
        control.SelectedKey = "week";
        control.SelectionState = null;
        shown = $"{control.Items.Count} {control.SelectedKey}";

        await Assert.That(shown).IsEqualTo("2 week");
    }
}
