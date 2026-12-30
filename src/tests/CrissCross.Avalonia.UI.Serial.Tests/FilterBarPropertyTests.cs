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

/// <summary>Properties of <see cref="FilterBar"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class FilterBarPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>RemoveFilterCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoveFilterCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FilterBar()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.RemoveFilterCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.RemoveFilterCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FilterBar.RemoveFilterCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FilterBar.RemoveFilterCommandProperty.Name).IsEqualTo(nameof(FilterBar.RemoveFilterCommand));
    }

    /// <summary>Checks <c>ClearAllCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearAllCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new FilterBar()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ClearAllCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.ClearAllCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(FilterBar.ClearAllCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(FilterBar.ClearAllCommandProperty.Name).IsEqualTo(nameof(FilterBar.ClearAllCommand));
    }
}
