// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Windows;
using ReactiveUI;

#if REACTIVE_SHIM
using static ReactiveUI.Reactive.TransitioningContentControl;
#else
using static ReactiveUI.TransitioningContentControl;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF;
#else
namespace CrissCross.WPF;
#endif

/// <summary>Displays views selected through a routed navigation host.</summary>
/// <seealso cref="Window" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {CanNavigateBack}")]
public class NavigationWindow : Window, INavigationHostWindow, IActivatableView
{
    /// <summary>The navigate back is enabled property.</summary>
    public static readonly DependencyProperty NavigateBackIsEnabledProperty = DependencyProperty.Register(
        nameof(NavigateBackIsEnabled),
        typeof(bool?),
        typeof(NavigationWindow),
        new(true));

    /// <summary>The navigation frame property.</summary>
    public static readonly DependencyProperty NavigationFrameProperty = DependencyProperty.Register(
        nameof(NavigationFrame),
        typeof(ViewModelRoutedViewHost),
        typeof(NavigationWindow));

    /// <summary>The transition property.</summary>
    public static readonly DependencyProperty TransitionProperty = DependencyProperty.Register(
        nameof(Transition),
        typeof(TransitionType),
        typeof(NavigationWindow),
        new(TransitionType.Fade));

    /// <summary>Holds the explicit or generated name of the routed navigation host.</summary>
    private NavigationHostNameState _state;

    /// <summary>Initializes a new instance of the <see cref="NavigationWindow"/> class.</summary>
    public NavigationWindow() => DefaultStyleKey = typeof(NavigationWindow);

    /// <summary>Gets an observable that reports whether the route history has a previous view.</summary>
    /// <remarks>Read this property after the template has supplied the navigation host. Without one it reports <c>false</c>.</remarks>
    public IObservable<bool?> CanNavigateBack => NavigationFrame?.CanNavigateBackObservable ?? Observable.Return<bool?>(false);

    /// <summary>Gets or sets the stable name used to route requests to this window's navigation host.</summary>
    /// <remarks>If no name is set, the host uses the window's name or generates one when the template is applied.</remarks>
    public string? HostName
    {
        get => _state.Name ?? Name;
        set
        {
            _state = new(string.IsNullOrWhiteSpace(value) ? null : value, false);
            if (NavigationFrame is null)
            {
                return;
            }

            NavigationWindowHosting.Register(this, NavigationFrame, ref _state);
        }
    }

    /// <summary>Gets or sets a value indicating whether the window permits backward navigation.</summary>
    /// <value>
    /// The desired setting. The default is true.
    /// </value>
    public bool? NavigateBackIsEnabled
    {
        get => (bool?)GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the routed view host supplied by the window template.</summary>
    /// <remarks>This is <see langword="null"/> until a template with a part named NavigationFrame is applied.</remarks>
    public ViewModelRoutedViewHost NavigationFrame
    {
        get => (ViewModelRoutedViewHost)GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <summary>Gets or sets the view transition, which defaults to a fade.</summary>
    public TransitionType Transition
    {
        get => (TransitionType)GetValue(TransitionProperty);
        set => SetValue(TransitionProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <inheritdoc/>
    string? INavigationHostWindow.Name => HostName;

    /// <summary>Finds and registers the routed view host when WPF applies the window template.</summary>
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        // A template may leave out the frame; the window then has nowhere to navigate and carries on.
        if (NavigationWindowHosting.FindFrame(this) is not { } frame)
        {
            return;
        }

        NavigationFrame = frame;
        NavigationWindowHosting.Register(this, frame, ref _state);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }
}
