// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Splat;
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
#else
using CrissCross;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A modern window that resolves and activates a view model.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
[DebuggerDisplay("{ToString(),nq}")]
public class ModernWindow<TViewModel> : ModernWindow, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The view model property.</summary>
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        nameof(ViewModel),
        typeof(TViewModel),
        typeof(ModernWindow<TViewModel>),
        new(null));

    /// <summary>Initializes a new instance of the <see cref="ModernWindow{TViewModel}"/> class.</summary>
    public ModernWindow()
    {
        DefaultStyleKey = ModernWindows.StyleKey;
        _ = this.WhenActivated(
            (ActivationDisposable _) => ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new());
    }

    /// <summary>Gets the view model that bindings start from.</summary>
    public TViewModel? BindingRoot => ViewModel;

    /// <summary>Gets or sets the view model.</summary>
    public TViewModel? ViewModel
    {
        get => (TViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    /// <inheritdoc />
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }
}
