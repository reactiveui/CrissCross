// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the declarations read from a style attribute against splitting its text.</summary>
public sealed class CssDeclarationPropertyTests
{
    /// <summary>The number of parts of a declaration that has a colon.</summary>
    private const int NameAndValue = 2;

    /// <summary>The most characters of a style.</summary>
    private const int Longest = 24;

    /// <summary>Checks any text gives the names and values that splitting at semicolons, then at the first colon, gives.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Declarations_MatchSplittingTheText()
    {
        Gen.Char["ab-:; \t\n"].Array[0, Longest]
            .Select(static characters => new string(characters))
            .Sample(static style =>
            {
                var expected = new List<Drawn<string, string>>();
                foreach (var part in style.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    var tokens = part.Split(':', NameAndValue, StringSplitOptions.TrimEntries);
                    if (tokens.Length == NameAndValue)
                    {
                        expected.Add(Drawn.Of(tokens[0], tokens[1]));
                    }
                }

                return Read(style).SequenceEqual(expected);
            });

        await Assert.That(Read(null)).IsEmpty();
    }

    /// <summary>Reads every declaration of a style.</summary>
    /// <param name="style">The style.</param>
    /// <returns>The names and values.</returns>
    private static List<Drawn<string, string>> Read(string? style)
    {
        var read = new List<Drawn<string, string>>();
        var rest = style.AsSpan();
        while (CssDeclaration.TryRead(ref rest, out var name, out var value))
        {
            read.Add(Drawn.Of(name.ToString(), value.ToString()));
        }

        return read;
    }
}
