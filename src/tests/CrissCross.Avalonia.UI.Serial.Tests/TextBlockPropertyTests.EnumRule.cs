// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Reactive.Avalonia.UI.Controls.TextBlock;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Avalonia.UI.Controls.TextBlock;
#endif
using static CrissCross.Avalonia.UI.Tests.EnumRulePropertyFixtures;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>TextBlock</c>.</summary>
public sealed partial class TextBlockPropertyTests
{
    /// <summary>Checks a higher typography never draws smaller text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Typography_GrowsWithItsOrder()
    {
        Gen.Select(Gen.Enum<FontTypography>(), Gen.Enum<FontTypography>(), Drawn.Of).Sample(
            static (first, second) =>
            {
                var low = first <= second ? first : second;
                var high = first <= second ? second : first;
                var small = new TextBlock { FontTypography = low, Text = "x" };
                var large = new TextBlock { FontTypography = high, Text = "x" };
                using ControlHost one = new(small);
                using ControlHost two = new(large);
                return small.FontSize <= large.FontSize;
            },
            iter: EnumRulePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new TextBlock().FontTypography).IsEqualTo(FontTypography.Body);
    }
}
