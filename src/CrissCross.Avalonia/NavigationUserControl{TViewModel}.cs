// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>Hosts Avalonia navigation content in a user control with a typed view model.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <remarks>
/// It behaves as <see cref="NavigationUserControl"/> does, and takes its view model from the service locator, or
/// creates one, when it enters a visual tree.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("NavigationUserControl: {BindingRoot}")]
public partial class NavigationUserControl<TViewModel> : UserControl, INavigationHostControl, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <inheritdoc cref="NavigationUserControl.ViewModelProperty"/>
    public static readonly StyledProperty<object?> ViewModelProperty = NavigationUserControl.ViewModelProperty;

    /// <inheritdoc cref="NavigationUserControl.NavigateBackIsEnabledProperty"/>
    public static readonly StyledProperty<bool?> NavigateBackIsEnabledProperty =
        NavigationUserControl.NavigateBackIsEnabledProperty;

    /// <inheritdoc cref="NavigationUserControl.NavigationFrameProperty"/>
    public static readonly StyledProperty<ViewModelRoutedViewHost?> NavigationFrameProperty =
        NavigationUserControl.NavigationFrameProperty;

    /// <summary>The navigation host name, which is <see langword="null"/> before it is resolved.</summary>
    private NavigationHostNameState _state;

    /// <summary>Initializes a new instance of the <see cref="NavigationUserControl{TViewModel}"/> class.</summary>
    public NavigationUserControl() => AttachedToVisualTree += OnAttachedToVisualTree;

    /// <inheritdoc cref="NavigationUserControl.CanNavigateBack"/>
    public IObservable<bool?>? CanNavigateBack => NavigationFrame?.CanNavigateBackObservable;

    /// <summary>Initializes the view model when the control enters a visual tree.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="eventArgs">The visual-tree attachment event arguments.</param>
    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs eventArgs) =>
        ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();
}
