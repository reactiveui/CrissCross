// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using XkcdColors = CrissCross.Plot.NamedColors.XkcdColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Compares the xkcd colors with the list of the survey.</summary>
public sealed partial class XkcdColorsPropertyTests
{
    /// <summary>Checks every color has the value the survey gives its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task XkcdColors_MatchTheSurveyList() => NamedColorCheck.Matches("XkcdColors", Members(), ReadSurvey());

    /// <summary>Checks the table lists every color, each of them solid.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task GetAllColors_ListsEveryMember() => NamedColorCheck.Lists(Members(), new XkcdColors().GetAllColors());

    /// <summary>Reads the survey list, naming each color as a property is named.</summary>
    /// <returns>The value of each color by its property name.</returns>
    private static Dictionary<string, string> ReadSurvey()
    {
        using var reader = new StreamReader(Path.Combine(AppContext.BaseDirectory, "xkcd-rgb.txt"));
        var colors = new Dictionary<string, string>(StringComparer.Ordinal);
        while (reader.ReadLine() is { } line)
        {
            if (line.StartsWith('#'))
            {
                continue;
            }

            var cells = line.Split('\t');
            colors.Add(ToPropertyName(cells[0]), cells[1][1..] + NamedColorCheck.Solid);
        }

        return colors;
    }

    /// <summary>Turns a survey name into a property name: words are capitalized and a slash is spelled out.</summary>
    /// <param name="name">The survey name.</param>
    /// <returns>The property name.</returns>
    private static string ToPropertyName(string name)
    {
        var result = new StringBuilder(name.Length);
        var startsWord = true;
        foreach (var letter in name.Replace("/", " slash ", StringComparison.Ordinal))
        {
            if (letter == ' ')
            {
                startsWord = true;
            }
            else if (char.IsAsciiLetterOrDigit(letter))
            {
                _ = result.Append(startsWord ? char.ToUpperInvariant(letter) : letter);
                startsWord = false;
            }
        }

        return result.ToString();
    }
}
