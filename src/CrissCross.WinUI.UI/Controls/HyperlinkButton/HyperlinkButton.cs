// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A button that opens a link.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public partial class HyperlinkButton : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly DependencyProperty NavigateUriProperty = DependencyProperty.Register(
        nameof(NavigateUri),
        typeof(string),
        typeof(HyperlinkButton),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="HyperlinkButton"/> class.</summary>
    public HyperlinkButton()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(HyperlinkButton));
        Click += (_, _) => OnClick();
    }

    /// <summary>Gets or sets the URL (or application shortcut) to open.</summary>
    public string NavigateUri
    {
        get => (GetValue(NavigateUriProperty) as string) ?? string.Empty;
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Opens the link in its default application after the normal click action.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected virtual void OnClick() => HyperlinkNavigation.Open(NavigateUri);
}
