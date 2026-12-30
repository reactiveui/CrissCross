// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Primitives.ButtonBase;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The focus and hover indicator of the custom buttons.</summary>
internal static class ButtonHint
{
    /// <summary>The name of the indicator in a button template.</summary>
    private const string PartName = "PART_UserHintBorder";

    /// <summary>Gives a button a template holding only the indicator.</summary>
    /// <param name="button">The button.</param>
    /// <returns>The indicator.</returns>
    internal static Border Attach(Button button)
    {
        var root = new FrameworkElementFactory(typeof(Border)) { Name = PartName };
        button.Template = new(button.GetType()) { VisualTree = root };
        _ = button.ApplyTemplate();
        return (Border)button.Template.FindName(PartName, button);
    }

    /// <summary>Creates a mouse event.</summary>
    /// <param name="routedEvent">The event.</param>
    /// <returns>The arguments.</returns>
    internal static MouseEventArgs Mouse(RoutedEvent routedEvent) =>
        new(System.Windows.Input.Mouse.PrimaryDevice, 0) { RoutedEvent = routedEvent };
}
