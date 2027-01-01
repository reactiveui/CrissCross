// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>HexColorTextBox</c>.</summary>
public sealed class HexColorTextBoxPropertyTests
{
    /// <summary>Verifies the text is written again, with or without the alpha digits, when the setting changes.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAlpha_RewritesTheText()
    {
        var box = new HexColorTextBox { SelectedColor = System.Windows.Media.Colors.Red };
        var text = (System.Windows.Controls.TextBox)box.FindName("textbox");
        box.UpdateLayout();
        var withAlpha = text.Text.Length;
        box.ShowAlpha = false;
        box.UpdateLayout();
        var withoutAlpha = text.Text.Length;
        box.ShowAlpha = true;
        box.UpdateLayout();
        await Assert.That(withAlpha > withoutAlpha && text.Text.Length == withAlpha).IsTrue();
    }

    /// <summary>Verifies the handler of the alpha setting writes the text of any color again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorToHexConverter_OnShowAlphaChange_WritesTheSelectedColorAgain()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var box = new HexColorTextBox();
            var text = (System.Windows.Controls.TextBox)box.FindName("textbox");
            Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(
                (red, green, blue) =>
                {
                    box.SelectedColor = System.Windows.Media.Color.FromRgb(red, green, blue);
                    box.UpdateLayout();
                    var written = text.Text;
                    text.SetCurrentValue(System.Windows.Controls.TextBox.TextProperty, "stale");
                    ExposedShowAlphaChange(box, box, EventArgs.Empty);
                    return text.Text == written;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Calls the protected handler of the alpha setting; a subclass in this assembly cannot load the XAML.</summary>
    /// <param name="box">The box.</param>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The event.</param>
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "ColorToHexConverter_OnShowAlphaChange")]
    private static extern void ExposedShowAlphaChange(HexColorTextBox box, object sender, EventArgs e);
}
