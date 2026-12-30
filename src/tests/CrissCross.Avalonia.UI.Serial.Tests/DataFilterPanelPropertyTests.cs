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

/// <summary>Properties of <see cref="DataFilterPanel"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks <c>FilterState</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterState_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Const(static () => new DataFilterPanelState()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.FilterState = value;
                return EqualityComparer<DataFilterPanelState?>.Default.Equals(
                    target.FilterState,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.FilterStateProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.FilterStateProperty.Name).IsEqualTo(nameof(DataFilterPanel.FilterState));
    }

    /// <summary>Checks <c>SearchText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SearchText = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.SearchText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.SearchTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.SearchTextProperty.Name).IsEqualTo(nameof(DataFilterPanel.SearchText));
    }

    /// <summary>Checks <c>ResultCount</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResultCount_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Int[0, Largest].Select(static value => (int?)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ResultCount = value;
                return EqualityComparer<int?>.Default.Equals(
                    target.ResultCount,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.ResultCountProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.ResultCountProperty.Name).IsEqualTo(nameof(DataFilterPanel.ResultCount));
    }

    /// <summary>Checks <c>ApplyFiltersCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ApplyFiltersCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ApplyFiltersCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ApplyFiltersCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.ApplyFiltersCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.ApplyFiltersCommandProperty.Name).IsEqualTo(nameof(DataFilterPanel.ApplyFiltersCommand));
    }

    /// <summary>Checks <c>ClearFiltersCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearFiltersCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ClearFiltersCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ClearFiltersCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.ClearFiltersCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.ClearFiltersCommandProperty.Name).IsEqualTo(nameof(DataFilterPanel.ClearFiltersCommand));
    }

    /// <summary>Checks filters are cleared only by a command which is set and says it can run.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearFilters_RunsOnlyAWillingCommand()
    {
        var panel = new DataFilterPanel();
        var refusing = new RecordingCommand(static _ => false);
        var willing = new RecordingCommand();
        panel.ClearFilters();
        panel.ClearFiltersCommand = refusing;
        panel.ClearFilters();
        await Assert.That(refusing.Parameters).IsEmpty();
        panel.ClearFiltersCommand = willing;
        panel.ClearFilters();
        await Assert.That(willing.Parameters.Count).IsEqualTo(1);
    }

    /// <summary>Checks <c>AddFilterCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AddFilterCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.AddFilterCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.AddFilterCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.AddFilterCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.AddFilterCommandProperty.Name).IsEqualTo(nameof(DataFilterPanel.AddFilterCommand));
    }

    /// <summary>Checks <c>RemoveFilterCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFilterCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataFilterPanel()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RemoveFilterCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.RemoveFilterCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataFilterPanel.RemoveFilterCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataFilterPanel.RemoveFilterCommandProperty.Name).IsEqualTo(nameof(DataFilterPanel.RemoveFilterCommand));
    }
}
