// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks a segment keeps its values.</summary>
public sealed class SegmentItemPropertyTests
{
    /// <summary>Checks a segment keeps its values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Segment_KeepsItsValues()
    {
        var inputs = Gen.Select(Generators.RequiredText, Generators.RequiredText, Gen.Bool, Gen.OneOf<object?>(null, "icon"), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (key, text, enabled, icon) = input;
            var item = new SegmentItem(key, text, enabled, icon);
            return item.Key == key
                && item.Text == text
                && item.IsEnabled == enabled
                && ReferenceEquals(item.Icon, icon)
                && item.HasIcon == icon is not null
                && new SegmentItem(key, text) is { IsEnabled: true, HasIcon: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing key or text is kept as given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullKeyAndText_AreKept()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static enabled => new SegmentItem(null!, null!, enabled) is { Key: null, Text: null });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
