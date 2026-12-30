// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Windows.UI;
using NativeButton = Microsoft.UI.Xaml.Controls.Button;
using NativeStackPanel = Microsoft.UI.Xaml.Controls.StackPanel;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what <see cref="HexTextEditor"/> does while a user types in a shown text box.</summary>
public sealed partial class HexTextEditorTests
{
    /// <summary>A whole color as a user types it.</summary>
    private const string Typed = "#aabbcc";

    /// <summary>The color the editor starts with.</summary>
    private static readonly Color Start = Color.FromArgb(0xFF, 1, 2, 3);

    /// <summary>A whole color applies while it is typed only when the editor is live, and always when focus leaves.</summary>
    /// <param name="isLive">Whether the editor applies while typing.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task Typing_AppliesTheColor(bool isLive)
    {
        List<Color> applied = [];
        var textBox = default(NativeTextBox);
        var other = default(NativeButton);
        var panel = default(NativeStackPanel);
        textBox = new();
        other = new();
        panel = new();
        panel.Children.Add(textBox);
        panel.Children.Add(other);
        var editor = new HexTextEditor(applied.Add, isLive);
        editor.Attach(textBox, Start, false);

        var whileTyping = -1;
        var typed = string.Empty;
        var shown = string.Empty;
        await TestWindow.Show(panel!, async () =>
        {
            _ = textBox!.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => textBox.FocusState != FocusState.Unfocused);
            textBox.Text = Typed;
            _ = await TestWindow.WaitUntil(() => applied.Count > 0);
            whileTyping = applied.Count;
            typed = textBox.Text;
            _ = other!.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => applied.Count > 0 && textBox.Text == "#AABBCC");
            shown = textBox.Text;
        });

        await Assert.That(whileTyping).IsEqualTo(isLive ? 1 : 0);
        await Assert.That(typed).IsEqualTo(Typed);
        await Assert.That(shown).IsEqualTo("#AABBCC");
        await Assert.That(applied.Count).IsEqualTo(1);
        await Assert.That(applied[0]).IsEqualTo(Color.FromArgb(0xFF, 0xAA, 0xBB, 0xCC));
    }

    /// <summary>A text box that was replaced no longer changes the color, and no text box is allowed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Attach_LeavesTheEarlierTextBox()
    {
        List<Color> applied = [];
        var first = default(NativeTextBox);
        var second = default(NativeTextBox);
        var other = default(NativeButton);
        var panel = default(NativeStackPanel);
        first = new();
        second = new();
        other = new();
        panel = new();
        panel.Children.Add(first);
        panel.Children.Add(second);
        panel.Children.Add(other);
        var editor = new HexTextEditor(applied.Add, true);
        editor.Attach(first, Start, false);
        editor.Attach(second, Start, false);
        editor.Attach(null, Start, false);
        editor.Update(Start, true);
        editor.Attach(second, Start, false);

        var left = string.Empty;
        await TestWindow.Show(panel!, async () =>
        {
            _ = first!.Focus(FocusState.Programmatic);
            first.Text = Typed;
            _ = other!.Focus(FocusState.Programmatic);
            _ = await TestWindow.WaitUntil(() => other.FocusState != FocusState.Unfocused);
            left = first.Text;
        });

        await Assert.That(applied).IsEmpty();
        await Assert.That(left).IsEqualTo(Typed);
    }
}
