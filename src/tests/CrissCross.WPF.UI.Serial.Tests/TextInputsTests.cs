// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the behavior the text boxes share.</summary>
public sealed class TextInputsTests
{
    /// <summary>The placeholder shows only while the box is empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UpdatePlaceholder_FollowsTheText()
    {
        TextBox box = new();
        box.Text = "a";
        TextInputs.UpdatePlaceholder(box);
        var hidden = !box.CurrentPlaceholderEnabled;
        box.Text = string.Empty;
        TextInputs.UpdatePlaceholder(box);
        await Assert.That(hidden && box.CurrentPlaceholderEnabled).IsTrue();
    }

    /// <summary>Clearing empties a box with text and leaves an empty one alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Clear_EmptiesTheBox()
    {
        PasswordBox box = new();
        TextInputs.Clear(box);
        NumberBox number = new() { Value = 1 };
        TextInputs.Clear(number);
        await Assert.That(box.Text.Length == 0 && number.Text.Length == 0).IsTrue();
    }

    /// <summary>A box without the keyboard neither shows nor keeps the clear button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ClearButton_WithoutTheKeyboard_IsHidden()
    {
        TextBox box = new() { Text = "a" };
        box.SetCurrentValue(TextBox.ShowClearButtonProperty, true);
        TextInputs.RevealClearButton(box);
        TextInputs.HideClearButton(box);
        await Assert.That(!box.ShowClearButton).IsTrue();
    }
}
