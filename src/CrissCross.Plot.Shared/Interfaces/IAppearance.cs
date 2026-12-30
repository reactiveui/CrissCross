// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using CrissCross.Plot;

#if PLOT_MAUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#elif PLOT_MAUI
namespace CrissCross.Maui.Plot;
#elif PLOT_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.Plot;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot;
#elif PLOT_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.Plot;
#elif PLOT_WINUI
namespace CrissCross.WinUI.Plot;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <summary>
/// Defines the contract for configuring and managing the appearance-related properties and commands of a UI element,
/// including color, visibility, state, and subscriptions for interactive features.
/// </summary>
/// <remarks>Implementations of this interface provide access to appearance settings such as color, opacity,
/// visibility, and state, as well as commands and subscription methods for handling UI interactions. This interface is
/// typically used to abstract the appearance logic for controls or visual elements in applications that support dynamic
/// or interactive visualization. Thread safety and specific behavior depend on the implementing class.</remarks>
public interface IAppearance : ISeriesAppearance
{
    /// <summary>Gets or sets the color text.</summary>
    /// <value>
    /// The color text.
    /// </value>
    string? ColorText { get; set; }

    /// <summary>Gets or sets the displayed value.</summary>
    /// <value>
    /// The displayed value.
    /// </value>
    int DisplayedValue { get; set; }

    /// <summary>Gets or sets a value indicating whether this instance is checked.</summary>
    /// <value>
    ///   <c>true</c> if this instance is checked; otherwise, <c>false</c>.
    /// </value>
    bool IsChecked { get; set; }

    /// <summary>Gets or sets the name of the item.</summary>
    /// <value>
    /// The name of the item.
    /// </value>
    string? ItemName { get; set; }

    /// <summary>Gets or sets the opacity CheckBox.</summary>
    /// <value>
    /// The opacity CheckBox.
    /// </value>
    string? OpacityCheckBox { get; set; }

    /// <summary>Gets or sets the is checked command.</summary>
    /// <value>
    /// The is checked command.
    /// </value>
    ReactiveCommand<Unit, Unit>? IsCheckedCmd { get; set; }

    /// <summary>Subscribes to crosshair events, enabling the receiver to respond to crosshair interactions.</summary>
    void CrosshairSubscription();

    /// <summary>Configures appearance-related subscriptions for the specified plottable on the given plot.</summary>
    /// <typeparam name="T">The type of the plottable to configure.</typeparam>
    /// <param name="plot">The plot that owns the plottable.</param>
    /// <param name="plotable">The plottable whose appearance should follow these settings.</param>
    void AppearanceSubsriptions<T>(PlotHost plot, T plotable)
        where T : IHasLine, IHasMarker, IPlottable;
}
