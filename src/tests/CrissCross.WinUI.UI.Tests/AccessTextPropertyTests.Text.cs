// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.UI.Text;
using NativeContent = Microsoft.UI.Xaml.Controls.ContentPresenter;
using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;
using NativeText = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using Subject = CrissCross.Reactive.WinUI.UI.Controls.AccessText;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Subject = CrissCross.WinUI.UI.Controls.AccessText;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text block that <c>AccessText</c> shows.</summary>
public sealed partial class AccessTextPropertyTests
{
    /// <summary>A template that has only the text host part.</summary>
    private const string HostTemplate =
        """
        <ControlTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                         xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <ContentPresenter x:Name="PART_TextHost" />
        </ControlTemplate>
        """;

    /// <summary>The presenter shows the text block, which has the text, the decorations and the font of the control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplateAndTextElementAndInlinesAndTextDecorationsAndApplyFont_ShowTheTextBlock() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.OneOf("a", "b", " ", "_", "c d").Array[0, 6], Gen.Int[8, 40], Gen.Bool, static (pieces, size, underline) => new TextSettings(string.Concat(pieces), size, underline)),
            static (panel, settings) =>
            {
                var control = new TextProbe { Template = (NativeTemplate)XamlReader.Load(HostTemplate) };
                _ = ShownSamples.Place(panel, control);
                control.Text = settings.Text;
                control.FontSize = settings.Size;
                var decorations = settings.Underline ? TextDecorations.Underline : TextDecorations.None;
                control.TextDecorations = decorations;
                var block = (NativeText)control.Element;
                var shown = control.Inlines.Count == 0 ? block.Text : Joined(control.Inlines);
                control.Refont();
                return ReferenceEquals(ShownSamples.Descendant<NativeContent>(control)!.Content, block)
                    && ReferenceEquals(control.Inlines, block.Inlines)
                    && shown == control.Text
                    && block.TextDecorations == decorations
                    && Equals(control.GetValue(Subject.TextDecorationsProperty), decorations)
                    && DoubleComparison.AreClose(block.FontSize, settings.Size);
            })).IsTrue();

    /// <summary>Joins the text of the runs.</summary>
    /// <param name="inlines">The runs.</param>
    /// <returns>The text.</returns>
    private static string Joined(InlineCollection inlines)
    {
        var text = new System.Text.StringBuilder();
        foreach (var inline in inlines)
        {
            _ = text.Append(inline is Run run ? run.Text : string.Empty);
        }

        return text.ToString();
    }

    /// <summary>A text and the settings of its font.</summary>
    /// <param name="Text">The text.</param>
    /// <param name="Size">The size of the font.</param>
    /// <param name="Underline">Whether the text is underlined.</param>
    private readonly record struct TextSettings(string Text, int Size, bool Underline);

    /// <summary>Reaches the protected members.</summary>
    private sealed class TextProbe : Subject
    {
        /// <summary>Gets the element that shows the text.</summary>
        internal FrameworkElement Element => TextElement;

        /// <summary>Copies the font again.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Refont() => ApplyFont();
    }
}
