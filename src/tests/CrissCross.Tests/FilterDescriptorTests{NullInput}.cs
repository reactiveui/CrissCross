// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="FilterDescriptor"/>.</summary>
public sealed partial class FilterDescriptorTests
{
    /// <summary>Checks a value without text shows as empty text instead of failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueWithoutText_ShowsAsEmpty()
    {
        var value = new Described(null);
        var filter = new FilterDescriptor("key", "Name", FilterEditorKind.Custom, null, []);
        var property = new PropertyDescriptorModel("key", "Name", new() { Value = value });

        await Assert.That(filter.CreateDisplayText(FilterOperator.Equals, value)).IsEqualTo("Name equals ");
        await Assert.That(filter.HasChoices).IsFalse();
        await Assert.That(property.ValueDisplayText).IsEmpty();
        await Assert.That(property.HasValue).IsTrue();
        await Assert.That(property.WithValue(" ").HasValue).IsFalse();
        await Assert.That(property.WithValue("text").HasValue).IsTrue();
        await Assert.That(property.WithValue(null).HasValue).IsFalse();
        await Assert.That(new FilterDescriptor("key", "Name", FilterEditorKind.Custom).HasChoices).IsFalse();
        await Assert.That(new FilterDescriptor("key", "Name", FilterEditorKind.Custom, null, [value]).HasChoices).IsTrue();
    }

    /// <summary>An object that shows as the given text.</summary>
    /// <param name="text">The text, which may be missing.</param>
    private sealed class Described(string? text)
    {
        /// <inheritdoc/>
        public override string? ToString() => text;
    }
}
