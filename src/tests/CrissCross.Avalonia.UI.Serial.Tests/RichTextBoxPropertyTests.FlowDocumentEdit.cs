// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.FlowDocumentEditPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks the blocks of an editor always match its content, whatever was done to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditorBlocks_MatchAFullRebuild()
    {
        Gen.Select(FlowDocumentEditPropertyFixtures.Sources, Edits.Array[1, MostEdits], Gen.Bool, Drawn.Of).Sample(
            static (source, edits, pages) =>
            {
                var editor = new RichTextBox { Text = source, EditMode = RichTextEditMode.Edit, IsPageLayoutEnabled = pages };
                var window = new Window { Content = editor, Width = Width, Height = Height };
                window.Show();
                try
                {
                    foreach (var edit in edits)
                    {
                        Apply(editor, edit);
                        var rebuilt = Create(editor.Document.Text);
                        if (Describe(editor.Document) != Describe(rebuilt))
                        {
                            return false;
                        }
                    }

                    return true;
                }
                finally
                {
                    window.Close();
                }
            },
            iter: FlowDocumentEditPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new RichTextBox().PlainText).IsEmpty();
    }
}
