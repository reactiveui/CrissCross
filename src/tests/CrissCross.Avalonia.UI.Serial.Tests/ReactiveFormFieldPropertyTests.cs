// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ReactiveFormField"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ReactiveFormFieldPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Header</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Header_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ReactiveFormField()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Header = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Header,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ReactiveFormField.HeaderProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ReactiveFormField.HeaderProperty.Name).IsEqualTo(nameof(ReactiveFormField.Header));
    }

    /// <summary>Checks <c>HelperText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HelperText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ReactiveFormField()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.HelperText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.HelperText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ReactiveFormField.HelperTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ReactiveFormField.HelperTextProperty.Name).IsEqualTo(nameof(ReactiveFormField.HelperText));
    }

    /// <summary>Checks <c>FieldKey</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FieldKey_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ReactiveFormField()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FieldKey = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.FieldKey,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ReactiveFormField.FieldKeyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ReactiveFormField.FieldKeyProperty.Name).IsEqualTo(nameof(ReactiveFormField.FieldKey));
    }

    /// <summary>Checks <c>State</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ReactiveFormField()),
            Gen.OneOf(Enum.GetValues<FormFieldState>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.State = value;
                return EqualityComparer<FormFieldState>.Default.Equals(
                    target.State,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ReactiveFormField.StateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ReactiveFormField.StateProperty.Name).IsEqualTo(nameof(ReactiveFormField.State));
    }

    /// <summary>Checks <c>IsRequired</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsRequired_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ReactiveFormField()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsRequired = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsRequired,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ReactiveFormField.IsRequiredProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ReactiveFormField.IsRequiredProperty.Name).IsEqualTo(nameof(ReactiveFormField.IsRequired));
    }
}
