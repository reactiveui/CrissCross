// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the accessor of a saved property.</summary>
public sealed class TrackedPropertyAccessorPropertyTests
{
    /// <summary>Checks the record keeps its values and reads back what it writes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Accessor_ReadsWhatItWrites()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.RequiredText, Gen.Bool, Gen.Int, Gen.Int, Drawn.Of), static input =>
        {
            var (name, hasDefault, fallback, written) = input;
            var stored = new object?[1];
            var property = new TrackedPropertyAccessor(name, typeof(int), _ => stored[0], (_, next) => stored[0] = next, hasDefault, fallback);
            property.Setter(stored, written);
            return property.Name == name
                && property.Type == typeof(int)
                && property.HasDefault == hasDefault
                && Equals(property.DefaultValue, fallback)
                && Equals(property.Getter(stored), written);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the record compares, copies, prints and deconstructs by its parts, which may be missing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_BehavesByValue()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.RequiredText, Generators.RequiredText, Gen.Bool, Drawn.Of), static input =>
        {
            var (name, other, hasDefault) = input;
            var first = new TrackedPropertyAccessor(name, typeof(string), static _ => null, static (_, _) => { }, hasDefault, name);
            var same = first with { };
            var renamed = first with { Name = other };
            var (deconstructedName, type, getter, setter, declared, fallback) = first;
            var empty = new TrackedPropertyAccessor(null!, null!, null!, null!, hasDefault, null);
            return first == same
                && first.Equals((object)same)
                && first.Equals(same)
                && (first != renamed) == (name != other)
                && first.GetHashCode() == same.GetHashCode()
                && (first == renamed) == (name == other)
                && first.ToString().StartsWith(nameof(TrackedPropertyAccessor), StringComparison.Ordinal)
                && deconstructedName == name
                && type == typeof(string)
                && getter == first.Getter
                && setter == first.Setter
                && declared == hasDefault
                && Equals(fallback, name)
                && empty is { Name: null, Type: null, Getter: null, Setter: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
