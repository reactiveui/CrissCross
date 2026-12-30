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

/// <summary>Properties of <see cref="SegmentedControl"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class SegmentedControlPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>SelectedKey</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectedKey_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SegmentedControl()),
            Gen.String.Null(),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectedKey = value;
                return EqualityComparer<string?>.Default.Equals(
                    target.SelectedKey,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SegmentedControl.SelectedKeyProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SegmentedControl.SelectedKeyProperty.Name).IsEqualTo(nameof(SegmentedControl.SelectedKey));
    }

    /// <summary>Checks <c>SelectionChangedCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SelectionChangedCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new SegmentedControl()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SelectionChangedCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.SelectionChangedCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(SegmentedControl.SelectionChangedCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(SegmentedControl.SelectionChangedCommandProperty.Name).IsEqualTo(nameof(SegmentedControl.SelectionChangedCommand));
    }
}
