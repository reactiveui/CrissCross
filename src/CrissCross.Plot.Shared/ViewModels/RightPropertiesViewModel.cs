// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ReactiveList.Reactive.Collections;
#else
using ReactiveList.Collections;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif
using ReactiveUI.SourceGenerators;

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

/// <summary>The view model for the right properties panel, where the user edits the settings of a chart object.</summary>
/// <remarks>The view model lists the available line colors and visibility options, and has a command that applies the
/// changes to the selected chart object.</remarks>
#if !PLOT_MAUI && !PLOT_AVALONIA && !PLOT_WINUI
[System.Runtime.Versioning.SupportedOSPlatform("windows")]
#endif
[System.Diagnostics.DebuggerDisplay("RightPropertiesViewModel: {SaveConfiguration}")]
public partial class RightPropertiesViewModel : ReactiveObject, IRxObject
{
    /// <summary>The chart object that receives saved changes. If <see langword="null"/>, saving does nothing.</summary>
    [Reactive]
    private ChartObjects? _selectedSetting;

    /// <summary>The line width to save. It is always applied.</summary>
    [Reactive]
    private double _lineWidth;

    /// <summary>The line color to save. A <see langword="null"/> or empty value keeps the current color.</summary>
    [Reactive]
    private string? _lineColor;

    /// <summary>The item name to save. A <see langword="null"/> or empty value keeps the current name.</summary>
    [Reactive]
    private string? _itemName;

    /// <summary>The visibility state to save. A <see langword="null"/> or empty value keeps the current state.</summary>
    [Reactive]
    private string? _itemVisibility;

    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>Initializes a new instance of the <see cref="RightPropertiesViewModel"/> class.</summary>
    /// <remarks>The constructor populates the LineColors and Visibilities collections with predefined values
    /// and configures the SaveConfiguration command to apply changes to the selected setting. This ensures that the
    /// view model is ready for use immediately after instantiation.</remarks>
    public RightPropertiesViewModel()
    {
        LineColors =
        [
            System.Drawing.Color.Blue.Name,
            System.Drawing.Color.Red.Name,
            System.Drawing.Color.Orange.Name,
            System.Drawing.Color.Yellow.Name,
            System.Drawing.Color.Green.Name,
            System.Drawing.Color.Brown.Name,
            System.Drawing.Color.Violet.Name,
            System.Drawing.Color.Pink.Name,
            System.Drawing.Color.Gray.Name,
        ];

        Visibilities = ["Visible", "Invisible"];

        SaveConfiguration = ReactiveCommand.Create(() =>
        {
            if (SelectedSetting is null)
            {
                return;
            }

            ApplyIfSpecified(ItemName, value => SelectedSetting.ItemName = value);

            SelectedSetting.LineWidth = LineWidth;

            ApplyIfSpecified(LineColor, value => SelectedSetting.Color = value);
            ApplyIfSpecified(ItemVisibility, value => SelectedSetting.Visibility = value);
        });
        Disposables.Add(SaveConfiguration);
    }

    /// <summary>Gets the command that saves the current configuration settings.</summary>
    /// <remarks>This command copies the edited name, line width, color and visibility to the selected chart object.
    /// It does not write them to storage. Typically used in UI scenarios to trigger saving from a button or menu item.</remarks>
    public ReactiveCommand<Unit, Unit> SaveConfiguration { get; }

#if PLOT_AVALONIA || PLOT_MAUI || PLOT_WINUI
    /// <summary>Gets the color names that the user can choose for a line.</summary>
    /// <remarks>The list starts with nine system color names: Blue, Red, Orange, Yellow, Green, Brown, Violet, Pink and Gray.
    /// Modify the collection to change the choices.</remarks>
    public ReactiveList<string> LineColors { get; }

    /// <summary>Gets the visibility states that the user can choose for a chart object.</summary>
    /// <remarks>The list starts with <c>Visible</c> and <c>Invisible</c>. The collection is observable; changes
    /// to the collection will automatically propagate to any listeners.</remarks>
    public ReactiveList<string> Visibilities { get; }
#else
    /// <summary>Gets or sets the color names that a user can choose for a line.</summary>
    /// <remarks>The list starts with Blue, Red, Orange, Yellow, Green, Brown, Violet, Pink and Gray.
    /// Change the list to offer other colors.</remarks>
    public ReactiveList<string> LineColors { get; set; }

    /// <summary>Gets or sets the visibility options that a user can choose for a chart item.</summary>
    /// <remarks>The list starts with "Visible" and "Invisible". The collection is observable, so listeners are told when its items change.</remarks>
    public ReactiveList<string> Visibilities { get; set; }
#endif

    /// <inheritdoc/>
    public string? Name => RxObjectOperations.GetName(this);

    /// <inheritdoc/>
    public string? DisplayName
    {
        get => _state.DisplayName;
        set => RxObjectOperations.SetDisplayName(this, ref _state, value);
    }

    /// <summary>Gets a value indicating whether this instance has been disposed.</summary>
    public bool IsDisposed => RxObjectOperations.IsDisposed(in _state);

    /// <summary>Gets the subscriptions that are disposed with this instance.</summary>
    protected CompositeDisposable Disposables => _state.Disposables;

    /// <inheritdoc/>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public virtual void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Loads the settings of a chart object into the editor and makes it the object that saving changes.</summary>
    /// <param name="editor">The view model of the properties panel.</param>
    /// <param name="settings">The settings to edit.</param>
    internal static void ShowSettings(RightPropertiesViewModel editor, ChartObjects settings)
    {
        editor.ItemName = settings.ItemName;
        editor.LineWidth = settings.LineWidth;
        editor.LineColor = settings.Color;
        editor.ItemVisibility = settings.Visibility;
        editor.SelectedSetting = settings;
    }

    /// <summary>Releases the resources held by this instance.</summary>
    /// <param name="disposing"><see langword="true"/> to release managed resources.</param>
    protected virtual void Dispose(bool disposing) => RxObjectOperations.Dispose(in _state, disposing);

    /// <summary>Applies a text value when it has content.</summary>
    /// <param name="value">The text value.</param>
    /// <param name="apply">The update action.</param>
    private static void ApplyIfSpecified(string? value, Action<string> apply)
    {
        if (value is not { Length: > 0 })
        {
            return;
        }

        apply(value);
    }
}
