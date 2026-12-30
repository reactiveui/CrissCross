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

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks every element of a story answers its role, and only a link can be invoked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StoryElements_AnswerForTheirRole()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isShown, isClipped, hasDocument) =>
            {
                var editor = new RichTextBox();
                var activated = 0;
                editor.HyperlinkActivated += (_, args) =>
                {
                    activated++;
                    args.Handled = true;
                };
                var presenter = new FormattedTextPresenter { Document = hasDocument ? new RichTextBox { Text = Story }.Document : null };
                var region = new global::Avalonia.Controls.Border { Child = presenter, ClipToBounds = isClipped };
                var window = new Window { Content = region };
                if (isShown)
                {
                    window.Show();
                    window.UpdateLayout();
                }

                try
                {
                    var root = new RichTextStoryAutomationPeer(editor, region, presenter, "header", 1);
                    var links = 0;
                    var result = Answers(root, isShown, ref links);
                    return result && activated == links && links == (hasDocument ? StoryLinks : 0) && root.Value.Length > 0 == hasDocument;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: RichTextStoryPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(Story).Contains("named");
    }

    /// <summary>Checks a table row starts where its first cell does, and a row with none starts at the end of the table.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task TableRows_StartAtTheirFirstCell()
    {
        Gen.Select(Gen.Int[0, MostCells].Array[0, MostCells], Gen.Int[0, MostCells], Drawn.Of).Sample(
            static (rows, wanted) =>
            {
                var cells = new RichTextTableCell[rows.Length];
                var start = 0;
                for (var index = 0; index < rows.Length; index++)
                {
                    cells[index] = new() { Row = rows[index], StartIndex = start, Length = index + 1 };
                    start += index + 1;
                }

                var expected = Array.Find(cells, cell => cell.Row == wanted)?.StartIndex ?? start;
                return FormattedTextPresenter.FindTableRowStart(new() { Cells = cells }, wanted) == expected;
            },
            iter: RichTextStoryPropertyFixtures.Samples);

        await Assert.That(FormattedTextPresenter.FindTableRowStart(new(), 0)).IsEqualTo(0);
    }
}
