// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.ShapeCatalogueCases;
using Known = System.Drawing.Color;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares <see cref="Colors"/> with sources outside this library. The two brand colors have none and are pinned.</summary>
public sealed partial class ColorsPropertyTests
{
    /// <summary>The colors of the tab10 palette, in order, as published by matplotlib and D3.</summary>
    private static readonly string[] _tab10 =
    [
        "1f77b4", "ff7f0e", "2ca02c", "d62728", "9467bd", "8c564b", "e377c2", "7f7f7f", "bcbd22", "17becf",
    ];

    /// <summary>
    /// Checks web colors and transparency against .NET, C0 to C9 against tab10, and the two brand colors against
    /// their pinned values.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Colors_MatchTheirSources()
    {
        var expected = new Dictionary<string, string>(StringComparer.Ordinal) { ["ScottPlotPurple"] = $"67217a{NamedColorCheck.Solid}", ["ScottPlotPink"] = $"9a4993{NamedColorCheck.Solid}" };
        for (var index = 0; index < _tab10.Length; index++)
        {
            expected[$"C{index}"] = _tab10[index] + NamedColorCheck.Solid;
        }

        foreach (var name in NamedColorCheck.Read(WebColorsPropertyTests.Members()).Keys)
        {
            expected[name] = NamedColorCheck.FromDotNet(name);
        }

        // Only the alpha has an outside source. This transparent is a clear black rather than .NET's clear white, and
        // is one step off black because SVG export draws a clear black as solid.
        expected[nameof(Colors.Transparent)] = $"010101{Known.Transparent.A:x2}";
        await NamedColorCheck.Matches("Colors", Members(), expected);
    }

    /// <summary>Checks each color is listed by name, and only the transparent one is not solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNamedColors_ListsEveryMember()
    {
        var members = Members();
        var listed = Colors.GetNamedColors();
        var checks = PropertyCheck.Holds(Gen.Int[0, members.Length - 1], index =>
        {
            var (name, color) = members[index];
            return listed.Exists(named => named.Name == $"Colors.{name}" && named.Value == color)
                && color.Alpha == byte.MaxValue == (name != nameof(Colors.Transparent));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks random and rainbow colors come in the number asked for, with rainbow hues evenly spread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorLists_HaveTheAskedLength()
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, ShapeCatalogueCases.Positions], static count =>
        {
            var rainbow = new List<Color>(Colors.Rainbow(count));
            return Colors.RandomHue(count).Length == count
                && rainbow.Count == count
                && IsRainbow(rainbow);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
