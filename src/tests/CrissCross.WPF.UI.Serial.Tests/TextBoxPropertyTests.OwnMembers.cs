// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using TextBox = CrissCross.Reactive.WPF.UI.Controls.TextBox;
#else
using TextBox = CrissCross.WPF.UI.Controls.TextBox;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Focus handling of <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Losing focus hides the clear button and keeps the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLostFocus_HidesTheClearButton()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String.Sample(
                static text =>
                {
                    ProbedBox box = new() { Text = text };
                    var kept = box.Text;
                    box.Offer();
                    box.Leave();
                    return !box.ShowClearButton && box.Text == kept;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A text box whose focus the test can take away.</summary>
    private sealed class ProbedBox : TextBox
    {
        /// <summary>Shows the clear button.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Offer() => ShowClearButton = true;

        /// <summary>Reports the loss of focus.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Leave() => OnLostFocus(new(LostFocusEvent));
    }
}
