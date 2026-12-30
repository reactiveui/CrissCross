// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RunInline</c>.</summary>
public sealed class RunInlinePropertyTests
{
    /// <summary>Checks a new inline starts with no formatting and keeps what it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FontWeightAndFontStyleAndForegroundAndBackgroundAndFontFamilyAndFontSizeAndTextDecorations_AreKept() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<FontWeight>(), Gen.Enum<FontStyle>(), Gen.Int[Registration.Least, Registration.Greatest], Drawn.Of).Sample(
            static (weight, style, size) =>
            {
                FlowDocument.RunInline inline = new();
                var isPlain = inline is { FontWeight: FontWeight.Normal, FontStyle: FontStyle.Normal, TextDecorations.Count: 0 }
                    && inline is { Foreground: null, Background: null, FontFamily: null, FontSize: null };
                FontFamily family = new("Arial");
                inline.FontWeight = weight;
                inline.FontStyle = style;
                inline.FontSize = size;
                inline.FontFamily = family;
                inline.Foreground = Brushes.Red;
                inline.Background = Brushes.Blue;
                return isPlain && inline.FontWeight == weight && inline.FontStyle == style && Equals(inline.FontSize, (double)size)
                    && Equals(inline.FontFamily, family) && ReferenceEquals(inline.Foreground, Brushes.Red)
                    && ReferenceEquals(inline.Background, Brushes.Blue) && inline.TextDecorations.Count == 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a new run holds no text and keeps the text it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Text_IsKept() =>
        await Assert.That(static () => Gen.String.Sample(
            static text =>
            {
                FlowDocument.RunInline run = new();
                var isEmpty = run.Text.Length == 0;
                run.Text = text;
                return isEmpty && run.Text == text;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
