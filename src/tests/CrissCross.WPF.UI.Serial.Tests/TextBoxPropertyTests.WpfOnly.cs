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

/// <summary>Checks the members of <c>TextBox</c>.</summary>
public sealed partial class TextBoxPropertyTests
{
    /// <summary>Verifies the icon placement shows the icon on that side only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IconPlacement_ShowsTheIconOnThatSide() =>
        await Assert.That(TemplateProbe.Shown(
            new TextBox { Icon = new SymbolIcon() },
            static box =>
            {
                foreach (var placement in Enum.GetValues<ElementPlacement>())
                {
                    box.IconPlacement = placement;
                    box.UpdateLayout();
                    var left = TemplateProbe.Part<System.Windows.UIElement>(box, "ControlIconLeft").Visibility;
                    var right = TemplateProbe.Part<System.Windows.UIElement>(box, "ControlIconRight").Visibility;
                    var (shown, hidden) = placement == ElementPlacement.Left ? Drawn.Of(left, right) : Drawn.Of(right, left);
                    if (shown != System.Windows.Visibility.Visible || hidden != System.Windows.Visibility.Collapsed)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
