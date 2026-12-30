// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks <see cref="YAxisLabels"/> over generated input.</summary>
public sealed class YAxisLabelsPropertyTests
{
    /// <summary>The most entries in a list.</summary>
    private const int LongestList = 4;

    /// <summary>Gets a generator of lists of text, sometimes empty and sometimes missing.</summary>
    private static Gen<IList<string>?> Lists =>
        Gen.Int[-1, LongestList].Select(static count => count < 0 ? null : (IList<string>?)new string[count]);

    /// <summary>Checks labels are complete exactly when both lists have an entry, and keep the lists given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsComplete_NeedsAnEntryInBothLists()
    {
        static void Check() => Gen.Select(Lists, Lists, static (names, colors) => new YAxisLabels(names!, colors!)).Sample(
            static labels => labels.IsComplete == (labels.YNames?.Count > 0 && labels.HexColors?.Count > 0));

        await Assert.That(Check).ThrowsNothing();
    }
}
