// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using WebColors = CrissCross.Plot.NamedColors.WebColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the web colors with the named colors of .NET.</summary>
public sealed partial class WebColorsPropertyTests
{
    /// <summary>Checks every color has the value .NET gives its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WebColors_MatchTheNamedColorsOfDotNet()
    {
        var expected = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in NamedColorCheck.Read(Members()).Keys)
        {
            expected[name] = NamedColorCheck.FromDotNet(name);
        }

        await NamedColorCheck.Matches("WebColors", Members(), expected);
    }

    /// <summary>Checks the table lists every color, each of them solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetAllColors_ListsEveryMember() => NamedColorCheck.Lists(Members(), new WebColors().GetAllColors());
}
