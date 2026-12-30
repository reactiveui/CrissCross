// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Avalonia.UI.Tests.StateButtonFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>PropertyGridLite</c>.</summary>
public sealed class PropertyGridLiteTests
{
    /// <summary>Checks the property grid's buttons follow a state that is set later.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PropertyGrid_FollowsTheState()
    {
        var commit = new RecordingCommand();
        var reset = new RecordingCommand();
        var grid = new Controls.PropertyGridLite { CommitChangesCommand = commit, ResetChangesCommand = reset };
        using var host = new ControlHost(grid);
        await Assert.That(FindButton(grid, CommitCaption).IsEffectivelyEnabled).IsFalse();
        await Assert.That(grid.CreateVisibleState().Descriptors).IsEmpty();

        var changed = new PropertyDescriptorModel("speed", "Speed", new() { Value = 1, OriginalValue = 0, ResetCommand = new RecordingCommand() });
        grid.InspectorState = new([changed]);
        host.Click(FindButton(grid, CommitCaption));
        await Assert.That(((PropertyGridState)commit.Parameters[0]!).Descriptors[0]).IsSameReferenceAs(changed);
        grid.ResetCommand.Execute(null);
        await Assert.That(reset.Parameters[0]).IsSameReferenceAs(grid.InspectorState);

        grid.InspectorState = new([changed], null, isCommitting: true);
        await Assert.That(FindButton(grid, CommitCaption).IsEffectivelyEnabled).IsFalse();
        grid.CommitCommand.Execute(null);
        await Assert.That(commit.Parameters.Count).IsEqualTo(1);
    }
}
