// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Avalonia.UI.Tests.StateButtonFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed class DataFilterPanelTests
{
    /// <summary>Checks the filter panel's buttons follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FilterPanel_FollowsTheState()
    {
        var apply = new RecordingCommand();
        var clear = new RecordingCommand();
        var panel = new Controls.DataFilterPanel { ApplyFiltersCommand = apply, ClearFiltersCommand = clear, SearchText = "pump" };
        using var host = new ControlHost(panel);
        await Assert.That(FindButton(panel, ApplyCaption).IsEffectivelyEnabled).IsFalse();

        panel.FilterState = new(null, null, isDirty: true);
        host.Click(FindButton(panel, ApplyCaption));
        await Assert.That(panel.SubmittedQueryState!.Text).IsEqualTo("pump");
        await Assert.That(apply.Parameters[0]).IsSameReferenceAs(panel.SubmittedQueryState);
        await Assert.That(FindButton(panel, "Clear").IsEffectivelyEnabled).IsFalse();

        panel.FilterState = new();
        await Assert.That(FindButton(panel, ApplyCaption).IsEffectivelyEnabled).IsFalse();
        panel.ClearCommand.Execute(null);
        await Assert.That(clear.Parameters).IsEmpty();
        panel.ClearFilters();
        await Assert.That(clear.Parameters[0]).IsSameReferenceAs(panel.FilterState);
    }
}
