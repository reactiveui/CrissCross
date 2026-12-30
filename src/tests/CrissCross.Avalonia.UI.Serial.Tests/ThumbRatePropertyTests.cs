// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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
using ReactiveUI;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ThumbRate"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ThumbRatePropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks a listener hears a raised state change once for every time, until it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StateChanged_ReachesListenersUntilTheyLeave()
    {
        var rate = new ThumbRate();
        var heard = 0;

        Gen.Int[1, 3].Sample(
            times =>
            {
                heard = 0;
                rate.StateChanged += Hear;
                RaiseAll(times);
                rate.StateChanged -= Hear;
                RaiseAll(times);
                return heard == times;
            },
            threads: 1);

        await Assert.That(heard).IsGreaterThan(0);

        void Hear(object? sender, global::Avalonia.Interactivity.RoutedEventArgs args) => heard += ReferenceEquals(sender, args.Source) ? 1 : 0;

        void RaiseAll(int times)
        {
            for (var index = 0; index < times; index++)
            {
                rate.RaiseEvent(new(ThumbRate.StateChangedEvent));
            }
        }
    }

    /// <summary>Checks <c>State</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.OneOf(Enum.GetValues<ThumbRateState>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.State = value;
                return EqualityComparer<ThumbRateState>.Default.Equals(
                    target.State,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.StateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.StateProperty.Name).IsEqualTo(nameof(ThumbRate.State));
    }

    /// <summary>Checks <c>ThumbUpCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThumbUpCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ThumbUpCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ThumbUpCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.ThumbUpCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.ThumbUpCommandProperty.Name).IsEqualTo(nameof(ThumbRate.ThumbUpCommand));
    }

    /// <summary>Checks <c>ThumbDownCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThumbDownCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ThumbDownCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ThumbDownCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.ThumbDownCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.ThumbDownCommandProperty.Name).IsEqualTo(nameof(ThumbRate.ThumbDownCommand));
    }

    /// <summary>Checks <c>ThumbSize</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ThumbSize_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ThumbSize = value;
                return EqualityComparer<double>.Default.Equals(
                    target.ThumbSize,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.ThumbSizeProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.ThumbSizeProperty.Name).IsEqualTo(nameof(ThumbRate.ThumbSize));
    }

    /// <summary>Checks <c>SelectedBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.SelectedBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.SelectedBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.SelectedBrushProperty.Name).IsEqualTo(nameof(ThumbRate.SelectedBrush));
    }

    /// <summary>Checks <c>UnselectedBrush</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnselectedBrush_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ThumbRate()),
            Gen.UInt.Select(static value => (global::Avalonia.Media.IBrush)new global::Avalonia.Media.SolidColorBrush(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.UnselectedBrush = value;
                return EqualityComparer<global::Avalonia.Media.IBrush>.Default.Equals(
                    target.UnselectedBrush,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ThumbRate.UnselectedBrushProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ThumbRate.UnselectedBrushProperty.Name).IsEqualTo(nameof(ThumbRate.UnselectedBrush));
    }
}
