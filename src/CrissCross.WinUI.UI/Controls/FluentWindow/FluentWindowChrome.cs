// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Shows the content of a <see cref="FluentWindow"/>. Style this type to change how these windows look.</summary>
[DebuggerDisplay("FluentWindowChrome: {Title}")]
public partial class FluentWindowChrome : ContentControl, IWindowChrome
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(FluentWindowChrome),
        new(string.Empty));

    /// <summary>Initializes a new instance of the <see cref="FluentWindowChrome"/> class.</summary>
    public FluentWindowChrome() => DefaultStyleKey = DerivedControlTypes.StyleKey(this, typeof(FluentWindowChrome));

    /// <inheritdoc/>
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <inheritdoc/>
    ContentControl IWindowChrome.Element => this;
}
