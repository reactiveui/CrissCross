// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using static CrissCross.Maui.UI.Tests.CommandSubscriptionLifetimePropertyFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Verifies the filter panel listens to its current command only, and only while loaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DataFilterPanel_ListensOnlyWhileLoaded()
    {
        Gen.Int[Load, CommandSubscriptionLifetimePropertyFixtures.Commands - 1].Array[0, MostSteps].Sample(static steps =>
        {
            var panel = new DataFilterPanel();
            var apply = ListensOnlyWhileLoaded(panel, command => panel.ApplyFiltersCommand = command, steps);
            var other = new DataFilterPanel();
            return apply && ListensOnlyWhileLoaded(other, command => other.ClearFiltersCommand = command, steps);
        });

        await Task.CompletedTask;
    }
}
