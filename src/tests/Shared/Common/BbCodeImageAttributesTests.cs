// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BbCodeImageAttributes"/>.</summary>
public sealed class BbCodeImageAttributesTests
{
    /// <summary>The name of the attribute read.</summary>
    private const string Width = "width";

    /// <summary>The largest size an image may ask for.</summary>
    private const double Largest = 4096;

    /// <summary>Parts with an equals sign become trimmed attributes, and the tag name may be skipped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_ReadsNameAndValuePairs()
    {
        var attributes = new Dictionary<string, string>(StringComparer.Ordinal);

        BbCodeImageAttributes.Add(attributes, (string[])["img=tag", " width = 4 ", "bare"], true);

        await Assert.That(attributes.Count).IsEqualTo(1);
        await Assert.That(attributes[Width]).IsEqualTo("4");
    }

    /// <summary>A positive number is a size, held to the largest allowed.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The size.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("12.5", 12.5)]
    [Arguments("9000", Largest)]
    public async Task TryGetDimension_ReadsAPositiveNumber(string text, double expected)
    {
        var found = BbCodeImageAttributes.TryGetDimension(new Dictionary<string, string> { [Width] = text }, Width, out var value);

        await Assert.That(found).IsTrue();
        await Assert.That(value).IsEqualTo(expected);
    }

    /// <summary>A missing, unreadable or non-positive value gives no size.</summary>
    /// <param name="name">The name of the attribute held.</param>
    /// <param name="text">The text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("height", "4")]
    [Arguments(Width, "wide")]
    [Arguments(Width, "0")]
    public async Task TryGetDimension_RefusesOtherValues(string name, string text)
    {
        var found = BbCodeImageAttributes.TryGetDimension(new Dictionary<string, string> { [name] = text }, Width, out var value);

        await Assert.That(found).IsFalse();
        await Assert.That(double.IsNaN(value)).IsTrue();
    }
}
