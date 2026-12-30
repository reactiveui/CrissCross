// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Reactive.Tests;

/// <summary>Tests <see cref="DataFilterPanelState"/>.</summary>
public sealed class DataFilterPanelStateTests
{
    /// <summary>Provides the expected count for a pair of values.</summary>
    private const int PairCount = 2;

    /// <summary>Provides the lower filter bound used by state projection coverage.</summary>
    private const int MinimumPriority = 1;

    /// <summary>Provides the upper filter bound used by state projection coverage.</summary>
    private const int MaximumPriority = 9;

    /// <summary>Provides the stable priority filter field key.</summary>
    private const string PriorityField = "priority";

    /// <summary>Verifies state projections cover their delegated overloads and multi-item display branches.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StateProjections_CoverDelegatedOverloadsAndMultipleValues()
    {
        var descriptor = new FilterDescriptor(PriorityField, "Priority", FilterEditorKind.Number);
        var expressions = new[]
        {
            new FilterExpression(PriorityField, FilterOperator.GreaterThan, MinimumPriority),
            new FilterExpression(PriorityField, FilterOperator.LessThan, MaximumPriority),
        };
        var emptyPanel = new DataFilterPanelState();
        var descriptorPanel = new DataFilterPanelState([descriptor]);
        var expressionPanel = new DataFilterPanelState([descriptor], expressions);
        var dirtyPanel = new DataFilterPanelState([descriptor], expressions, true);
        var systemTheme = new ThemePreferenceState(ThemeChoice.System);
        var darkTheme = new ThemePreferenceState(ThemeChoice.Dark, ThemeChoice.Light);
        var idle = CommandButtonStatus.Idle(true);
        var succeeded = CommandButtonStatus.Succeeded(true);
        var cancelled = CommandButtonStatus.Cancelled(false);

        await Assert.That(emptyPanel.DescriptorCount).IsEqualTo(0);
        await Assert.That(descriptorPanel.DescriptorCount).IsEqualTo(1);
        await Assert.That(expressionPanel.SummaryText).IsEqualTo("2 active filters");
        await Assert.That(dirtyPanel.ToSearchQueryState().ActiveFilterCount).IsEqualTo(PairCount);
        await Assert.That(dirtyPanel.ToSearchQueryState(" value ").NormalizedText).IsEqualTo("value");
        await Assert.That(systemTheme.SystemChoice).IsEqualTo(ThemeChoice.Light);
        await Assert.That(darkTheme.EffectiveChoice).IsEqualTo(ThemeChoice.Dark);
        await Assert.That(idle.State).IsEqualTo(CommandButtonState.Idle);
        await Assert.That(succeeded.State).IsEqualTo(CommandButtonState.Succeeded);
        await Assert.That(cancelled.IsInteractive).IsFalse();
    }
}
