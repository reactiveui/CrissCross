// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>DataFilterPanel</c>.</summary>
[TUnit.Core.Executors.TestExecutor<WpfUiTestExecutor>]
public sealed class DataFilterPanelTests
{
    /// <summary>Checks the filter panel and property grid commands report a new state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FilterPanelAndPropertyGrid_FollowTheState()
    {
        List<string> seen = [];
        var panel = new DataFilterPanel { SearchText = "pump" };
        Record(seen, "apply", panel.ApplyCommand);
        Record(seen, "clear", panel.ClearCommand);
        panel.FilterState = new(null, null, isDirty: true);
        panel.ApplyCommand.Execute(null);
        seen.Add(panel.SubmittedQueryState?.Text ?? "none");

        var grid = new PropertyGridLite();
        Record(seen, "commit", grid.CommitCommand);
        Record(seen, "reset", grid.ResetCommand);
        grid.InspectorState = new([new("speed", "Speed", new() { Value = 1, OriginalValue = 0 })]);

        var steps = string.Join(", ", seen);

        await Assert.That(steps).IsEqualTo("apply True, clear False, pump, commit True, reset False");
    }

    /// <summary>Notes whether a command can run each time it reports a change.</summary>
    /// <param name="seen">The notes.</param>
    /// <param name="name">The name to note.</param>
    /// <param name="command">The command.</param>
    private static void Record(List<string> seen, string name, ICommand command) =>
        command.CanExecuteChanged += (_, _) => seen.Add($"{name} {command.CanExecute(null)}");
}
