// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a window.</summary>
/// <remarks>
/// The window creates a <see cref="ViewModelRoutedViewHost"/>, called the navigation frame, when it finishes initialization.
/// The frame appears in the template content presenter named <c>PART_ContentPresenter</c> if that presenter has no content.
/// The window disposes the frame when the window closes.
/// </remarks>
/// <seealso cref="TemplatedControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationWindow: {CanNavigateBack}")]
public class NavigationWindow : Window, INavigationHostWindow, IActivatableView
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation window types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty =
        AvaloniaProperty.Register<NavigationWindow, object?>(nameof(ViewModel));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        NavigationWindow,
        bool?
    >(nameof(NavigateBackIsEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty = AvaloniaProperty.Register<
        NavigationWindow,
        ViewModelRoutedViewHost?
    >(nameof(NavigationFrame));

    /// <summary>The navigation host name and whether it was generated.</summary>
    private NavigationHostNameState _state;

    /// <summary>Gets a stream that reports whether the navigation frame can go back.</summary>
    /// <value>
    /// The stream from the navigation frame, or <see langword="null"/> before the frame is created.
    /// </value>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>Gets or sets the stable routed navigation host name. A host name identifies the navigation frame for navigation.</summary>
    /// <remarks>
    /// The getter returns the window name when no host name is stored. Setting a blank value clears the stored name.
    /// If the frame exists, the setter configures and registers it again under the resolved name.
    /// After the window closes, the setter only stores the name.
    /// </remarks>
    public string? HostName
    {
        get
        {
            UseWindowName();
            return _state.Name ?? Name;
        }

        set
        {
            _state = _state with { Name = string.IsNullOrWhiteSpace(value) ? null : value, IsGenerated = false };

            // Closing disposes the frame, and a disposed frame cannot be set up again.
            if (NavigationFrame is not { IsDisposed: false } host)
            {
                return;
            }

            NavigationHosting.Register(this, host, ref _state, nameof(NavigationWindow));
        }
    }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    /// <value>
    ///   <c>true</c> if back navigation is enabled; otherwise, <c>false</c> or <see langword="null"/>. The default is <c>true</c>.
    /// </value>
    /// <remarks>The navigation frame follows this value.</remarks>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets or sets the view model exposed to XAML and strongly typed navigation windows.</summary>
    public object? ViewModel
    {
        get => GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <summary>Gets the navigation frame, which is the host that shows the routed views.</summary>
    /// <value>
    /// The navigation frame, or <see langword="null"/> before the window finishes initialization.
    /// </value>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <inheritdoc/>
    string? INavigationHostControl.Name => HostName;

    /// <summary>Creates the navigation frame when the window finishes initialization, and registers it as the main navigation host.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        NavigationFrame = NavigationHosting.CreateFrame(this, ref _state, nameof(NavigationWindow), NavigateBackIsEnabled);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        NavigationHosting.ApplyWindowChange(this, change, ref _state);
    }

    /// <inheritdoc/>
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        UseWindowName();
    }

    /// <summary>Puts the navigation frame into the empty <c>PART_ContentPresenter</c> presenter, then registers the presenter.</summary>
    /// <param name="presenter">The content presenter to register.</param>
    /// <returns><c>false</c> if <paramref name="presenter"/> is <see langword="null"/>; otherwise, the result of the base registration.</returns>
    protected override bool RegisterContentPresenter(ContentPresenter presenter)
    {
        if (presenter is null)
        {
            return false;
        }

        NavigationHosting.Present(presenter, NavigationFrame);
        return base.RegisterContentPresenter(presenter);
    }

    /// <inheritdoc/>
    protected override void OnClosed(EventArgs e)
    {
        NavigationFrame?.Dispose();
        base.OnClosed(e);
    }

    /// <summary>Replaces a generated host name with the window name, once the window has one.</summary>
    /// <remarks>Avalonia does not report a change of <see cref="StyledElement.Name"/>, so this runs when the name is needed.</remarks>
    private void UseWindowName()
    {
        if (!_state.IsGenerated || string.IsNullOrWhiteSpace(Name))
        {
            return;
        }

        HostName = Name;
    }
}
