// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiNativeControlCompositionFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>DataPager</c>.</summary>
public sealed partial class DataPagerTests
{
    /// <summary>Verifies DataPager renders native labels/buttons and emits page requests from button interaction.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task DataPager_RendersNativeNavigationAndInvokesPageCommand()
    {
        var command = new CaptureCommand();
        var pager = new DataPager { PaginationState = new(MiddlePageIndex, PageSize, TotalItemCount), PageRequestCommand = command, SortKey = "timestamp", SortDescending = true };

        var buttons = FindDescendants<Button>(pager);
        var labels = FindDescendants<Label>(pager);
        FindButton(buttons, "Next").Command?.Execute(null);

        await Assert.That(GetButtonTexts(buttons)).IsEquivalentTo(["First", "Previous", "Next", "Last"]);
        await Assert.That(GetLabelTexts(labels)).IsEquivalentTo(["11-20 of 25", "Page 2 of 3"]);
        await Assert.That(FindButton(buttons, "First").IsEnabled).IsTrue();
        await Assert.That(FindButton(buttons, "Previous").IsEnabled).IsTrue();
        await Assert.That(buttons.Count).IsEqualTo(PagerButtonCount);
        await Assert.That(pager.CurrentRequest?.PageIndex).IsEqualTo(NextPageIndex);
        await Assert.That(pager.CurrentRequest?.SortKey).IsEqualTo("timestamp");
        await Assert.That(pager.CurrentRequest?.SortDescending).IsTrue();
        await Assert.That(command.LastParameter).IsEqualTo(pager.CurrentRequest);
    }
}
