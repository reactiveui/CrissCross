// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
#else
using System.Windows;
using System.Windows.Automation;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Chooses the name that a screen reader says for a control with a header.</summary>
internal static class AutomationNames
{
    /// <summary>Gets the first name there is: the control's own, its assigned one, or the header's.</summary>
    /// <param name="own">The name that the automation peer of the framework found.</param>
    /// <param name="owner">The control.</param>
    /// <param name="header">The header of the control, an element or a text.</param>
    /// <returns>The name, or an empty text.</returns>
    internal static string OfHeaderedControl(string? own, DependencyObject owner, object? header)
    {
        var result = own ?? string.Empty;
        if (result.Length == 0)
        {
            result = AutomationProperties.GetName(owner);
        }

        if (result.Length == 0 && header is DependencyObject element)
        {
            result = AutomationProperties.GetName(element);
        }

        return result.Length == 0 && header is string text ? text : result;
    }
}
