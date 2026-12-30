// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Grid = System.Windows.Controls.Grid;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>MarginSetter</c>.</summary>
public sealed partial class MarginSetterPropertyTests
{
    /// <summary>A margin set on something that is not a panel changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetMargin_OnWhatIsNotAPanel_ChangesNothing()
    {
        const double Side = 4D;
        var border = new System.Windows.Controls.Border();
        MarginSetter.SetMargin(border, new(Side));
        await Assert.That(border.Margin == default).IsTrue();
    }

    /// <summary>A margin reaches the children when the panel loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_GivesTheChildrenTheMargin()
    {
        const double Side = 4D;
        var child = new Border();
        var panel = new Grid();
        _ = panel.Children.Add(child);
        MarginSetter.SetMargin(panel, new(Side));
        MarginSetter.SetMargin(child, new(Side));
        panel.RaiseEvent(new(FrameworkElement.LoadedEvent));
        await Assert.That(child.Margin == new Thickness(Side)).IsTrue();
    }
}
