// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentTests
{
    /// <summary>Verifies that HTML block boundaries remain visible to the editing surface.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task FlowDocument_ProjectsParagraphBoundariesAsNewLines()
    {
        var document = new FlowDocument();

        document.SetText("<p>First</p><p>Second</p>");

        await Assert.That(document.PlainText).IsEqualTo($"First{Environment.NewLine}Second{Environment.NewLine}");
    }
}
