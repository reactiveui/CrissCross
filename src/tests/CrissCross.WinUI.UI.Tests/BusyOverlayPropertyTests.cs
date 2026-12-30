// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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
using BusyOperation = CrissCross.Reactive.BusyOperation;
using BusyOverlay = CrissCross.Reactive.WinUI.UI.Controls.BusyOverlay;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using BusyOperation = CrissCross.BusyOperation;
using BusyOverlay = CrissCross.WinUI.UI.Controls.BusyOverlay;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="BusyOverlay"/>.</summary>
public sealed partial class BusyOverlayPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BusyOverlay(),
                SettingCheck.Of<BusyOverlay, BusyOperation?>(
                    nameof(BusyOverlay.Operation),
                    Gen.Select(
                        Gen.String,
                        Gen.String.Null(),
                        ValidValues.Number.Nullable(),
                        ValidValues.Command.Null(),
                        static (@title, @message, @progress, @cancelCommand) => new BusyOperation(@title, @message, @progress, @cancelCommand)).Null(),
                    static (owner, value) => owner.Operation = value,
                    static owner => owner.Operation),
                SettingCheck.Of<BusyOverlay, BusyOperation?>(
                    nameof(BusyOverlay.Operation),
                    Gen.Select(
                        Gen.String,
                        Gen.String.Null(),
                        ValidValues.Number.Nullable(),
                        ValidValues.Command.Null(),
                        static (@title, @message, @progress, @cancelCommand) => new BusyOperation(@title, @message, @progress, @cancelCommand)).Null(),
                    static (owner, value) => owner.SetValue(BusyOverlay.OperationProperty, value),
                    static owner => owner.Operation)) > 0)).IsTrue();

    /// <summary>Checks IsBusy, which also changes other settings, on its own.</summary>
    /// <returns>A task that completes with the check.</returns>
    [Test]
    public async Task IsBusy_KeepsItsValue() =>
        await Assert.That((SettingCheck.Holds(
                static () => new BusyOverlay(),
                SettingCheck.Of<BusyOverlay, bool>(nameof(BusyOverlay.IsBusy), Gen.Bool, static (owner, value) => owner.IsBusy = value, static owner => owner.IsBusy),
                SettingCheck.Of<BusyOverlay, bool>(
                    nameof(BusyOverlay.IsBusy),
                    Gen.Bool,
                    static (owner, value) => owner.SetValue(BusyOverlay.IsBusyProperty, value),
                    static owner => owner.IsBusy)) > 0)).IsTrue();
}
