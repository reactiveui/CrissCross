// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NativeText = Microsoft.UI.Xaml.Controls.TextBlock;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using OurText = CrissCross.Reactive.WinUI.UI.Controls.TextBlock;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using OurText = CrissCross.WinUI.UI.Controls.TextBlock;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text that the typography controls share.</summary>
public sealed class TypographyTextsTests
{
    /// <summary>The difference two sizes may have.</summary>
    private const double Tolerance = 0.001D;

    /// <summary>A font size no style gives.</summary>
    private const double LocalSize = 31D;

    /// <summary>The text moves to the presenter it is attached to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Attach_MovesTheTextBetweenPresenters()
    {
        var host = new OurText();
        var first = new ContentPresenter();
        var second = new ContentPresenter();
        TypographyTexts.Attach(host, first);
        TypographyTexts.Attach(host, second);
        var moved = first.Content is null && second.Content is not null;
        TypographyTexts.Attach(host, null);
        await Assert.That((moved && second.Content is null)).IsTrue();
    }

    /// <summary>A local font is copied, and a cleared one is removed from the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CopyFont_FollowsLocalValues()
    {
        var control = new OurText { FontSize = LocalSize };
        var text = TypographyTexts.CreateText();
        TypographyTexts.CopyFont(control, text);
        var copied = Math.Abs(text.FontSize - LocalSize) < Tolerance;
        control.ClearValue(Control.FontSizeProperty);
        TypographyTexts.CopyFont(control, text);
        await Assert.That((copied && text.ReadLocalValue(NativeText.FontSizeProperty) == DependencyProperty.UnsetValue)).IsTrue();
    }

    /// <summary>Each setting starts as the text block has it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Metadata_HasTheDefaults() =>
        await Assert.That((Equals(TypographyTexts.TextWrappingMetadata().DefaultValue, TextWrapping.NoWrap)
            && Equals(TypographyTexts.TextTrimmingMetadata().DefaultValue, TextTrimming.None)
            && Equals(TypographyTexts.TextAlignmentMetadata().DefaultValue, TextAlignment.Left)
            && Equals(TypographyTexts.TextDecorationsMetadata().DefaultValue, Windows.UI.Text.TextDecorations.None)
            && Equals(TypographyTexts.LineHeightMetadata().DefaultValue, 0D)
            && Equals(TypographyTexts.LineStackingStrategyMetadata().DefaultValue, LineStackingStrategy.MaxHeight)
            && Equals(TypographyTexts.MaxLinesMetadata().DefaultValue, 0)
            && Equals(TypographyTexts.IsTextSelectionEnabledMetadata().DefaultValue, false))).IsTrue();
}
