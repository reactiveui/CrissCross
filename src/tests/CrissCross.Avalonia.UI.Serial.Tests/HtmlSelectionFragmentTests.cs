// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.HostileDocumentFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>HtmlSelectionFragment</c>.</summary>
public sealed partial class HtmlSelectionFragmentTests
{
    /// <summary>Verifies empty formatting elements are removed as removing one pair at a time until none is left would.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EmptyFormattingElements_AreRemovedAsOneAtATime()
    {
        Gen.OneOf("<b>", "</b>", "<i>", "</i>", "<EM>", "</em>", "x", "<span>", "</span>", "<br>")
            .Array[0, MostPieces]
            .Sample(
                static pieces =>
                {
                    var source = $"z{string.Concat(pieces)}";
                    var document = new RichTextDocument();
                    document.SetText(source);
                    document.Delete(0, 1);

                    var expected = HtmlSelectionFragment.Replace(source, 0, 1, string.Empty);
                    string previous;
                    do
                    {
                        previous = expected;
                        foreach (var name in (string[])["strong", "b", "em", "i", "u", "s", "strike", "del"])
                        {
                            expected = expected.Replace($"<{name}></{name}>", string.Empty, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                    while (!string.Equals(previous, expected, StringComparison.Ordinal));

                    return document.PlainText == expected;
                },
                threads: 1);
        await Task.CompletedTask;
    }
}
