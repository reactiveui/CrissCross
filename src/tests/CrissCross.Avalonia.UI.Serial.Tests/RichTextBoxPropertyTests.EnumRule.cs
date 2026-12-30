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

/// <summary>Tests for <c>RichTextBox</c>.</summary>
public sealed partial class RichTextBoxPropertyTests
{
    /// <summary>Checks each enum the library only carries keeps its public names and numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task StoredNumbers_DoNotMove()
    {
        Gen.Int[0, Numbered().Length - 1].Sample(static index => IsNumbered(Numbered()[index].First, Numbered()[index].Second), threads: 1);

        await Assert.That(IsNumbered(ClockIdentifier.Clock24Hour, "Clock24Hour Clock12Hour")).IsFalse();
    }

    /// <summary>Checks only a display editor refuses typing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task EditMode_DecidesWhetherTextChanges()
    {
        Gen.Select(Gen.Enum<RichTextEditMode>(), Gen.String[Gen.Char['a', 'z'], 1, 6], Drawn.Of).Sample(
            static (mode, word) =>
            {
                var editor = new RichTextBox { EditMode = mode };
                editor.SetPlainText("start");
                editor.SelectAll();
                editor.ReplaceSelection(word);
                editor.CaretIndex = 1;
                return editor.Document.PlainText == (mode == RichTextEditMode.Display ? "start" : word) && editor.GetValue(RichTextBox.CaretIndexProperty) == 1;
            },
            iter: EnumRulePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(RichTextBox.CaretIndexProperty.Name).IsEqualTo(nameof(RichTextBox.CaretIndex));
    }
}
