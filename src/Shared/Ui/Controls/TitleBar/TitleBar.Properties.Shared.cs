// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using UiIcon = Microsoft.UI.Xaml.Controls.IconElement;
#elif REACTIVELIST_REACTIVE
using UiIcon = CrissCross.Reactive.WPF.UI.Controls.IIconElement;
#else
using UiIcon = CrissCross.WPF.UI.Controls.IIconElement;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The dependency properties that the WPF and WinUI libraries share.</content>
public partial class TitleBar
{
    /// <summary>Property for <see cref="Title"/>.</summary>
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title),
        typeof(string),
        typeof(TitleBar),
        TitleMetadata());

    /// <summary>The title content property.</summary>
    public static readonly DependencyProperty TitleContentProperty = DependencyProperty.Register(
        nameof(TitleContent),
        typeof(object),
        typeof(TitleBar),
        TitleContentMetadata());

    /// <summary>Property for <see cref="ButtonsForeground"/>.</summary>
    public static readonly DependencyProperty ButtonsForegroundProperty = DependencyProperty.Register(
        nameof(ButtonsForeground),
        typeof(Brush),
        typeof(TitleBar),
        ButtonsForegroundMetadata());

    /// <summary>Property for <see cref="ButtonsBackground"/>.</summary>
    public static readonly DependencyProperty ButtonsBackgroundProperty = DependencyProperty.Register(
        nameof(ButtonsBackground),
        typeof(Brush),
        typeof(TitleBar),
        ButtonsBackgroundMetadata());

    /// <summary>Property for <see cref="IsMaximized"/>.</summary>
    public static readonly DependencyProperty IsMaximizedProperty = DependencyProperty.Register(
        nameof(IsMaximized),
        typeof(bool),
        typeof(TitleBar),
        IsMaximizedMetadata());

    /// <summary>Property for <see cref="ShowMaximize"/>.</summary>
    public static readonly DependencyProperty ShowMaximizeProperty = DependencyProperty.Register(
        nameof(ShowMaximize),
        typeof(bool),
        typeof(TitleBar),
        ShowMaximizeMetadata());

    /// <summary>Property for <see cref="ShowMinimize"/>.</summary>
    public static readonly DependencyProperty ShowMinimizeProperty = DependencyProperty.Register(
        nameof(ShowMinimize),
        typeof(bool),
        typeof(TitleBar),
        ShowMinimizeMetadata());

    /// <summary>Property for <see cref="ShowHelp"/>.</summary>
    public static readonly DependencyProperty ShowHelpProperty = DependencyProperty.Register(
        nameof(ShowHelp),
        typeof(bool),
        typeof(TitleBar),
        ShowHelpMetadata());

    /// <summary>Property for <see cref="ShowClose"/>.</summary>
    public static readonly DependencyProperty ShowCloseProperty = DependencyProperty.Register(
        nameof(ShowClose),
        typeof(bool),
        typeof(TitleBar),
        ShowCloseMetadata());

    /// <summary>Property for <see cref="Icon"/>.</summary>
    public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
        nameof(Icon),
        typeof(UiIcon),
        typeof(TitleBar),
        IconMetadata());
}
