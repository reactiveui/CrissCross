// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SnackbarPresenter</c>.</summary>
public sealed partial class SnackbarPresenterPropertyTests
{
    /// <summary>Checks registrations and accessors of the control hold the same values.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task RegistrationsAndAccessors_ShareValues() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.SnackbarPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.SnackbarPresenter.ResourceLimitsProperty,
                        static held => held.ResourceLimits,
                        static (held, value) => held.ResourceLimits = value,
                        Registration.Part<ControlResourceLimits>()),
                    Registration.Reads(control, Library.SnackbarPresenter.SnackbarContentProperty, static held => held.SnackbarContent));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
