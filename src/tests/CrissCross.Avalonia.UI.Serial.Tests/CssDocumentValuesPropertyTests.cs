// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Controls;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextStoryPropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>CssDocumentValues</c>.</summary>
public sealed class CssDocumentValuesPropertyTests
{
    /// <summary>Checks a colour written with numbers or percentages has those channels.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Colours_HaveTheWrittenChannels()
    {
        Gen.Select(Gen.Int[0, Hundred], Gen.Int[0, Full], Gen.Int[0, Hundred], Gen.Bool, Drawn.Of).Sample(
            static (percent, number, alpha, isPercentAlpha) =>
            {
                var opacity = isPercentAlpha
                    ? $"{alpha.ToString(CultureInfo.InvariantCulture)}%"
                    : (alpha / (double)Hundred).ToString(CultureInfo.InvariantCulture);
                var text = string.Create(CultureInfo.InvariantCulture, $"rgba({percent}%, {number}, 0, {opacity})");
                var expectedRed = percent * Full / (double)Hundred;
                var expectedAlpha = alpha * Full / (double)Hundred;
                return CssDocumentValues.TryParseColor(text, out var color)
                    && Math.Abs(color.R - expectedRed) <= 1
                    && color.G == number
                    && Math.Abs(color.A - expectedAlpha) <= 1;
            },
            iter: Samples);

        await Assert.That(CssDocumentValues.TryParseColor("rgb(x%, 0, 0)", out _)).IsFalse();
    }
}
