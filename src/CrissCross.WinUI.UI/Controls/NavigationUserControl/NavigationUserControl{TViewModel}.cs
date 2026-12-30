// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Hosts a navigation region and binds a view model that ReactiveUI activation creates.</summary>
/// <typeparam name="TViewModel">The view model type.</typeparam>
[DebuggerDisplay("NavigationUserControl: {ViewModel}")]
public partial class NavigationUserControl<TViewModel> : UserControl, INavigationUserControlHost, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Property for <see cref="NavigationFrame"/>.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(NavigationUserControl<TViewModel>),
        new(null));

    /// <summary>Property for <see cref="Transition"/>.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationUserControl<TViewModel>),
        new(TransitionType.Fade));

    /// <summary>Property for <see cref="NavigateBackIsEnabled"/>.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationUserControl<TViewModel>),
        NavigationUserControls.NavigateBackIsEnabledMetadata());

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

    /// <summary>Gets or sets the transition used when switching views. The default is a fade.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <inheritdoc/>
    ViewModelRoutedViewHost? INavigationUserControlHost.NavigationFrame
    {
        get => NavigationFrame;
        set => NavigationFrame = value!;
    }
}
