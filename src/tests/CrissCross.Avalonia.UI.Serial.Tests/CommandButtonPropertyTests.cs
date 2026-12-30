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

/// <summary>Properties of <see cref="CommandButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class CommandButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>State</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CommandButton()),
            Gen.OneOf(Enum.GetValues<CommandButtonState>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.State = value;
                return EqualityComparer<CommandButtonState>.Default.Equals(
                    target.State,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CommandButton.StateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CommandButton.StateProperty.Name).IsEqualTo(nameof(CommandButton.State));
    }

    /// <summary>Checks <c>IsExecuting</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsExecuting_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CommandButton()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsExecuting = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsExecuting,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CommandButton.IsExecutingProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CommandButton.IsExecutingProperty.Name).IsEqualTo(nameof(CommandButton.IsExecuting));
    }

    /// <summary>Checks <c>Progress</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Progress_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CommandButton()),
            Gen.Int[0, Largest].Select(static value => (double)value).Select(static value => (double?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Progress = value;
                return EqualityComparer<double?>.Default.Equals(
                    target.Progress,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CommandButton.ProgressProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CommandButton.ProgressProperty.Name).IsEqualTo(nameof(CommandButton.Progress));
    }

    /// <summary>Checks <c>ExecutingContent</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExecutingContent_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CommandButton()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ExecutingContent = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.ExecutingContent,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CommandButton.ExecutingContentProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CommandButton.ExecutingContentProperty.Name).IsEqualTo(nameof(CommandButton.ExecutingContent));
    }

    /// <summary>Checks <c>ErrorContent</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ErrorContent_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new CommandButton()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ErrorContent = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.ErrorContent,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(CommandButton.ErrorContentProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(CommandButton.ErrorContentProperty.Name).IsEqualTo(nameof(CommandButton.ErrorContent));
    }
}
