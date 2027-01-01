// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;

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

/// <summary>
/// A user control that holds a navigation frame. The frame is the area that shows the view for the current view model.
/// Content you give the control is moved into the frame.
/// </summary>
/// <seealso cref="UserControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[DebuggerDisplay("{DebuggerDisplay,nq}")]
public class NavigationUserControl : UserControl, ISetNavigation, IUseNavigation, IActivatableView, IDisposable, INavigationFrameOwner
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation control types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty =
        AvaloniaProperty.Register<NavigationUserControl, object?>(nameof(ViewModel));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        NavigationUserControl,
        bool?
    >(nameof(NavigateBackIsEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<CoreViewModelRoutedViewHost?> NavigationFrameProperty =
        AvaloniaProperty.Register<NavigationUserControl, CoreViewModelRoutedViewHost?>(nameof(NavigationFrame));

    /// <summary>The host name and whether the control is changing its own content.</summary>
    private NavigationUserControlState _state;

    /// <summary>Set to 1 once the control has been disposed; otherwise, 0.</summary>
    private int _disposedValue;

    /// <summary>Initializes static members of the <see cref="NavigationUserControl"/> class. It configures and registers each new navigation frame.</summary>
    static NavigationUserControl() =>
        _ = NavigationFrameProperty.Changed.Subscribe(
            static (e) =>
            {
                if (e.Sender is not INavigationFrameOwner owner || e.NewValue.Value is not CoreViewModelRoutedViewHost host)
                {
                    return;
                }

                owner.ConfigureNavigationHost(host);
            });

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

    /// <summary>Gets or sets the view model exposed to XAML and strongly typed navigation controls.</summary>
    public object? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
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

    /// <summary>Gets a debugger-friendly textual representation of this instance.</summary>
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    internal string DebuggerDisplay => Describe(ToString(), GetType());

    /// <summary>Disposes the composed navigation frame and unregisters its navigation host aliases.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Gets what the debugger shows for a control.</summary>
    /// <param name="text">The control's own text.</param>
    /// <param name="type">The type of the control.</param>
    /// <returns>The text, or the type name when there is none.</returns>
    internal static string Describe(string? text, Type type) => text ?? type.Name;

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
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == NavigateBackIsEnabledProperty && NavigationFrame is { } host)
        {
            host.NavigateBackIsEnabled = NavigateBackIsEnabled;
            return;
        }

        if (change.Property != ContentProperty)
        {
            return;
        }

        NavigationUserControlOperations.HandleContentChanged(this, NavigationFrame, ref _state, change.NewValue);
    }

    /// <summary>Removes and disposes the navigation frame. Only the first call has any effect.</summary>
    /// <param name="disposing">True to dispose managed resources; false to only mark the control as disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!NavigationUserControlOperations.BeginDispose(ref _disposedValue, disposing))
        {
            return;
        }

        var frame = NavigationFrame;
        NavigationFrame = null;
        NavigationUserControlOperations.Release(this, frame);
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
