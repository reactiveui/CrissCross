// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextPartsPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextDocument</c>.</summary>
public sealed partial class RichTextDocumentPropertyTests
{
    /// <summary>Checks toggling formatting over no text changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Formatting_OverNoTextChangesNothing()
    {
        Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 9], Gen.Enum<TextFormatType>(), Drawn.Of).Sample(
            static (text, format) =>
            {
                var document = new RichTextDocument();
                document.SetText($"<p>{text}</p>");
                var held = document.PlainText;
                return !document.ToggleFormatting(0, 0, format) && document.PlainText == held && document.GetHtmlRange(0, 0).Length == 0;
            },
            iter: Samples,
            threads: 1);

        await Assert.That(new RichTextDocument().GetHtmlRange(0, 1)).IsEmpty();
    }
}
