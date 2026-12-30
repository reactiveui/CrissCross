// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.Plot;
#else
using CrissCross.WPF.Plot;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Properties of a named value.</summary>
public sealed class PlotNamedValuePropertyTests
{
    /// <summary>Equality depends on both the name and the value, and the hash code agrees with it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_NameAndValue_BothCount() => await Assert.That(static () =>
        Gen.Select(Gen.String, Gen.Double, static (name, value) => new PlotNamedValue(name, value))
            .Equality(static f => f
                .Compared(static (item, name) => item with { Name = name }, Gen.String)
                .Compared(static (item, value) => item with { Value = value }, Gen.Double))).ThrowsNothing();
}
