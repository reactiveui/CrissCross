// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Windows;
using ReactiveUI;
using Splat;

#if REACTIVE_SHIM
using ReactiveUI.Reactive;
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Displays views selected through a routed navigation host, with a typed view model.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <remarks>
/// It behaves as <see cref="NavigationWindow"/> does, and takes its view model from the service locator, or creates
/// one, when it is activated.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {BindingRoot}")]
public class NavigationWindow<TViewModel> : NavigationWindow, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The view model dependency property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(TViewModel),
        typeof(NavigationWindow<TViewModel>),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="NavigationWindow{TViewModel}"/> class.</summary>
    public NavigationWindow()
    {
        DefaultStyleKey = NavigationWindowHosting.HostStyleKey;
        _ = this.WhenActivated(
            (Action<IDisposable> _) => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new());
    }

    /// <summary>Gets the binding root view model.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => (TViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }
}
