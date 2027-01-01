// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reconciles plain-text editor changes with the rich HTML document model.</summary>
internal static class RichTextEditingShim
{
    /// <summary>Applies the smallest plain-text change while retaining markup outside the edited range.</summary>
    /// <param name="document">The document to update.</param>
    /// <param name="newText">The new rendered text.</param>
    /// <param name="encodeText">Optional insertion formatting encoder.</param>
    /// <returns><see langword="true"/> when the document changed.</returns>
    internal static bool ApplyPlainTextChange(FlowDocument document, string newText, Func<string, int, string>? encodeText = null)
    {
        ArgumentExceptionHelper.ThrowIfNull(document);
        ArgumentExceptionHelper.ThrowIfNull(newText);

        var oldText = document.PlainText;
        if (string.Equals(oldText, newText, StringComparison.Ordinal))
        {
            return false;
        }

        var replacement = CalculateReplacement(oldText, newText);
        var prefixLength = replacement.Start;
        var removedLength = replacement.Length;
        var insertedText = replacement.Text;

        if (prefixLength == 0 && removedLength == oldText.Length)
        {
            document.SetText(EncodeInsertion(insertedText, prefixLength, encodeText));
            return true;
        }

        document.EditContent(source =>
        {
            for (var index = removedLength - 1; index >= 0;)
            {
                // Taking one character can take more drawn text with it, such as a line that only a removed break kept
                // open. A place this leaves past the end has nothing to take, and the delete does nothing there.
                var previousLength = source.Length;
                source.Delete(prefixLength + index, 1);
                var projectedCharactersRemoved = Math.Max(1, previousLength - source.Length);
                index -= projectedCharactersRemoved;
            }

            if (insertedText.Length == 0)
            {
                return;
            }

            // For the same reason the text can now end before the place that was typed at. The new text goes at the end.
            var position = Math.Min(prefixLength, source.Length);
            source.Insert(position, EncodeInsertion(insertedText, position, encodeText));
        });
        return true;
    }

    /// <summary>Finds the smallest changed range between two rendered text values.</summary>
    /// <param name="oldText">The committed text.</param>
    /// <param name="newText">The replacement text.</param>
    /// <returns>The changed range and inserted characters.</returns>
    internal static TextReplacement CalculateReplacement(string oldText, string newText)
    {
        // A line break of two characters is one thing in the document, so a change takes all of it or none of it.
        var prefix = GetCommonPrefixLength(oldText, newText);
        while (SplitsLineBreak(oldText, prefix) || SplitsLineBreak(newText, prefix))
        {
            prefix--;
        }

        var suffix = GetCommonSuffixLength(oldText, newText, prefix);
        while (SplitsLineBreak(oldText, oldText.Length - suffix) || SplitsLineBreak(newText, newText.Length - suffix))
        {
            suffix--;
        }

        return new(prefix, oldText.Length - prefix - suffix, newText[prefix..(newText.Length - suffix)]);
    }

    /// <summary>Determines whether a position falls between the two characters of a Windows line break.</summary>
    /// <param name="text">The text.</param>
    /// <param name="position">The position.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool SplitsLineBreak(string text, int position) =>
        position > 0 && position < text.Length && text[position - 1] == '\r' && text[position] == '\n';

    /// <summary>Encodes replacement characters using the editor's insertion styles.</summary>
    /// <param name="text">Inserted characters.</param>
    /// <param name="position">Document insertion position.</param>
    /// <param name="encoder">Optional custom encoder.</param>
    /// <returns>The replacement HTML.</returns>
    private static string EncodeInsertion(string text, int position, Func<string, int, string>? encoder) =>
        encoder?.Invoke(text, position) ?? HtmlClipboardUtilities.EncodePlainText(text);

    /// <summary>Gets the number of matching characters at the start of two strings.</summary>
    /// <param name="left">The first string.</param>
    /// <param name="right">The second string.</param>
    /// <returns>The common prefix length.</returns>
    private static int GetCommonPrefixLength(string left, string right)
    {
        var maximum = Math.Min(left.Length, right.Length);
        var index = 0;
        while (index < maximum && left[index] == right[index])
        {
            index++;
        }

        return index;
    }

    /// <summary>Gets the number of matching characters at the end of two strings.</summary>
    /// <param name="left">The first string.</param>
    /// <param name="right">The second string.</param>
    /// <param name="prefixLength">The already matched prefix length.</param>
    /// <returns>The common suffix length.</returns>
    private static int GetCommonSuffixLength(string left, string right, int prefixLength)
    {
        var maximum = Math.Min(left.Length, right.Length) - prefixLength;
        var length = 0;
        while (length < maximum && left[left.Length - length - 1] == right[right.Length - length - 1])
        {
            length++;
        }

        return length;
    }
}
