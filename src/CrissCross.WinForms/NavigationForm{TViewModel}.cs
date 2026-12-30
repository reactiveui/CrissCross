// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>Hosts WinForms navigation content in a form with a typed view model.</summary>
/// <typeparam name="TViewModel">The type of the view model.</typeparam>
/// <remarks>
/// It behaves as <see cref="NavigationForm"/> does, and takes its view model from the service locator, or creates
/// one, when it loads.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("NavigationForm: {ViewModel}")]
public partial class NavigationForm<TViewModel> : Form, INavigationHostForm, IViewFor<TViewModel>
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The logical host name and whether it is registered.</summary>
    private FormHostState _state;

    /// <summary>Initializes a new instance of the <see cref="NavigationForm{TViewModel}"/> class.</summary>
    public NavigationForm()
    {
        ApplyDefaults();
        Load += EnsureViewModel;
    }

    /// <inheritdoc/>
    [Category("CrissCross")]
    [Description("The ViewModel.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public TViewModel? ViewModel { get; set; }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TViewModel?)value;
    }

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <summary>Initializes the view model when the form loads.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="eventArgs">The event arguments.</param>
    private void EnsureViewModel(object? sender, EventArgs eventArgs) =>
        ViewModel ??= AppLocator.Current.GetService<TViewModel>() ?? new();

    /// <summary>Gives a new form its size, title and scaling.</summary>
    private void ApplyDefaults()
    {
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = NavigationFormHosting.DefaultClientSize;
        Text = NavigationFormHosting.DefaultTitle;
    }
}
