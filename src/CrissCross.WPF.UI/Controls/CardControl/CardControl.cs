// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Automation.Peers;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.AutomationPeers;
#else
using CrissCross.WPF.UI.AutomationPeers;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Displays a clickable card with a header, content and an optional icon.</summary>
[DebuggerDisplay("{ToString(),nq}")]
public class CardControl : System.Windows.Controls.Primitives.ButtonBase, IIconControl
{
    /// <summary>Property for <see cref="Header"/>.</summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(object),
        typeof(CardControl),
        new(null));

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(IIconElement),
        typeof(CardControl),
        new(null));

    /// <summary>Property for <see cref="CornerRadius"/>.</summary>
    public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register(
        nameof(CornerRadius),
        typeof(CornerRadius),
        typeof(CardControl),
        new(new CornerRadius(0)));

    /// <summary>Gets or sets the header content for the card. The default is no header.</summary>
    [Bindable(true)]
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>Gets or sets the icon shown on the card. The default is no icon.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public IIconElement? Icon
    {
        get => (IIconElement)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>Gets or sets the corner radii in device-independent pixels. The default gives square corners.</summary>
    [Bindable(true)]
    [Category("Appearance")]
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>Creates the accessibility peer for this card.</summary>
    /// <returns>A peer that exposes the card to Windows UI Automation.</returns>
    protected override AutomationPeer OnCreateAutomationPeer() => new CardControlAutomationPeer(this);
}
