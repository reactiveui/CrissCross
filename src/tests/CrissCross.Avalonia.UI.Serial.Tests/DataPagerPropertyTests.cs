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

/// <summary>Properties of <see cref="DataPager"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class DataPagerPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>PageRequestCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PageRequestCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataPager()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PageRequestCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.PageRequestCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataPager.PageRequestCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataPager.PageRequestCommandProperty.Name).IsEqualTo(nameof(DataPager.PageRequestCommand));
    }

    /// <summary>Checks <c>SortKey</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortKey_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataPager()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SortKey = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.SortKey,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataPager.SortKeyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataPager.SortKeyProperty.Name).IsEqualTo(nameof(DataPager.SortKey));
    }

    /// <summary>Checks <c>SortDescending</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SortDescending_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new DataPager()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SortDescending = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.SortDescending,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(DataPager.SortDescendingProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(DataPager.SortDescendingProperty.Name).IsEqualTo(nameof(DataPager.SortDescending));
    }
}
