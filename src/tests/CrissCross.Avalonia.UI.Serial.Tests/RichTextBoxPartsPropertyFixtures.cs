// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Panel = Avalonia.Controls.Panel;
using TextBox = Avalonia.Controls.TextBox;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box parts tests share.</summary>
internal static class RichTextBoxPartsPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>The number of choices of the parts of a template.</summary>
    internal const int PartSets = 8;

    /// <summary>The part which is a text box.</summary>
    internal const int TextBoxPart = 1;

    /// <summary>The part which shows the formatted document.</summary>
    internal const int PresenterPart = 2;

    /// <summary>The part which shows pages.</summary>
    internal const int PagePart = 4;

    /// <summary>The number of edit modes.</summary>
    internal const int Modes = 3;

    /// <summary>A point outside any text.</summary>
    internal const int FarAway = 500;

    /// <summary>A document with two paragraphs.</summary>
    internal const string Two = "<p>one</p><p>two</p>";

    /// <summary>Gets the keys that are pressed.</summary>
    internal static IReadOnlyList<Key> Keys => [Key.B, Key.I, Key.Home, Key.End, Key.Up, Key.Down, Key.Z, Key.A];

    /// <summary>Gets the characters of a text that are not white space or list marks.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The letters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Letters(string text) => string.Concat(Array.FindAll(text.ToCharArray(), char.IsLetter));

    /// <summary>Makes a template holding some of the parts the editor looks for.</summary>
    /// <param name="parts">The parts it holds.</param>
    /// <param name="made">Receives the text box when the template makes one.</param>
    /// <returns>The template.</returns>
    internal static FuncControlTemplate<RichTextBox> Template(int parts, Action<TextBox>? made = null) => new((_, scope) =>
    {
        var panel = new Panel();
        if ((parts & TextBoxPart) != 0)
        {
            var box = new TextBox { Name = "PART_TextBox" };
            scope.Register(box.Name, box);
            panel.Children.Add(box);
            made?.Invoke(box);
        }

        if ((parts & PresenterPart) != 0)
        {
            var presenter = new FormattedTextPresenter { Name = "PART_FormattedPresenter" };
            scope.Register(presenter.Name, presenter);
            panel.Children.Add(presenter);
        }

        if ((parts & PagePart) != 0)
        {
            var pages = new PagedDocumentPresenter { Name = "PART_PagedPresenter" };
            scope.Register(pages.Name, pages);
            panel.Children.Add(pages);
        }

        return panel;
    });

    /// <summary>A clipboard which fails with an error that is not a refusal.</summary>
    internal sealed class FailingClipboard : IRichTextClipboardAdapter
    {
        /// <inheritdoc/>
        public bool ContainsPlainText => true;

        /// <inheritdoc/>
        public bool ContainsHtml => false;

        /// <inheritdoc/>
        public bool ContainsImage => false;

        /// <inheritdoc/>
        public string? PlainText
        {
            get => throw new InvalidOperationException("The clipboard is gone.");
            set => ImageSource = value;
        }

        /// <inheritdoc/>
        public string? HtmlText { get; set; }

        /// <inheritdoc/>
        public string? ImageSource { get; set; }

        /// <inheritdoc/>
        public void SetPlainText(string? text) => ImageSource = text;

        /// <inheritdoc/>
        public void SetHtml(string? html) => HtmlText = html;

        /// <inheritdoc/>
        public void SetImage(string? imageSource) => ImageSource = imageSource;
    }

    /// <summary>An editor which lets a test open a link.</summary>
    internal sealed class LaunchingEditor : RichTextBox
    {
        /// <summary>Opens a link.</summary>
        /// <param name="address">The address.</param>
        /// <returns>Whether it opened.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task<bool> Launch(Uri address) => LaunchHyperlinkAsync(address);
    }
}
