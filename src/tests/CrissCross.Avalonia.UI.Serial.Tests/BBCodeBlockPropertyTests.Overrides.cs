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

/// <summary>Tests for <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>Checks reacting to a change leaves each value as it was set.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPropertyChanged_KeepsEveryValueSet1() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.BBCodeBlock();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.BBCodeProperty,
                        static held => held.BBCode,
                        static (held, value) => held.BBCode = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.CommandProperty,
                        static held => held.Command,
                        static (held, value) => held.Command = value,
                        Registration.Command()),
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.CommandParameterProperty,
                        static held => held.CommandParameter,
                        static (held, value) => held.CommandParameter = value,
                        Registration.Text(pick)),
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.OpenExternalLinksProperty,
                        static held => held.OpenExternalLinks,
                        static (held, value) => held.OpenExternalLinks = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.ResourceLimitsProperty,
                        static held => held.ResourceLimits,
                        static (held, value) => held.ResourceLimits = value,
                        Registration.Part<ControlResourceLimits>()));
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
                var control = new Library.BBCodeBlock();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.FontTypographyProperty,
                        static held => held.FontTypography,
                        static (held, value) => held.FontTypography = value,
                        Registration.Choice<Library.FontTypography>(pick)),
                    Registration.Shares(
                        control,
                        Library.BBCodeBlock.AppearanceProperty,
                        static held => held.Appearance,
                        static (held, value) => held.Appearance = value,
                        Registration.Choice<Library.TextColor>(pick)));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
