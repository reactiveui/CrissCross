// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>PropertyGridState</c>.</summary>
public sealed partial class PropertyGridStateTests
{
    /// <summary>Provides a key that should not match lookups.</summary>
    private const string MissingKey = "missing";

    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides the summary field and step key.</summary>
    private const string SummaryKey = "summary";

    /// <summary>Provides the summary display name used by descriptor scenarios.</summary>
    private const string SummaryDisplayName = "Summary";

    /// <summary>Provides the expected count for single-item assertions.</summary>
    private const int ExpectedSingleCount = 1;

    /// <summary>Checks the visible count, summary, commit and reset availability, and a missing key.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchAndCommit_AreProjected()
    {
        var resetCommand = new DelegateCommand();
        var general = new PropertyDescriptorModel(
            " title ",
            " Title ",
            new PropertyDescriptorOptions { Value = string.Empty, OriginalValue = string.Empty, TemplateKey = "   ", Choices = null, ValidationMessages = null });
        var modified = new PropertyDescriptorModel(
            StatusKey,
            "Status",
            new PropertyDescriptorOptions { Category = ReviewKey, Value = true, OriginalValue = false, ResetCommand = resetCommand });
        var invalid = new PropertyDescriptorModel(
            SummaryKey,
            SummaryDisplayName,
            new PropertyDescriptorOptions { Value = new DateTimeOffset(2026, 9, 6, 8, 0, 0, TimeSpan.Zero), ValidationMessages = [new ValidationMessage(SummaryKey, SummaryDisplayName, "Required")] });
        var state = new PropertyGridState([general, modified, invalid], "TRUE", false);
        var committingState = new PropertyGridState([modified], null, true);
        await Assert.That(state.VisibleDescriptorCount).IsEqualTo(ExpectedSingleCount);
        await Assert.That(state.SummaryText).IsEqualTo("3 properties, 1 invalid");
        await Assert.That(state.CanCommit).IsFalse();
        await Assert.That(state.CanReset).IsTrue();
        await Assert.That(committingState.CanReset).IsFalse();
        await Assert.That(state.GetDescriptor(MissingKey)).IsNull();
    }

    /// <summary>Checks a blank search is ignored and nothing can be reset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankSearch_IsNoSearch()
    {
        var descriptor = new PropertyDescriptorModel("key", "Key");
        var grid = new PropertyGridState([descriptor], " ", false);
        await Assert.That(grid.HasSearch).IsFalse();
        await Assert.That(grid.CanReset).IsFalse();
    }

    /// <summary>Checks a changed descriptor can be committed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ChangedDescriptor_CanBeCommitted()
    {
        var command = new DelegateCommand();
        var modified = new PropertyDescriptorModel("modified", "Modified", new PropertyDescriptorOptions { Value = "new", OriginalValue = "old", ResetCommand = command, });
        var grid = new PropertyGridState([modified], "modified", false);
        await Assert.That(grid.CanCommit).IsTrue();
    }
}
