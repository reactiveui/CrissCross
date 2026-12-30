// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Animations;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Animations;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;

namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
using System.Windows.Controls;
using static ReactiveUI.Reactive.TransitioningContentControl;

namespace CrissCross.Reactive.WPF.UI.Controls;
#else
using System.Windows.Controls;
using static ReactiveUI.TransitioningContentControl;

namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationUserControl
{
    /// <summary>Property for <see cref="NavigateBackIsEnabled"/>.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationUserControl),
        NavigationUserControls.NavigateBackIsEnabledMetadata());

    /// <summary>Initializes a new instance of the <see cref="NavigationUserControl"/> class.</summary>
    public NavigationUserControl() => Loaded += NavigationUserControls.OnLoaded;

    /// <summary>Gets the stream that reports whether the host can navigate back. Read this property after the control loads.</summary>
    public IObservable<bool?> CanNavigateBack => NavigationFrame.CanNavigateBackObservable;

    /// <summary>Gets or sets the host's back navigation setting. The default is true.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the host created when the control loads.</summary>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }
#if CRISSCROSS_WINUI

    /// <inheritdoc/>
    ViewModelRoutedViewHost? INavigationUserControlHost.NavigationFrame
    {
        get => NavigationFrame;
        set => NavigationFrame = value!;
    }
#endif

    /// <summary>Gets or sets the transition used when switching views. The default is a fade.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }
}
