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
using ProcessValueIndicator = CrissCross.Reactive.WinUI.UI.Controls.ProcessValueIndicator;
using ProcessValueState = CrissCross.Reactive.ProcessValueState;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross;
using CrissCross.WinUI.UI.Controls;
using ProcessValueIndicator = CrissCross.WinUI.UI.Controls.ProcessValueIndicator;
using ProcessValueState = CrissCross.ProcessValueState;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ProcessValueIndicator"/>.</summary>
public sealed partial class ProcessValueIndicatorPropertyTests
{
    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ProcessValueIndicator(),
                SettingCheck.Of<ProcessValueIndicator, ProcessValueState?>(
                    nameof(ProcessValueIndicator.State),
                    Gen.Select(
                        Gen.String.Null(),
                        ValidValues.Number.Nullable(),
                        Gen.String.Null(),
                        ValidValues.Number,
                        ValidValues.Number,
                        static (@label, @value, @unit, @minimum, @maximum) => new ProcessValueState(@label, @value, @unit, @minimum, @maximum)).Null(),
                    static (owner, value) => owner.State = value,
                    static owner => owner.State),
                SettingCheck.Of<ProcessValueIndicator, ProcessValueState?>(
                    nameof(ProcessValueIndicator.State),
                    Gen.Select(
                        Gen.String.Null(),
                        ValidValues.Number.Nullable(),
                        Gen.String.Null(),
                        ValidValues.Number,
                        ValidValues.Number,
                        static (@label, @value, @unit, @minimum, @maximum) => new ProcessValueState(@label, @value, @unit, @minimum, @maximum)).Null(),
                    static (owner, value) => owner.SetValue(ProcessValueIndicator.StateProperty, value),
                    static owner => owner.State)) > 0)).IsTrue();
}
