// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Known = System.Drawing.Color;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the colors of a named table with a source outside this library.</summary>
internal static class NamedColorCheck
{
    /// <summary>The alpha of a solid color.</summary>
    internal const string Solid = "ff";

    /// <summary>The column of the classic scheme.</summary>
    internal const int Classic = 1;

    /// <summary>The column of the standard scheme.</summary>
    internal const int Standard = 2;

    /// <summary>The column of the Vista scheme.</summary>
    internal const int Vista = 3;

    /// <summary>
    /// The system colors of the Windows Classic, Windows Standard and Vista Aero schemes, as tabulated at
    /// https://www.brethorsting.com/blog/2007/12/windows-system-colors/.
    /// </summary>
    private static readonly string[] _schemes =
    [
        "ActiveBorder c0c0c0 d4d0c8 b4b4b4",
        "ActiveCaption 000080 0a246a 99b4d1",
        "AppWorkspace 808080 808080 ababab",
        "Background 3a6ea5 3a6ea5 000000",
        "ButtonFace c0c0c0 d4d0c8 f0f0f0",
        "ButtonHighlight ffffff ffffff ffffff",
        "ButtonShadow 808080 808080 a0a0a0",
        "ButtonText 000000 000000 000000",
        "CaptionText ffffff ffffff 000000",
        "GrayText 808080 808080 808080",
        "Highlight 000080 0a246a 3399ff",
        "HighlightText ffffff ffffff ffffff",
        "InactiveBorder c0c0c0 d4d0c8 f4f7fc",
        "InactiveCaption 808080 808080 bfcddb",
        "InactiveCaptionText c0c0c0 d4d0c8 434e54",
        "InfoBackground ffffe1 ffffe1 ffffe1",
        "InfoText 000000 000000 000000",
        "Menu c0c0c0 d4d0c8 f0f0f0",
        "MenuText 000000 000000 000000",
        "Scrollbar c0c0c0 d4d0c8 c8c8c8",
        "ThreeDDarkShadow 000000 404040 696969",
        "ThreeDFace c0c0c0 d4d0c8 f0f0f0",
        "ThreeDHighlight ffffff ffffff ffffff",
        "ThreeDLightShadow c0c0c0 d4d0c8 e3e3e3",
        "ThreeDShadow 808080 808080 a0a0a0",
        "Window ffffff ffffff ffffff",
        "WindowFrame 000000 000000 646464",
        "WindowText 000000 000000 000000",
    ];

    /// <summary>Checks a table has exactly the expected names, each with the expected value.</summary>
    /// <param name="table">The name of the table.</param>
    /// <param name="members">The colors of the table with their names.</param>
    /// <param name="expected">The red, green, blue and alpha of each name, in hexadecimal.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    internal static async Task Matches(string table, NamedColor[] members, Dictionary<string, string> expected)
    {
        var actual = Read(members);
        string[] names = [.. expected.Keys];

        await Assert.That(actual.Count).IsEqualTo(names.Length);
        var checks = PropertyCheck.Holds(Gen.Int[0, names.Length - 1], start =>
        {
            for (var offset = 0; offset < names.Length; offset++)
            {
                var name = names[(start + offset) % names.Length];
                var found = actual.GetValueOrDefault(name);
                if (found != expected[name])
                {
                    throw new InvalidOperationException($"{table}.{name} is {found}, not {expected[name]}");
                }
            }

            return true;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a table lists each of its members, and only the transparent one is not solid.</summary>
    /// <param name="members">The colors of the table with their names.</param>
    /// <param name="listed">The list the table gives of itself.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    internal static async Task Lists(NamedColor[] members, Color[] listed)
    {
        var checks = PropertyCheck.Holds(Gen.Int[0, members.Length - 1], index =>
        {
            var (name, color) = members[index];
            return Array.IndexOf(listed, color) >= 0 && color.Alpha == byte.MaxValue == (name != nameof(Colors.Transparent));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Reads the colors of a table.</summary>
    /// <param name="members">The colors with their names.</param>
    /// <returns>The value of each color by its name.</returns>
    internal static Dictionary<string, string> Read(NamedColor[] members)
    {
        var colors = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (name, color) in members)
        {
            colors[name] = $"{color.Red:x2}{color.Green:x2}{color.Blue:x2}{color.Alpha:x2}";
        }

        return colors;
    }

    /// <summary>Gets a named color of .NET, which spells gray only one way.</summary>
    /// <param name="name">The name.</param>
    /// <returns>Its red, green, blue and alpha in hexadecimal.</returns>
    internal static string FromDotNet(string name)
    {
        var color = Known.FromName(name.Replace("Grey", "Gray", StringComparison.Ordinal));
        return color.IsKnownColor ? $"{color.R:x2}{color.G:x2}{color.B:x2}{color.A:x2}" : "unknown to .NET";
    }

    /// <summary>Reads one scheme.</summary>
    /// <param name="column">The column of the scheme.</param>
    /// <returns>The value of each system color by its name.</returns>
    internal static Dictionary<string, string> ReadScheme(int column)
    {
        var colors = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var row in _schemes)
        {
            var cells = row.Split(' ');
            colors[cells[0]] = cells[column] + Solid;
        }

        return colors;
    }
}
