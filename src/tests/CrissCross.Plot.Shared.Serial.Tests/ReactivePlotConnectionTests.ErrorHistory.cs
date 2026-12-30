// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks how many binding errors are kept, and that the limit can be set.</summary>
public sealed partial class ReactivePlotConnectionTests
{
    /// <summary>Verifies any chosen limit keeps the newest errors, set for one binding or as the default of every binding.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyLimit_KeepsTheNewestErrors()
    {
        var original = ReactivePlotBindingOptions.Default;
        try
        {
            Gen.Select(Gen.Int[0, MostErrors], Gen.Int[-1, MostErrors], Gen.Bool, Drawn.Of).Sample(
                static (count, limit, asDefault) =>
                {
                    var options = Continuing() with { MaximumRetainedErrors = limit };
                    ReactivePlotBindingOptions.Default = asDefault ? options : new();
                    return KeepsTheNewest(Replayed(asDefault ? null : options, count), count, Math.Max(0, limit));
                },
                threads: 1);
        }
        finally
        {
            ReactivePlotBindingOptions.Default = original;
        }

        await Task.CompletedTask;
    }

    /// <summary>Verifies a binding given no options keeps one hundred errors.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StandardDefault_KeepsOneHundredErrors()
    {
        await Assert.That(ReactivePlotBindingOptions.Default.MaximumRetainedErrors).IsEqualTo(Kept);
        await Assert.That(static () => ReactivePlotBindingOptions.Default = null!).Throws<ArgumentNullException>();
    }
}
