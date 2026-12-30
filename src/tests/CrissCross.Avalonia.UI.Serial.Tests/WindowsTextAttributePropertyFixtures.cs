// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows text attribute tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsTextAttributePropertyFixtures
{
    /// <summary>The most words in a document.</summary>
    internal const int Words = 5;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>An identifier no attribute has.</summary>
    internal const int UnknownAttribute = 1;

    /// <summary>The identifier of the font weight attribute.</summary>
    internal const int FontWeightAttribute = 40_007;

    /// <summary>The identifier of the italic attribute.</summary>
    internal const int ItalicAttribute = 40_014;

    /// <summary>The identifier of the underline style attribute.</summary>
    internal const int UnderlineAttribute = 40_030;

    /// <summary>The identifier of the strikethrough style attribute.</summary>
    internal const int StrikethroughAttribute = 40_026;

    /// <summary>The weight of bold text.</summary>
    internal const int BoldWeight = 700;

    /// <summary>The weight of normal text.</summary>
    internal const int NormalWeight = 400;

    /// <summary>The link word of a document.</summary>
    internal const string Link = "link";

    /// <summary>Gets the attributes markup can set, with the tag setting each and its value on and off.</summary>
    internal static IReadOnlyList<Drawn<string, int, object, object>> Attributes =>
    [
        new("b", FontWeightAttribute, BoldWeight, NormalWeight),
        new("i", ItalicAttribute, true, false),
        new("u", UnderlineAttribute, 1, 0),
        new("s", StrikethroughAttribute, 1, 0),
    ];

    /// <summary>Writes words, some formatted, and reads them through a range.</summary>
    /// <param name="attribute">Which attribute.</param>
    /// <param name="formatted">Whether each word has it.</param>
    /// <param name="wanted">Whether to search for text with it or without.</param>
    /// <param name="backward">Whether to search from the end.</param>
    /// <returns><see langword="true"/> when the range reads what was written.</returns>
    internal static bool Reads(int attribute, bool[] formatted, bool wanted, bool backward)
    {
        var (tag, id, on, off) = Attributes[attribute];
        var (markup, text, marks) = Write(tag, formatted);
        var editor = new RichTextBox { Text = markup, IsDocumentEnabled = true };
        using var context = SilentAutomationCalls.Context(new() { Content = editor });
        var root = context.Node(new RichTextBoxAutomationPeer(editor));
        var provider = (IWindowsTextProvider)root.GetPatternProvider(TextPatternId)!;
        var words = provider.GetDocumentRange().FindText(text, false, false)!;
        var found = words.FindAttribute(id, wanted ? on : off, backward);
        var (start, length) = Run(marks, wanted, backward);
        var isUniform = !marks.Contains(!marks[0]);
        var linked = provider.GetDocumentRange().FindText(Link, false, false)!;
        return Every.One(
            string.Equals(words.GetAttributeValue(id).ToString(), isUniform ? (marks[0] ? on : off).ToString() : SilentAutomationCalls.Mixed.ToString(), StringComparison.Ordinal),
            ReferenceEquals(words.GetAttributeValue(id), SilentAutomationCalls.Mixed) == !isUniform,
            ReferenceEquals(words.GetAttributeValue(UnknownAttribute), SilentAutomationCalls.NotSupported),
            length == 0 ? found is null : string.Equals(found?.GetText(-1), text[start..(start + length)], StringComparison.Ordinal),
            ReferenceEquals(words.GetEnclosingElement(), root) || provider.RangeFromChild(words.GetEnclosingElement()).GetText(-1).Contains(text, StringComparison.Ordinal),
            provider.RangeFromChild(linked.GetEnclosingElement()).GetText(-1) == Link);
    }

    /// <summary>Writes words, some inside a formatting tag, then a link.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="formatted">Whether each word is inside it.</param>
    /// <returns>The markup, the text of the words, and whether each character of that text is formatted.</returns>
    internal static Drawn<string, string, List<bool>> Write(string tag, bool[] formatted)
    {
        var markup = new StringBuilder("<p>");
        var text = new StringBuilder();
        var marks = new List<bool>();
        for (var index = 0; index < formatted.Length; index++)
        {
            var word = $"w{index}";
            if (index > 0)
            {
                _ = markup.Append(' ');
                _ = text.Append(' ');
                marks.Add(false);
            }

            _ = markup.Append(formatted[index] ? $"<{tag}>{word}</{tag}>" : word);
            _ = text.Append(word);
            for (var character = 0; character < word.Length; character++)
            {
                marks.Add(formatted[index]);
            }
        }

        return new(markup.Append(" <a href=\"https://example.com/\">").Append(Link).Append("</a></p>").ToString(), text.ToString(), marks);
    }

    /// <summary>Finds the first or last run of characters marked as wanted.</summary>
    /// <param name="marks">Whether each character has the attribute.</param>
    /// <param name="wanted">What to look for.</param>
    /// <param name="backward">Whether to take the last run.</param>
    /// <returns>Where the run starts and its length, which is zero when there is none.</returns>
    internal static Drawn<int, int> Run(List<bool> marks, bool wanted, bool backward)
    {
        var index = backward ? marks.LastIndexOf(wanted) : marks.IndexOf(wanted);
        if (index < 0)
        {
            return new(0, 0);
        }

        var first = index;
        var last = index;
        while (first > 0 && marks[first - 1] == wanted)
        {
            first--;
        }

        while (last < marks.Count - 1 && marks[last + 1] == wanted)
        {
            last++;
        }

        return new(first, last - first + 1);
    }
}
