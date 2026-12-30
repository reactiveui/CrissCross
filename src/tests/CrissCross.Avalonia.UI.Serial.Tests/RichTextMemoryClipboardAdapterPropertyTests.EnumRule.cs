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

/// <summary>Tests for <c>RichTextMemoryClipboardAdapter</c>.</summary>
public sealed partial class RichTextMemoryClipboardAdapterPropertyTests
{
    /// <summary>Checks the clipboard kept in memory holds rich text beside the other forms.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MemoryClipboard_HoldsRichText()
    {
        Gen.String.Sample(static rtf =>
        {
            var held = new RichTextMemoryClipboardAdapter { RtfText = rtf };
            return held.RtfText == rtf && !held.ContainsPlainText && !held.ContainsHtml && !held.ContainsImage;
        });

        await Assert.That(new RichTextMemoryClipboardAdapter().RtfText).IsNull();
    }
}
