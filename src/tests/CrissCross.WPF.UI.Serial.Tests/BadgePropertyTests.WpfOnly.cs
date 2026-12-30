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

/// <summary>Checks the members of <c>Badge</c>.</summary>
public sealed class BadgePropertyTests
{
    /// <summary>Verifies each appearance paints the badge with its own brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Appearance_PaintsTheBadge() =>
        await Assert.That(TemplateProbe.Shown(
            new Badge(),
            static badge =>
            {
                foreach (var appearance in Enum.GetValues<ControlAppearance>())
                {
                    badge.Appearance = appearance;
                    badge.UpdateLayout();
                    var painted = TemplateProbe.Part<System.Windows.Controls.Border>(badge, nameof(System.Windows.Controls.Border)).Background;
                    var expected = appearance switch
                    {
                        ControlAppearance.Primary => "BadgeBackground",
                        ControlAppearance.Secondary => "ControlFillColorDefaultBrush",
                        ControlAppearance.Info => "PaletteLightBlueBrush",
                        ControlAppearance.Caution => "PaletteOrangeBrush",
                        ControlAppearance.Danger => "PaletteRedBrush",
                        ControlAppearance.Success => "PaletteGreenBrush",
                        ControlAppearance.Dark => "ControlStrongFillColorDarkBrush",
                        ControlAppearance.Light => "ControlStrongFillColorLightBrush",
                        _ => null,
                    };
                    var right = expected is null
                        ? painted is System.Windows.Media.SolidColorBrush { Color.A: 0 }
                        : TemplateProbe.Paints(badge, painted, expected);
                    if (!right)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
