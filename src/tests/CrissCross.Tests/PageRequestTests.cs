// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>PageRequest</c>.</summary>
public sealed partial class PageRequestTests
{
    /// <summary>Provides a non-default page index.</summary>
    private const int RequestedPageIndex = 2;

    /// <summary>Provides a non-default page size.</summary>
    private const int RequestedPageSize = 25;

    /// <summary>Provides a reusable first-item key for ordered-state scenarios.</summary>
    private const string FirstKey = "first";

    /// <summary>Exercises all page-request overloads, clamping and empty-query projections.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PageRequest_OverloadsAndClamping_ProjectStableDefaults()
    {
        var basic = new PageRequest(RequestedPageIndex, RequestedPageSize);
        var sorted = new PageRequest(RequestedPageIndex, RequestedPageSize, "name");
        var descending = new PageRequest(RequestedPageIndex, RequestedPageSize, "name", true);
        var clamped = new PageRequest(-1, 0, " ", false, null);

        await Assert.That(basic.Offset).IsEqualTo(RequestedPageIndex * RequestedPageSize);
        await Assert.That(basic.HasSort).IsFalse();
        await Assert.That(basic.HasQuery).IsFalse();
        await Assert.That(basic.DisplayText).IsEqualTo("Page 3, 25 per page");
        await Assert.That(sorted.HasSort).IsTrue();
        await Assert.That(descending.SortDescending).IsTrue();
        await Assert.That(clamped.PageIndex).IsEqualTo(0);
        await Assert.That(clamped.PageSize).IsEqualTo(1);
        await Assert.That(clamped.FilterSnapshotKey).IsEmpty();
    }

    /// <summary>Checks a request without filters has an empty snapshot key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoSearch_GivesAnEmptySnapshotKey()
    {
        var request = new PageRequest(0, 1, null, false);
        await Assert.That(request.FilterSnapshotKey).IsEmpty();
    }

    /// <summary>Checks filter keys are separated in the snapshot key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SnapshotKey_SeparatesFilters()
    {
        var firstToken = new FilterDescriptor(FirstKey, "First", FilterEditorKind.Text).CreateToken("one");
        var secondToken = new FilterDescriptor("second", "Second", FilterEditorKind.Text).CreateToken("two");
        var request = new PageRequest(0, 1, null, false, new SearchQueryState(filters: [firstToken, secondToken]));
        await Assert.That(request.FilterSnapshotKey).Contains("|");
    }
}
