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

/// <summary>Properties of <see cref="MessageBox"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>ShowTitle</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowTitle_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ShowTitle = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.ShowTitle,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.ShowTitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.ShowTitleProperty.Name).IsEqualTo(nameof(MessageBox.ShowTitle));
    }

    /// <summary>Checks <c>PrimaryButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PrimaryButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.PrimaryButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.PrimaryButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.PrimaryButtonTextProperty.Name).IsEqualTo(nameof(MessageBox.PrimaryButtonText));
    }

    /// <summary>Checks <c>SecondaryButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SecondaryButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.SecondaryButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.SecondaryButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.SecondaryButtonTextProperty.Name).IsEqualTo(nameof(MessageBox.SecondaryButtonText));
    }

    /// <summary>Checks <c>CloseButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CloseButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.CloseButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.CloseButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.CloseButtonTextProperty.Name).IsEqualTo(nameof(MessageBox.CloseButtonText));
    }

    /// <summary>Checks <c>IsPrimaryButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPrimaryButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsPrimaryButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsPrimaryButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.IsPrimaryButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.IsPrimaryButtonEnabledProperty.Name).IsEqualTo(nameof(MessageBox.IsPrimaryButtonEnabled));
    }

    /// <summary>Checks <c>IsSecondaryButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSecondaryButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new MessageBox()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsSecondaryButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsSecondaryButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(MessageBox.IsSecondaryButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(MessageBox.IsSecondaryButtonEnabledProperty.Name).IsEqualTo(nameof(MessageBox.IsSecondaryButtonEnabled));
    }
}
