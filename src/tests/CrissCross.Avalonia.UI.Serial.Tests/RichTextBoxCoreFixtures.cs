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

/// <summary>The setup the rich text box core tests share.</summary>
internal static class RichTextBoxCoreFixtures
{
    /// <summary>The formatted Hello world fixture.</summary>
    internal const string FormattedHelloWorld = "<strong>Hello</strong> world";

    /// <summary>The Hello text fixture.</summary>
    internal const string HelloText = "Hello";

    /// <summary>The Avalonia text fixture.</summary>
    internal const string AvaloniaText = "Avalonia";

    /// <summary>The Hello Avalonia text fixture.</summary>
    internal const string HelloAvaloniaText = "Hello Avalonia";

    /// <summary>The Hello world text fixture.</summary>
    internal const string HelloWorldText = "Hello world";

    /// <summary>The rendered start offset for the word Hello.</summary>
    internal const int HelloStartOffset = 0;

    /// <summary>The rendered length of the word Hello.</summary>
    internal const int HelloLength = 5;

    /// <summary>The rendered start offset for the word world.</summary>
    internal const int WorldStartOffset = 6;

    /// <summary>The rendered length of the word world.</summary>
    internal const int WorldLength = 5;

    /// <summary>The rendered length of Hello world.</summary>
    internal const int HelloWorldLength = 11;

    /// <summary>The rendered length of Hello Avalonia.</summary>
    internal const int HelloAvaloniaLength = 14;

    /// <summary>The rendered length of the word Avalonia.</summary>
    internal const int AvaloniaLength = 8;

    /// <summary>Exposes keyboard input so tests can exercise editor shortcuts without a window.</summary>
    internal sealed class TestableRichTextBox : RichTextBox
    {
        /// <summary>Sends a key-down event with Control held.</summary>
        /// <param name="key">The key pressed in the shortcut.</param>
        internal void SendKey(Key key)
        {
            var args = new KeyEventArgs { Key = key, KeyModifiers = KeyModifiers.Control };

            OnKeyDown(args);
        }
    }

    /// <summary>Stores clipboard formats in memory so tests do not need the system clipboard.</summary>
    internal sealed class FakeRichTextClipboardAdapter : IRichTextClipboardAdapter
    {
        /// <summary>Gets or sets the plain text.</summary>
        public string? PlainText { get; set; }

        /// <summary>Gets or sets the HTML text.</summary>
        public string? HtmlText { get; set; }

        /// <summary>Gets or sets the image source.</summary>
        public string? ImageSource { get; set; }

        /// <summary>Gets a value indicating whether plain text is available.</summary>
        public bool ContainsPlainText => !string.IsNullOrEmpty(PlainText);

        /// <summary>Gets a value indicating whether HTML text is available.</summary>
        public bool ContainsHtml => !string.IsNullOrEmpty(HtmlText);

        /// <summary>Gets a value indicating whether an image is available.</summary>
        public bool ContainsImage => !string.IsNullOrEmpty(ImageSource);

        /// <summary>Stores the plain text clipboard content.</summary>
        /// <param name="text">The text to store, or null to clear this format.</param>
        public void SetPlainText(string? text) => PlainText = text;

        /// <summary>Stores the HTML clipboard content.</summary>
        /// <param name="html">The markup to store, or null to clear this format.</param>
        public void SetHtml(string? html) => HtmlText = html;

        /// <summary>Stores the clipboard image source.</summary>
        /// <param name="imageSource">The image reference to store, or null to clear this format.</param>
        public void SetImage(string? imageSource) => ImageSource = imageSource;
    }
}
