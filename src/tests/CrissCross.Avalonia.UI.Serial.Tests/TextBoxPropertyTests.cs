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

/// <summary>Properties of <see cref="TextBox"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class TextBoxPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>Icon</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icon_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Icon = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Icon,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.IconProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.IconProperty.Name).IsEqualTo(nameof(TextBox.Icon));
    }

    /// <summary>Checks <c>IconPlacement</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconPlacement_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.OneOf(Enum.GetValues<ElementPlacement>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IconPlacement = value;
                return EqualityComparer<ElementPlacement>.Default.Equals(
                    target.IconPlacement,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.IconPlacementProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.IconPlacementProperty.Name).IsEqualTo(nameof(TextBox.IconPlacement));
    }

    /// <summary>Checks <c>PlaceholderText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PlaceholderText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.PlaceholderText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.PlaceholderTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.PlaceholderTextProperty.Name).IsEqualTo(nameof(TextBox.PlaceholderText));
    }

    /// <summary>Checks <c>PlaceholderEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlaceholderEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PlaceholderEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.PlaceholderEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.PlaceholderEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.PlaceholderEnabledProperty.Name).IsEqualTo(nameof(TextBox.PlaceholderEnabled));
    }

    /// <summary>Checks <c>ClearButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ClearButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ClearButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.ClearButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.ClearButtonEnabledProperty.Name).IsEqualTo(nameof(TextBox.ClearButtonEnabled));
    }

    /// <summary>Checks <c>IsTextSelectionEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsTextSelectionEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new TextBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsTextSelectionEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsTextSelectionEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(TextBox.IsTextSelectionEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(TextBox.IsTextSelectionEnabledProperty.Name).IsEqualTo(nameof(TextBox.IsTextSelectionEnabled));
    }
}
