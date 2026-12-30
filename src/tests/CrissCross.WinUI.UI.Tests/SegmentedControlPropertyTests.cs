// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;
using SegmentItem = CrissCross.Reactive.SegmentItem;
using SegmentedControl = CrissCross.Reactive.WinUI.UI.Controls.SegmentedControl;
using SegmentedSelectionState = CrissCross.Reactive.SegmentedSelectionState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using SegmentItem = CrissCross.SegmentItem;
using SegmentedControl = CrissCross.WinUI.UI.Controls.SegmentedControl;
using SegmentedSelectionState = CrissCross.SegmentedSelectionState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="SegmentedControl"/>.</summary>
public sealed partial class SegmentedControlPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new SegmentedControl(),
                SettingCheck.Of<SegmentedControl, string?>(
                    nameof(SegmentedControl.SelectedKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.SelectedKey = value,
                    static owner => owner.SelectedKey),
                SettingCheck.Of<SegmentedControl, string?>(
                    nameof(SegmentedControl.SelectedKey),
                    Gen.String.Null(),
                    static (owner, value) => owner.SetValue(SegmentedControl.SelectedKeyProperty, value),
                    static owner => owner.SelectedKey),
                SettingCheck.Of<SegmentedControl, ICommand?>(
                    nameof(SegmentedControl.SelectionChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SelectionChangedCommand = value,
                    static owner => owner.SelectionChangedCommand),
                SettingCheck.Of<SegmentedControl, ICommand?>(
                    nameof(SegmentedControl.SelectionChangedCommand),
                    ValidValues.Command.Null(),
                    static (owner, value) => owner.SetValue(SegmentedControl.SelectionChangedCommandProperty, value),
                    static owner => owner.SelectionChangedCommand)) > 0)).IsTrue();

    /// <summary>A new selection state is kept, and its key becomes the selected key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionState_SetsTheSelectedKey()
    {
        var failures = 0;
        var inputs = 0;
        Gen.Select(Gen.String, Gen.String, Gen.Bool, static (key, text, isEnabled) => new SegmentItem(key, text, isEnabled))
            .Array[0, 8]
            .Select(static items => new SegmentedSelectionState(items))
            .Sample(
                state =>
                {
                    inputs++;
                    var control = new SegmentedControl { SelectedKey = "before", SelectionState = state };
                    failures += ReferenceEquals(control.SelectionState, state) && control.SelectedKey == state.SelectedKey ? 0 : 1;
                },
                threads: 1);
        _ = Task.CompletedTask;

        await Assert.That(failures).IsEqualTo(0);
        await Assert.That(inputs).IsGreaterThan(0);
    }
}
