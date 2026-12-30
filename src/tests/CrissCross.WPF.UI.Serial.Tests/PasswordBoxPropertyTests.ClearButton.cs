// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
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

/// <summary>Checks the clear button.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Losing focus hides the clear button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLostFocus_HidesTheClearButton()
    {
        Unfocused box = new() { Password = "secret", ClearButtonEnabled = true };
        box.Show();
        var shown = box.ShowClearButton;
        box.LoseFocus();
        await Assert.That(shown && !box.ShowClearButton).IsTrue();
    }

    /// <summary>A password box whose focus the test can take away.</summary>
    private sealed class Unfocused : PasswordBox
    {
        /// <summary>Shows the clear button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Show() => ShowClearButton = true;

        /// <summary>Raises the loss of focus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void LoseFocus() => OnLostFocus(new(UIElement.LostFocusEvent));
    }
}
