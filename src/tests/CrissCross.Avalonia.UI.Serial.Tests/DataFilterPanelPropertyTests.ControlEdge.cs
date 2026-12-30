// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Avalonia;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Extensions;
using NavigationControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif
using static CrissCross.Avalonia.UI.Tests.ControlEdgePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Checks each control action runs its command exactly when the command allows, and copes with none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Actions_RunACommandOnlyWhenItAllows()
    {
        Action<ICommand?>[] actions =
        [
            static command => new DataFilterPanel { ApplyFiltersCommand = command }.ApplyFilters(),
            static command => new DataFilterPanel { ClearFiltersCommand = command }.ClearFilters(),
            static command => new PropertyGridLite { CommitChangesCommand = command }.CommitChanges(),
            static command => new PropertyGridLite { ResetChangesCommand = command }.ResetChanges(),
            static command => new ThemeSwitcher { ThemeChangedCommand = command }.ApplyChoice("Light"),
            static command => new BBCodeBlock { Command = command }.Navigate(new("cmd:go", UriKind.Absolute)),
        ];

        Gen.Select(Gen.Int[0, actions.Length - 1], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            (index, present, allowed) =>
            {
                var command = new Counting(allowed);
                actions[index](present ? command : null);
                return command.Runs == (present && allowed ? 1 : 0);
            },
            iter: ControlEdgePropertyFixtures.Samples,
            threads: 1);

        // A sample can miss a pairing, so every action also runs once with no command and once with one that allows.
        var runs = 0;
        foreach (var action in actions)
        {
            var command = new Counting(true);
            action(null);
            action(command);
            runs += command.Runs;
        }

        await Assert.That(runs).IsEqualTo(actions.Length);
        await Assert.That(new DataFilterPanel().ApplyFiltersCommand).IsNull();
    }
}
