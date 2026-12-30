// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RichTextBoxCoreFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentTests
{
    /// <summary>Verifies that HTML tags do not count toward the document length or selected text offsets.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FlowDocument_UsesRenderedOffsetsForFormattedHtml()
    {
        var document = new FlowDocument();

        document.SetText(FormattedHelloWorld);
        var selected = document.GetTextRange(
            document.GetTextPointer(HelloStartOffset),
            document.GetTextPointer(HelloLength));

        await Assert.That(document.Length).IsEqualTo(HelloWorldLength);
        await Assert.That(selected).IsEqualTo(HelloText);
    }

    /// <summary>Verifies that replacing visible text leaves markup outside the replacement intact.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FlowDocument_Replace_UsesRenderedOffsetsWithoutCorruptingMarkup()
    {
        var document = new FlowDocument();

        document.SetText(FormattedHelloWorld);
        document.Replace(WorldStartOffset, WorldLength, AvaloniaText);

        await Assert.That(document.PlainText).IsEqualTo(HelloAvaloniaText);
        await Assert.That(document.Text).IsEqualTo("<strong>Hello</strong> Avalonia");
    }
}
