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

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationUserControl<TViewModel>
{
    /// <inheritdoc cref="NavigationUserControl.NavigateBackIsEnabled"/>
    public bool? NavigateBackIsEnabled
    {
        get => GetValue(NavigateBackIsEnabledProperty);
        set => SetValue(NavigateBackIsEnabledProperty, value);
    }

    /// <summary>Gets the binding root view model.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <inheritdoc/>
    public TViewModel? ViewModel
    {
        get => (TViewModel?)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc cref="NavigationUserControl.NavigationFrame"/>
    public ViewModelRoutedViewHost? NavigationFrame
    {
        get => GetValue(NavigationFrameProperty);
        private set => SetValue(NavigationFrameProperty, value);
    }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => _state.Name ?? Name;

    /// <inheritdoc/>
    string? IUseNavigation.Name => _state.Name ?? Name;

    /// <inheritdoc/>
    string? INavigationHostControl.Name => _state.Name ?? Name;

    /// <inheritdoc/>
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

    /// <inheritdoc/>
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
