// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextEditingModelPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextMemoryClipboardAdapter</c>.</summary>
public sealed partial class RichTextMemoryClipboardAdapterPropertyTests
{
    /// <summary>Checks the memory clipboard holds what was last set for each format, and says so only for text that is not empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MemoryClipboard_HoldsTheLastValueOfEachFormat()
    {
        var value = Gen.OneOf(Gen.Const((string?)null), Gen.Const((string?)string.Empty), Words.Select(static word => (string?)word));

        Gen.Select(value, value, value, Drawn.Of).Sample(
            static (text, html, image) =>
            {
                var clipboard = new RichTextMemoryClipboardAdapter();
                var startsEmpty = !clipboard.ContainsPlainText && !clipboard.ContainsHtml && !clipboard.ContainsImage;
                clipboard.SetPlainText(text);
                clipboard.SetHtml(html);
                clipboard.SetImage(image);
                return startsEmpty
                    && clipboard.PlainText == text
                    && clipboard.HtmlText == html
                    && clipboard.ImageSource == image
                    && clipboard.ContainsPlainText == !string.IsNullOrEmpty(text)
                    && clipboard.ContainsHtml == !string.IsNullOrEmpty(html)
                    && clipboard.ContainsImage == !string.IsNullOrEmpty(image);
            },
            threads: 1);

        await Assert.That(new RichTextMemoryClipboardAdapter().RtfText).IsNull();
    }
}
