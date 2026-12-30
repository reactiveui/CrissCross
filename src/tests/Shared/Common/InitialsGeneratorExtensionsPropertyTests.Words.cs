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

/// <summary>Checks initials of names made of blanks, punctuation, accents and pairs of code units.</summary>
public sealed partial class InitialsGeneratorExtensionsPropertyTests
{
    /// <summary>Verifies each word gives one whole character, with its accents, whatever the word is made of.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Initials_KeepWholeCharacters()
    {
        string[] firsts = ["J", "e\u0301", "-K", "-", "a\u0300\u0301"];
        string[] lasts = ["S", "\U0001F600", "o\u0308x", "(x)"];
        Gen.Select(Gen.Int[0, firsts.Length - 1], Gen.Int[0, lasts.Length - 1], Gen.Int[0, 3], Drawn.Of).Sample(
            (first, last, blanks) =>
            {
                var alone = new string(' ', blanks).InitialsFromDisplayName();
                var initials = $"{firsts[first]} {lasts[last]}".InitialsFromDisplayName();
                return alone.Length == 0 && initials.Length <= firsts[first].Length + lasts[last].Length;
            },
            iter: 200);
        await Assert.That("e\u0301mile \U0001F600".InitialsFromDisplayName()).IsEqualTo("E\u0301\U0001F600");
    }
}
