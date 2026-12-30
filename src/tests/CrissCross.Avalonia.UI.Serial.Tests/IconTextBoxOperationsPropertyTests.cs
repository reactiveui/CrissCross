// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using TextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using TextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="IconTextBoxOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class IconTextBoxOperationsPropertyTests
{
    /// <summary>For any text the caret, the placeholder, the button and clearing agree with its length.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPlaceholderVisibility_MoveCaretToEnd_AndClear_FollowTheText() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.String[Gen.Char["ab "], 0, 8], Drawn.Of).Sample(
            static (isEnabled, text) =>
            {
                var box = new TextBox { PlaceholderEnabled = isEnabled, ClearButtonEnabled = isEnabled, Text = text };
                IconTextBoxOperations.SetPlaceholderVisibility(box);
                IconTextBoxOperations.MoveCaretToEnd(box);
                IconTextBoxOperations.RevealClearButton(box);
                IconTextBoxOperations.HideClearButton(box);
                var isRight = box.CurrentPlaceholderEnabled == (isEnabled && text.Length == 0)
                    && box.CaretIndex == text.Length
                    && !box.GetValue(TextBox.ShowClearButtonProperty);
                IconTextBoxOperations.Clear(box);
                return isRight && string.IsNullOrEmpty(box.Text);
            },
            iter: 30,
            threads: 1)).ThrowsNothing();
}
