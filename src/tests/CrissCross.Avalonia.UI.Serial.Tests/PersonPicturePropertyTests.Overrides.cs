// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using Library = CrissCross.Reactive.Avalonia.UI.Controls;
#else
using Library = CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Checks a template with none of the expected parts can be applied again and again.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnApplyTemplate_CopesWithATemplateWithoutParts() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static pick =>
            {
                var control = new Library.PersonPicture
                {
                    Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.PersonPicture>(static (_, _) => new global::Avalonia.Controls.Border()),
                };
                using var host = new ControlHost(control);
                control.Template = new global::Avalonia.Controls.Templates.FuncControlTemplate<Library.PersonPicture>(static (_, _) => new global::Avalonia.Controls.Panel());
                control.Width = pick;
                control.ApplyTemplate();
                return control.IsLoaded && Math.Abs(control.Width - pick) < double.Epsilon;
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
                var control = new Library.PersonPicture();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PersonPicture.DisplayNameProperty,
                        static held => held.DisplayName,
                        static (held, value) => held.DisplayName = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.PersonPicture.InitialsProperty,
                        static held => held.Initials,
                        static (held, value) => held.Initials = value,
                        $"value {pick}"),
                    Registration.Shares(
                        control,
                        Library.PersonPicture.IsGroupProperty,
                        static held => held.IsGroup,
                        static (held, value) => held.IsGroup = value,
                        Registration.Flag(pick)),
                    Registration.Shares(
                        control,
                        Library.PersonPicture.BadgeNumberProperty,
                        static held => held.BadgeNumber,
                        static (held, value) => held.BadgeNumber = value,
                        pick),
                    Registration.Shares(
                        control,
                        Library.PersonPicture.BadgeGlyphProperty,
                        static held => held.BadgeGlyph,
                        static (held, value) => held.BadgeGlyph = value,
                        $"value {pick}"));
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
                var control = new Library.PersonPicture();
                return Every.One(
                    Registration.Shares(
                        control,
                        Library.PersonPicture.BadgeTextProperty,
                        static held => held.BadgeText,
                        static (held, value) => held.BadgeText = value,
                        $"value {pick}"));
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
