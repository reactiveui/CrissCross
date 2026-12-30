// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box paged editing tests share.</summary>
internal static class RichTextBoxPagedEditingFixtures
{
    /// <summary>The length of the replaced selection.</summary>
    internal const int ReplacedSelectionLength = 5;

    /// <summary>The length of a three-unit supplementary Unicode character.</summary>
    internal const int SupplementaryCharacterLength = 2;

    /// <summary>The expected second-line text length.</summary>
    internal const int SecondLineLength = 6;

    /// <summary>The expected caret offset at the end of the ASCII prefix.</summary>
    internal const int AsciiPrefixLength = 5;

    /// <summary>The expected caret offset after one supplementary character.</summary>
    internal const int PrefixAndSupplementaryCharacterLength = 3;

    /// <summary>The selected range length in the ASCII fixture.</summary>
    internal const int ThreeCharacterSelectionLength = 3;

    /// <summary>The start of a selected character after an ASCII prefix and separator.</summary>
    internal const int FirstCharacterAfterPrefix = 1;

    /// <summary>The second paragraph's two-character caret offset.</summary>
    internal const int SecondParagraphCaretOffset = 2;

    /// <summary>The insertion offset between the two page-break fixture words.</summary>
    internal const int PageBreakInsertionOffset = 6;

    /// <summary>Raises a routed keyboard gesture.</summary>
    /// <param name="editor">The editor.</param>
    /// <param name="key">The key.</param>
    /// <param name="modifiers">The modifiers.</param>
    /// <returns>The routed arguments.</returns>
    internal static KeyEventArgs Press(RichTextBox editor, Key key, KeyModifiers modifiers = KeyModifiers.None)
    {
        var args = new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = key, KeyModifiers = modifiers };
        editor.RaiseEvent(args);
        return args;
    }
}
