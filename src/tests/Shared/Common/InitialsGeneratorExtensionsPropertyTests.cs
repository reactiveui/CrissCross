// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_AVALONIA && REACTIVE_SHIM
using CrissCross.Reactive.Avalonia.UI.Controls;

namespace CrissCross.Reactive.Avalonia.UI.Tests;
#elif CRISSCROSS_AVALONIA
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI.Tests;
#elif CRISSCROSS_MAUI && REACTIVE_SHIM
using CrissCross.Reactive.Maui.UI.Controls;

namespace CrissCross.Reactive.Maui.UI.Tests;
#elif CRISSCROSS_MAUI
using CrissCross.Maui.UI.Controls;

namespace CrissCross.Maui.UI.Tests;
#elif CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the initials shown for a display name.</summary>
public sealed partial class InitialsGeneratorExtensionsPropertyTests
{
    /// <summary>The longest generated word.</summary>
    private const int LongestWord = 6;

    /// <summary>The most generated words, more than the old split limit.</summary>
    private const int MostWords = 40;

    /// <summary>The most generated spaces in a row.</summary>
    private const int MostSpaces = 3;

    /// <summary>Generates a word of Latin letters.</summary>
    private static readonly Gen<string> Word = Gen.String[Gen.Char['a', 'z'], 1, LongestWord];

    /// <summary>Generates a run of spaces.</summary>
    private static readonly Gen<string> Spaces = Gen.Int[1, MostSpaces].Select(static count => new string(' ', count));

    /// <summary>Verifies the initials are the first letters of the first and last words, however the name is spaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task InitialsFromDisplayName_UsesTheFirstAndLastWords()
    {
        Gen.Select(Word.Array[1, MostWords], Spaces, Gen.Bool, Gen.Bool, Drawn.Of).Sample(static (words, gap, padded, qualified) =>
        {
            var name = string.Join(gap, words);
            name = qualified ? $"{name}{gap}(qualifier)" : name;
            name = padded ? $"{gap}{name}{gap}" : name;
            var expected = words.Length == 1 ? $"{words[0][0]}" : $"{words[0][0]}{words[^1][0]}";
            return string.Equals(name.InitialsFromDisplayName(), expected.ToUpper(), StringComparison.Ordinal);
        });

        await Task.CompletedTask;
    }

    /// <summary>Verifies any name gives initials without failing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task InitialsFromDisplayName_AcceptsAnyText()
    {
        Gen.OneOf(Gen.String, Gen.String[Gen.Char[char.MinValue, char.MaxValue], 0, LongestWord]).Sample(static name =>
            name.InitialsFromDisplayName() is not null);

        await Task.CompletedTask;
    }
}
