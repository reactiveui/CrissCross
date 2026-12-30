// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Generates the batches sent to series controls, usable and unusable ones.</summary>
internal static class ControlSamples
{
    /// <summary>The largest number of values in a batch.</summary>
    internal const int LongestBatch = 5;

    /// <summary>The largest X value, small so that repeated and late ones are common.</summary>
    internal const int LargestPosition = 30;

    /// <summary>The largest number of batches.</summary>
    internal const int MostBatches = 6;

    /// <summary>A series name, sometimes missing.</summary>
    internal static readonly Gen<string?> Name = Weighted.Choose(
        Weighted.Of(1, Gen.Const((string?)null)),
        Weighted.Of(1, Gen.Const((string?)string.Empty)),
        Weighted.Of(6, Gen.Const((string?)"Series")));

    /// <summary>A list of values, sometimes missing or empty.</summary>
    internal static readonly Gen<double[]?> Values =
        Weighted.Choose(
            Weighted.Of(1, Gen.Const((double[]?)null)),
            Weighted.Of(8, Gen.Int[0, LargestPosition].Select(static i => (double)i).Array[0, LongestBatch].Select(static a => (double[]?)a)));

    /// <summary>Batches of a name with X and Y values that do not always match.</summary>
    internal static readonly Gen<NameXAndY[]> Batches =
        Gen.Select(Name, Values, Values, Gen.Bool, static (name, x, y, matched) => new NameXAndY(name, x, matched ? x : y)).Array[1, MostBatches];

    /// <summary>Decides whether a control takes a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <returns>Whether it has a name and two non-empty lists of one length.</returns>
    internal static bool IsUsable(NameXAndY batch) =>
        !string.IsNullOrEmpty(batch.Name) && batch.X is { Length: > 0 } && batch.Y is not null && batch.Y.Length == batch.X.Length;
}
