// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;
using Microsoft.UI.Xaml.Input;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using CrissCross.Reactive.WPF.UI.Extensions;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Runtime.CompilerServices;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using CrissCross.WPF.UI.Extensions;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class TitleBarButton
{
    /// <summary>The values that change while the instance is in use.</summary>
    private TitleBarButtonState _state;

    /// <summary>Gets or sets the type of the button.</summary>
    /// <value>
    /// The type of the button.
    /// </value>
    public TitleBarButtonType ButtonType
    {
        get => (TitleBarButtonType)GetValue(ButtonTypeProperty);
        set => SetValue(ButtonTypeProperty, value);
    }

    /// <summary>Gets or sets the buttons foreground.</summary>
    /// <value>
    /// The buttons foreground.
    /// </value>
    public Brush? ButtonsForeground
    {
        get => (Brush?)GetValue(ButtonsForegroundProperty);
        set => SetValue(ButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets foreground of the navigation buttons while mouse over.</summary>
    public Brush? MouseOverButtonsForeground
    {
        get => (Brush?)GetValue(MouseOverButtonsForegroundProperty);
        set => SetValue(MouseOverButtonsForegroundProperty, value);
    }

    /// <summary>Gets or sets the render buttons foreground.</summary>
    /// <value>
    /// The render buttons foreground.
    /// </value>
    public Brush? RenderButtonsForeground
    {
        get => (Brush?)GetValue(RenderButtonsForegroundProperty);
        set => SetValue(RenderButtonsForegroundProperty, value);
    }

    /// <summary>Gets a value indicating whether this instance is hovered.</summary>
    /// <value>
    ///   <c>true</c> if this instance is hovered; otherwise, <c>false</c>.
    /// </value>
    public bool IsHovered
    {
        get => _state.IsHovered;
        private set => _state = _state with { IsHovered = value };
    }

    /// <summary>Chooses the brush the picture is drawn with.</summary>
    /// <param name="isHovered">Whether the pointer is over the button.</param>
    /// <param name="hover">The brush for a hovered button, or null for none.</param>
    /// <param name="normal">The brush for any other button.</param>
    /// <returns>The hover brush of a hovered button that has one, otherwise the normal brush.</returns>
    internal static Brush? ForegroundFor(bool isHovered, Brush? hover, Brush? normal) =>
        isHovered && hover is not null ? hover : normal;
}
