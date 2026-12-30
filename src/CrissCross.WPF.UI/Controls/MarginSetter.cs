// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Applies a shared margin to the direct children of a WPF panel when it loads.</summary>
public static partial class MarginSetter
{
    /// <summary>The margin property.</summary>
    public static readonly DependencyProperty MarginProperty = DependencyProperty.RegisterAttached(
        "Margin",
        typeof(Thickness),
        typeof(MarginSetter),
        new UIPropertyMetadata(default(Thickness), MarginChangedCallback));

    /// <summary>Registers margin application for the panel's loaded event.</summary>
    /// <param name="sender">The object with the attached property. Objects other than panels are ignored.</param>
    /// <param name="e">The property change data. The load handler reads the margin from the panel.</param>
    public static void MarginChangedCallback(object sender, DependencyPropertyChangedEventArgs e)
    {
        // Make sure this is put on a panel
        if (sender is not Panel panel)
        {
            return;
        }

        panel.Loaded += Panel_Loaded;
    }

    /// <summary>Sets the margin on each direct child that supports WPF layout.</summary>
    /// <param name="sender">The panel that loaded.</param>
    /// <param name="e">The load event data, which the handler does not read.</param>
    private static void Panel_Loaded(object sender, RoutedEventArgs e)
    {
        // Only a panel is given this handler.
        var panel = (Panel)sender;

        // Go over the children and set margin for them:
        foreach (var child in panel.Children)
        {
            if (child is not FrameworkElement fe)
            {
                continue;
            }

            fe.Margin = GetMargin(panel);
        }
    }
}
