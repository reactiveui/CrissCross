// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using PasswordBox = CrissCross.Reactive.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PasswordBox = CrissCross.WinUI.UI.Controls.PasswordBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PasswordBox</c>.</summary>
public sealed partial class PasswordBoxPropertyTests
{
    /// <summary>Each new password is announced once, the clear button empties it, and the reveal button toggles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPasswordChangedAndPasswordChangedAndOnClearButtonClickAndOnTemplateButtonClick_EditThePassword() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Drawn.Of),
            static (panel, input) =>
            {
                var (password, reveal) = input;
                var box = new PasswordBox();
                _ = ShownSamples.Place(panel, box);
                var announced = 0;
                box.PasswordChanged += (_, _) => announced++;
                box.Password = password;
                box.SelectAll();
                var revealed = box.IsPasswordRevealed;
                Press(box, reveal ? "reveal" : "clear");
                return reveal
                    ? announced == 1 && box.Password == password && box.IsPasswordRevealed != revealed
                    : announced == 1 + 1 && box.Password.Length == 0 && box.IsPasswordRevealed == revealed;
            })).IsTrue();

    /// <summary>A change of the mask character, the reveal mode or the placeholder setting keeps the password.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPasswordCharChangedAndOnPasswordRevealModeChangedAndOnPlaceholderEnabledChanged_KeepThePassword() =>
        await Assert.That(await ShownSamples.Sample(
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Char['!', '/'], Gen.Bool, Drawn.Of),
            static (panel, input) =>
            {
                var (password, mask, flag) = input;
                var box = new PasswordBox { Password = password };
                _ = ShownSamples.Place(panel, box);
                box.PasswordChar = mask;
                if (flag)
                {
                    Press(box, "reveal");
                }

                box.PlaceholderEnabled = flag;
                var native = ShownSamples.Descendant<Microsoft.UI.Xaml.Controls.PasswordBox>(box);
                return box.Password == password && (native is null || (native.PasswordChar == mask.ToString() && native.Password == password));
            })).IsTrue();

    /// <summary>Presses one of the template's buttons, as a click would.</summary>
    /// <param name="box">The box.</param>
    /// <param name="parameter">The button's command parameter.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Press(PasswordBox box, string parameter) =>
        ((System.Windows.Input.ICommand)box.TemplateButtonCommand).Execute(parameter);
}
