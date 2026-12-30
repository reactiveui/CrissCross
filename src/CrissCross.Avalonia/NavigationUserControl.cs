// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a user control.</summary>
/// <remarks>
/// The control creates a <see cref="ViewModelRoutedViewHost"/>, called the navigation frame, when it finishes initialization.
/// The frame appears in the template content presenter named <c>PART_ContentPresenter</c> if that presenter has no content.
/// A host name identifies the frame for navigation. It comes from the control name, or is generated when the control has no name.
/// </remarks>
/// <seealso cref="UserControl" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
/// <seealso cref="IActivatableView" />
[System.Diagnostics.DebuggerDisplay("NavigationUserControl: {CanNavigateBack}")]
public class NavigationUserControl : UserControl, INavigationHostControl, IActivatableView
{
    /// <summary>Identifies the XAML-addressable view-model property shared by all navigation control types.</summary>
    public static readonly StyledProperty<object?> ViewModelProperty =
        AvaloniaProperty.Register<NavigationUserControl, object?>(nameof(ViewModel));

    /// <summary>Identifies the <see cref="NavigateBackIsEnabled"/> styled property. The default is <see langword="true"/>.</summary>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty = AvaloniaProperty.Register<
        NavigationUserControl,
        bool?
    >(nameof(NavigateBackIsEnabled), defaultValue: true);

    /// <summary>Identifies the <see cref="NavigationFrame"/> styled property.</summary>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty = AvaloniaProperty.Register<
        NavigationUserControl,
        ViewModelRoutedViewHost?
    >(nameof(NavigationFrame));

    /// <summary>The navigation host name, which is <see langword="null"/> before it is resolved.</summary>
    private NavigationHostNameState _state;

    /// <summary>Gets a stream that reports whether the navigation frame can go back.</summary>
    /// <value>
    /// The stream from the navigation frame, or <see langword="null"/> before the frame is created.
    /// </value>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    /// <value>
    ///   <c>true</c> if back navigation is enabled; otherwise, <c>false</c> or <see langword="null"/>. The default is <c>true</c>.
    /// </value>
    /// <remarks>The navigation frame copies this value when it is created. Changing this property does not update an existing frame.</remarks>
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

    /// <summary>Gets the navigation frame, which is the host that shows the routed views.</summary>
    /// <value>
    /// The navigation frame, or <see langword="null"/> before the control finishes initialization.
    /// </value>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => _state.Name ?? Name;

    /// <inheritdoc/>
    string? IUseNavigation.Name => _state.Name ?? Name;

    /// <inheritdoc/>
    string? INavigationHostControl.Name => _state.Name ?? Name;

    /// <summary>Creates the navigation frame when the control finishes initialization, and registers it as the main navigation host.</summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();
        NavigationFrame = NavigationHosting.CreateFrame(this, ref _state, nameof(NavigationUserControl), NavigateBackIsEnabled);
    }

    /// <inheritdoc/>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property != NavigationFrameProperty || NavigationFrame is not { } created)
        {
            return;
        }

        NavigationHosting.Register(this, created, ref _state, nameof(NavigationUserControl));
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
}
