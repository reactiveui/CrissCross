// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>Button</c>.</summary>
public sealed class ButtonPropertyTests
{
    /// <summary>Verifies each appearance paints the button with its own brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_PaintsTheButton() =>
        await Assert.That(TemplateProbe.Shown(
            new Button(),
            static button =>
            {
                foreach (var appearance in Enum.GetValues<ControlAppearance>())
                {
                    button.Appearance = appearance;
                    var expected = appearance switch
                    {
                        ControlAppearance.Primary => "AccentButtonBackground",
                        ControlAppearance.Secondary => "ButtonBackground",
                        ControlAppearance.Info => "PaletteLightBlueColor",
                        ControlAppearance.Caution => "PaletteOrangeColor",
                        ControlAppearance.Danger => "PaletteRedColor",
                        ControlAppearance.Success => "PaletteGreenColor",
                        ControlAppearance.Dark => "ControlStrongFillColorDark",
                        ControlAppearance.Light => "ControlStrongFillColorLight",
                        _ => null,
                    };
                    var right = expected is null
                        ? button.Background is System.Windows.Media.SolidColorBrush { Color.A: 0 }
                        : TemplateProbe.Paints(button, button.Background, expected);
                    if (!right)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
