// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a window with a typed view model.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <remarks>
/// It behaves as <see cref="NavigationWindow"/> does, and takes its view model from the service locator, or creates
/// one, when it opens.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {BindingRoot}")]
public partial class NavigationWindow<TViewModel> : Window, INavigationHostWindow, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <inheritdoc cref="NavigationWindow.ViewModelProperty"/>
    public static readonly StyledProperty<object?> ViewModelProperty = NavigationWindow.ViewModelProperty;

    /// <inheritdoc cref="NavigationWindow.NavigateBackIsEnabledProperty"/>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = NavigationWindow.NavigateBackIsEnabledProperty;

    /// <inheritdoc cref="NavigationWindow.NavigationFrameProperty"/>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty = NavigationWindow.NavigationFrameProperty;

    /// <summary>The navigation host name and whether it was generated.</summary>
    private NavigationHostNameState _state;

    /// <inheritdoc cref="NavigationWindow.CanNavigateBack"/>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <inheritdoc cref="NavigationWindow.HostName"/>
    public string? HostName
    {
        get
        {
            UseWindowName();
            return _state.Name ?? Name;
        }

        set
        {
            _state = new(string.IsNullOrWhiteSpace(value) ? null : value, false);

            // Closing disposes the frame, and a disposed frame cannot be set up again.
            if (NavigationFrame is not { IsDisposed: false } host)
            {
                return;
            }

            NavigationHosting.Register(this, host, ref _state, nameof(NavigationWindow));
        }
    }

    /// <inheritdoc/>
    protected override void OnOpened(EventArgs e)
    {
        ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();
        base.OnOpened(e);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>Replaces a generated host name with the window name, once the window has one.</summary>
    private void UseWindowName()
    {
        if (!_state.IsGenerated || string.IsNullOrWhiteSpace(Name))
        {
            return;
        }

        HostName = Name;
    }
}
