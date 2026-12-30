// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using TextBox = CrissCross.Reactive.Avalonia.UI.Controls.TextBox;
#else
using CrissCross.Avalonia.UI.Controls;
using TextBox = CrissCross.Avalonia.UI.Controls.TextBox;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="IconTextBoxOperations"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("{ToString()}")]
public sealed class IconTextBoxOperationsTests
{
    /// <summary>The placeholder follows the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetPlaceholderVisibility_HidesItOverText()
    {
        var box = new TextBox { PlaceholderEnabled = true, Text = "a" };

        IconTextBoxOperations.SetPlaceholderVisibility(box);
        var overText = box.CurrentPlaceholderEnabled;
        IconTextBoxOperations.Clear(box);
        IconTextBoxOperations.SetPlaceholderVisibility(box);

        await Assert.That(overText).IsFalse();
        await Assert.That(box.CurrentPlaceholderEnabled).IsTrue();
    }

    /// <summary>A box without focus hides a shown clear button and does not reveal one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HideClearButton_AndRevealClearButton_NeedFocusToShow()
    {
        var box = new TextBox { ClearButtonEnabled = true, Text = "a" };
        _ = box.SetValue(TextBox.ShowClearButtonProperty, true);

        IconTextBoxOperations.HideClearButton(box);
        IconTextBoxOperations.RevealClearButton(box);
        IconTextBoxOperations.HideClearButton(box);

        await Assert.That(box.GetValue(TextBox.ShowClearButtonProperty)).IsFalse();
    }

    /// <summary>A focused box reveals the button over text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RevealClearButton_ShowsItOverTextWithFocus()
    {
        var box = new TextBox { ClearButtonEnabled = true, Text = "a" };
        using ControlHost host = new(box);
        _ = box.Focus();

        IconTextBoxOperations.RevealClearButton(box);

        await Assert.That(box.GetValue(TextBox.ShowClearButtonProperty)).IsTrue();
    }

    /// <summary>The caret goes after the last character.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MoveCaretToEnd_GoesPastTheText()
    {
        var box = new TextBox { Text = "word" };

        IconTextBoxOperations.MoveCaretToEnd(box);

        await Assert.That(box.CaretIndex).IsEqualTo("word".Length);
    }
}
