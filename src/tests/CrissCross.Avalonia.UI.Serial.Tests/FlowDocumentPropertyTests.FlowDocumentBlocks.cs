// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.Layout;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.FlowDocumentBlocksPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FlowDocument</c>.</summary>
public sealed partial class FlowDocumentPropertyTests
{
    /// <summary>Checks each paragraph, run, line break and picture has what was written for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Blocks_HoldWhatTheSourceWrites()
    {
        Paragraphs.Array[1, Most].Sample(
            static paragraphs =>
            {
                var document = new FlowDocument();
                var changes = 0;
                document.TextChanged += (_, _) => changes++;
                var html = Write(paragraphs);
                document.SetText(html);
                return changes == 1 && document.Text == html && Describe(document.Blocks) == Expect(paragraphs);
            },
            threads: 1);

        await Assert.That(new FlowDocument().Blocks).IsEmpty();
    }

    /// <summary>Checks a document refuses text over its own limits and keeps what it held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task ResourceLimits_ApplyToTheNextChange()
    {
        Gen.Select(Gen.Int[1, Most * Most], Gen.Int[1, Most * Most], Drawn.Of).Sample(
            static (most, length) =>
            {
                var limits = ControlResourceLimits.Default with { MaximumTableColumns = most };
                var document = new FlowDocument { ResourceLimits = limits };
                var cells = new StringBuilder("<table><tr>").Insert("<table><tr>".Length, "<td>a</td>", length).Append("</tr></table>");
                try
                {
                    document.SetText(cells.ToString());
                }
                catch (InvalidDataException)
                {
                    return length > most && document.Length == 0;
                }

                return length <= most && document.Text == cells.ToString() && ReferenceEquals(document.ResourceLimits, limits);
            },
            threads: 1);

        await Assert.That(new FlowDocument().ResourceLimits).IsNull();
    }
}
