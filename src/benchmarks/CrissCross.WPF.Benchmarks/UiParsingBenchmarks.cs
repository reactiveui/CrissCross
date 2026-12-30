// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Text;
using BenchmarkDotNet.Attributes;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls.BBCode;

namespace CrissCross.WPF.Benchmarks;

/// <summary>Measures reading BBCode and changing a color, neither of which needs a window.</summary>
[System.Diagnostics.DebuggerDisplay("UiParsingBenchmarks: {_markup.Length} characters")]
[MemoryDiagnoser]
public class UiParsingBenchmarks
{
    /// <summary>The number of repeated paragraphs of the markup.</summary>
    private const int Paragraphs = 50;

    /// <summary>The number of color changes of an operation.</summary>
    private const int Changes = 100;

    /// <summary>The markup.</summary>
    private string _markup = string.Empty;

    /// <summary>Builds the markup.</summary>
    [GlobalSetup]
    public void Setup()
    {
        var builder = new StringBuilder();
        for (var i = 0; i < Paragraphs; i++)
        {
            _ = builder.Append("[b]Bold [i]and italic[/i][/b] text [url=https://example.test/]a link[/url]\n")
                .Append("[list][*]one[*]two[/list] [color=#ff0000]red[/color] [size=14]large[/size]\n");
        }

        _markup = builder.ToString();
    }

    /// <summary>Reads the markup into its tree.</summary>
    /// <returns>The number of top level nodes.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    [Benchmark]
    public int ParseBbCode() => new BbCodeParser(_markup).Parse().Children.Count;

    /// <summary>Changes the channels of one color, which recalculates its other forms.</summary>
    /// <returns>The hue at the end.</returns>
    [Benchmark]
    public double ChangeColor()
    {
        var color = default(ColorState);
        for (var i = 0; i < Changes; i++)
        {
            var share = (double)i / Changes;
            color.RGB_R = share;
            color.HSV_S = share;
            color.HSL_L = share;
        }

        return color.HSV_H;
    }
}
