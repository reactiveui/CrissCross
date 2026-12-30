// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SymbolExtensions</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class SymbolExtensionsPropertyTests
#else
public sealed partial class SymbolExtensionsPropertyTests
#endif
{
    /// <summary>Verifies each symbol's text is its code point and filled symbols swap by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolExtensions_FollowTheGlyph()
    {
        Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(static (regular, filled) =>
            filled.Swap().ToString() == filled.ToString()
                && (!Enum.IsDefined(typeof(SymbolFilled), regular.ToString()) || regular.Swap().ToString() == regular.ToString()));

        // Every icon, because only a few lie above U+FFFF.
        foreach (var regular in Enum.GetValues<SymbolRegular>())
        {
            await Assert.That(Reads(regular.GetString(), (int)regular)).IsTrue();
        }

        foreach (var filled in Enum.GetValues<SymbolFilled>())
        {
            await Assert.That(Reads(filled.GetString(), (int)filled)).IsTrue();
        }
    }

    /// <summary>Checks a glyph is the one character of a code point.</summary>
    /// <param name="glyph">The text.</param>
    /// <param name="codePoint">The code point, or zero for no icon.</param>
    /// <returns>True when the text holds that character alone, or nothing for zero.</returns>
    internal static bool Reads(string glyph, int codePoint) =>
        codePoint == 0
            ? glyph.Length == 0
            : glyph.Length == (codePoint > char.MaxValue ? 1 + 1 : 1) && char.ConvertToUtf32(glyph, 0) == codePoint;
}
