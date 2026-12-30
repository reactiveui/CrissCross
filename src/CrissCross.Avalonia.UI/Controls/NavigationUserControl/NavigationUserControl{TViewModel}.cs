// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
using CoreViewModelRoutedViewHost = CrissCross.Reactive.Avalonia.ViewModelRoutedViewHost;
#else
using CoreViewModelRoutedViewHost = CrissCross.Avalonia.ViewModelRoutedViewHost;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A navigation user control with a strongly typed view model.</summary>
/// <typeparam name="TViewModel">The view model type.</typeparam>
/// <seealso cref="NavigationUserControl" />
/// <seealso cref="IViewFor&lt;TViewModel&gt;" />
[System.Diagnostics.DebuggerDisplay("NavigationUserControl: {BindingRoot}")]
public partial class NavigationUserControl<TViewModel> : UserControl, ISetNavigation, IUseNavigation, IDisposable, INavigationFrameOwner,
    IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation control types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty = NavigationUserControl.ViewModelProperty;

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = NavigationUserControl.NavigateBackIsEnabledProperty;

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<CoreViewModelRoutedViewHost?> NavigationFrameProperty =
        NavigationUserControl.NavigationFrameProperty;

    /// <summary>The host name and whether the control is changing its own content.</summary>
    private NavigationUserControlState _state;

    /// <summary>Set to 1 once the control has been disposed; otherwise, 0.</summary>
    private int _disposedValue;

    /// <summary>Gets an observable that reports whether the frame can navigate back. It is null if there is no navigation frame.</summary>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>
    /// Gets or sets the name used to find this navigation host. If no host name is stored, the control name is returned.
    /// Setting null or blank text clears the stored name.
    /// If a frame exists, the control then uses its name, or a generated name if it has none.
    /// </summary>
    public string? HostName
    {
        get => _state.HostName ?? Name;
        set => NavigationUserControlOperations.SetHostName(this, NavigationFrame, ref _state, value);
    }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled. The default is true. The value is passed to the navigation frame.</summary>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>
    /// Gets the navigation frame that the control creates when it is initialized or attached to the visual tree.
    /// It is null before then and after disposal.
    /// </summary>
    public CoreViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <summary>Gets the binding root view model.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => (TViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    private string DebuggerDisplay => ToString() ?? GetType().Name;

    /// <summary>Disposes the composed navigation frame and unregisters its navigation host aliases.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Runs when the control finishes initialization, and makes sure the navigation frame exists.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        EnsureHost();
    }

    /// <inheritdoc/>
    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        EnsureHost();
        ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();
    }

    /// <summary>Ensures the composed navigation frame exists and owns the visible content.</summary>
    private void EnsureHost()
    {
        if (Volatile.Read(ref _disposedValue) != 0)
        {
            return;
        }

        NavigationFrame ??= NavigationUserControlOperations.CreateHost(this, ref _state, NavigateBackIsEnabled);
        NavigationUserControlOperations.MoveContentIntoHost(this, NavigationFrame, ref _state);
        NavigationUserControlOperations.Configure(this, NavigationFrame, ref _state);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void INavigationFrameOwner.ConfigureNavigationHost(CoreViewModelRoutedViewHost host) =>
        NavigationUserControlOperations.Configure(this, host, ref _state);
}
