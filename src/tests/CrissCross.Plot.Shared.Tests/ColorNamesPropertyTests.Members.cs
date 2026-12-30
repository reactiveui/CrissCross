// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Plot.Shared.Tests;

/// <summary>Checks that every place that reads color text accepts names and hex, and shows gray for other text.</summary>
public sealed partial class ColorNamesPropertyTests
{
    /// <summary>The color shown for text that is not a color.</summary>
    private const string Fallback = "#808080";

    /// <summary>Color text with the color it must give.</summary>
    private static readonly TextAndExpected[] Examples =
    [
        new TextAndExpected("Red", "#FF0000"),
        new TextAndExpected("steelblue", "#4682B4"),
        new TextAndExpected("#377eb8", "#377EB8"),
        new TextAndExpected("#4DAF4A", "#4DAF4A"),
        new TextAndExpected("#37", Fallback),
        new TextAndExpected("#GG0000", Fallback),
        new TextAndExpected("nonsense", Fallback),
        new TextAndExpected(string.Empty, Fallback),
    ];

    /// <summary>Gets one of the examples.</summary>
    private static Gen<TextAndExpected> Example => Gen.Int[0, Examples.Length - 1].Select(static index => Examples[index]);
}
