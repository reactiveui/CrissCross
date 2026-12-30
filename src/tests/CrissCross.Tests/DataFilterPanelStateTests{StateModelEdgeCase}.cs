// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="DataFilterPanelState"/>.</summary>
public sealed partial class DataFilterPanelStateTests
{
    /// <summary>Provides the expected active filter threshold.</summary>
    private const int PriorityThreshold = 2;

    /// <summary>Provides the expected query result count.</summary>
    private const int ResultCount = 4;

    /// <summary>Provides the canonical missing lookup key.</summary>
    private const string MissingKey = "missing";

    /// <summary>Verifies expression activity and panel summary branches are projected from real filters.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterPanel_ProjectsActiveExpressionsAndQueryState()
    {
        var descriptor = new FilterDescriptor("priority", "Priority", FilterEditorKind.Number);
        var disabled = new FilterExpression("ignored", FilterOperator.Equals, "value", isEnabled: false);
        var blank = new FilterExpression("empty", FilterOperator.Contains, "  ");
        var active = new FilterExpression("priority", FilterOperator.GreaterThan, PriorityThreshold);
        var panel = new DataFilterPanelState([descriptor], [disabled, blank, active], isDirty: true, isApplying: false);
        var applying = new DataFilterPanelState([descriptor], [active], isDirty: true, isApplying: true);
        var empty = new DataFilterPanelState();

        await Assert.That(disabled.IsActive).IsFalse();
        await Assert.That(blank.IsActive).IsFalse();
        await Assert.That(active.IsActive).IsTrue();
        await Assert.That(panel.ActiveFilterCount).IsEqualTo(1);
        await Assert.That(panel.ActiveTokens[0].DisplayText).IsEqualTo("Priority is greater than 2");
        await Assert.That(panel.CanApply).IsTrue();
        await Assert.That(panel.CanClear).IsTrue();
        await Assert.That(panel.SummaryText).IsEqualTo("1 active filter");
        await Assert.That(panel.ToSearchQueryState(" alarm ", ResultCount).NormalizedText).IsEqualTo("alarm");
        await Assert.That(applying.CanApply).IsFalse();
        await Assert.That(applying.CanClear).IsFalse();
        await Assert.That(empty.SummaryText).IsEqualTo("No filters");
        await Assert.That(empty.GetDescriptor(MissingKey)).IsNull();
        await Assert.That(blank.ToToken().DisplayText).IsEqualTo("empty Contains   ");
    }
}
