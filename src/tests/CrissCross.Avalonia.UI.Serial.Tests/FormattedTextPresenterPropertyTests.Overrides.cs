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

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks the control never asks for more than the room offered.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MeasureOverride_StaysInsideTheRoom() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.FormattedTextPresenter();
                var room = new global::Avalonia.Size(pick * Registration.Greatest, pick);
                control.Measure(room);
                var wanted = control.DesiredSize;
                return wanted.Width >= 0 && wanted.Width <= room.Width && wanted.Height >= 0 && wanted.Height <= room.Height;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.FormattedTextPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.DocumentProperty,
                        static held => held.Document,
                        static (held, value) => held.Document = value,
                        Registration.Part<Library.FlowDocument>()),
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.ResourceLimitsProperty,
                        static held => held.ResourceLimits,
                        static (held, value) => held.ResourceLimits = value,
                        Registration.Part<ControlResourceLimits>()),
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.DefaultForegroundProperty,
                        static held => held.DefaultForeground,
                        static (held, value) => held.DefaultForeground = value,
                        Registration.Brush(pick)),
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.DefaultFontSizeProperty,
                        static held => held.DefaultFontSize,
                        static (held, value) => held.DefaultFontSize = value,
                        (double)pick),
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.FontTypographyProperty,
                        static held => held.FontTypography,
                        static (held, value) => held.FontTypography = value,
                        Registration.Choice<Library.FontTypography>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet2() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.FormattedTextPresenter();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.FormattedTextPresenter.AppearanceProperty,
                        static held => held.Appearance,
                        static (held, value) => held.Appearance = value,
                        Registration.Choice<Library.TextColor>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
