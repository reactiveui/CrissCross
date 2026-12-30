// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="FilterDescriptor"/>.</summary>
public partial class FilterDescriptorTests
{
    /// <summary>Provides the shared status field key.</summary>
    private const string StatusFieldKey = "status";

    /// <summary>Provides the closed display label.</summary>
    private const string ClosedLabel = "Closed";

    /// <summary>Verifies that an enum filter uses the choice label for display and the stored value for its key.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task FilterDescriptor_EnumDescriptor_CreatesStableDisplayToken()
    {
        var descriptor = new FilterDescriptor(
            StatusFieldKey,
            "Status",
            FilterEditorKind.Enum,
            [FilterOperator.Equals, FilterOperator.NotEquals],
            ["Open", ClosedLabel]);

        var token = descriptor.CreateToken("Open");

        await Assert.That(descriptor.DefaultOperator).IsEqualTo(FilterOperator.Equals);
        await Assert.That(descriptor.HasChoices).IsTrue();
        await Assert.That(descriptor.SupportsOperator(FilterOperator.Contains)).IsFalse();
        await Assert.That(token.Key).IsEqualTo("status:Equals:Open");
        await Assert.That(token.DisplayText).IsEqualTo("Status equals Open");
    }
}
