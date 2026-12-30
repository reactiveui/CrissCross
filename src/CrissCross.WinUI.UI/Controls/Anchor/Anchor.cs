// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A link that looks like a normal button.</summary>
[DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
[Microsoft.UI.Xaml.Data.Bindable]
public partial class Anchor : Microsoft.UI.Xaml.Controls.Button
{
    /// <summary>Property for <see cref="NavigateUri"/>.</summary>
    public static readonly DependencyProperty NavigateUriProperty = DependencyProperty.Register(
        nameof(NavigateUri),
        typeof(string),
        typeof(Anchor),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="Anchor"/> class.</summary>
    public Anchor()
    {
        DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(Anchor));
        Click += (_, _) => OnClick();
    }

    /// <summary>Gets or sets the address the link opens.</summary>
    public string NavigateUri
    {
        get => (GetValue(NavigateUriProperty) as string) ?? string.Empty;
        set => SetValue(NavigateUriProperty, value);
    }

    /// <summary>Opens the address.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    protected virtual void OnClick() => HyperlinkNavigation.Open(NavigateUri);
}
