// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;

namespace CrissCross.Reactive.WPF.UI;
#else
using System.Windows.Controls;

namespace CrissCross.WPF.UI;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public static partial class MarginSetter
{
    /// <summary>Reads the margin attached to an object.</summary>
    /// <param name="obj">The object to read.</param>
    /// <returns>The attached margins for each side, or zero on every side by default.</returns>
    /// <exception cref="ArgumentNullException">The object is null.</exception>
    public static Thickness GetMargin(DependencyObject obj)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        return (Thickness)obj.GetValue(MarginProperty);
    }

    /// <summary>Sets the attached margin without changing the object's own layout margin.</summary>
    /// <param name="obj">The object to update, normally a panel.</param>
    /// <param name="value">The margins to apply to each child when the panel loads.</param>
    /// <exception cref="ArgumentNullException">The object is null.</exception>
    public static void SetMargin(DependencyObject obj, Thickness value)
    {
        ArgumentExceptionHelper.ThrowIfNull(obj);

        obj.SetValue(MarginProperty, value);
    }
}
