// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !PLOT_MAUI
using System.Diagnostics;
#if REACTIVE_SHIM
using ReactiveUI.Binding.Reactive.Observables;
#else
using ReactiveUI.Binding.Observables;
#endif
#if !REACTIVE_SHIM
using ReactiveUI;
#endif

#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

#if PLOT_AVALONIA && REACTIVELIST_REACTIVE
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

/// <content>What a desktop live chart does that is the same in every UI framework: it follows its view model, locks
/// and unlocks the plot, and shows the values under the pointer.</content>
public partial class LiveChart
{
    /// <summary>The subscriptions that last as long as the chart.</summary>
    private readonly CompositeDisposable _dd = [];

    /// <summary>The connection to the reactive plot sources, while there is one.</summary>
    private IReactivePlotConnection? _reactivePlotConnection;

    /// <summary>The subscription that shows and hides the crosshairs.</summary>
    private IDisposable? _crosshairDisposable;

    /// <summary>Whether the plot follows its data and ignores pan and zoom.</summary>
    private bool _locked;

    /// <summary>Gets or sets a value indicating whether the chart has yet to be set up.</summary>
    public bool First { get; set; } = true;

    /// <summary>Gives the chart its view model, locks the plot to its data and starts to follow the view model.</summary>
    /// <param name="viewModel">The view model, which already holds the plot control.</param>
    private void AttachViewModel(LiveChartViewModel viewModel)
    {
        First = false;
        viewModel.UseFixedNumberOfPoints = UseFixedNumberOfPoints;
        viewModel.NumberPointsPlotted = NumberPointsPlotted;
        ViewModel = viewModel;
        DataContext = viewModel;
        ControlMenu = viewModel.ControlMenu;
        _ = viewModel
            .ThrownExceptions.Subscribe(static ex => Debug.WriteLine($"Exception in LiveChart: {ex.Message}"))
            .DisposeWith(_dd);
        viewModel.PlotView!.Plot.Axes.ContinuousAutoscaleAction = LiveChartViewModel.AutoScaleAll();
        LockPlot(true);
        _ = this.WhenActivated(ElementBinding1);
    }

    /// <summary>Locks or unlocks the plot, and draws it again.</summary>
    /// <param name="locked">Whether the plot follows its data and ignores pan and zoom.</param>
    private void LockPlot(bool locked)
    {
        SetPlotLocked(locked);
        ViewModel!.PlotView!.Refresh();
    }

    /// <summary>Locks or unlocks the plot.</summary>
    /// <param name="locked">Whether the plot follows its data and ignores pan and zoom.</param>
    private void SetPlotLocked(bool locked)
    {
        if (_locked == locked)
        {
            return;
        }

        var plot = ViewModel!.PlotView!;
        plot.Plot.Axes.ContinuouslyAutoscale = locked;
        if (locked)
        {
            plot.UserInputProcessor.Disable();
        }
        else
        {
            plot.UserInputProcessor.Enable();
        }

        _locked = locked;
    }

    /// <summary>Sets whether the plot follows its data.</summary>
    /// <param name="following">Whether the plot follows its data.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void SetFollowing(bool following) => LockPlot(following);

    /// <summary>Follows the view model while the chart is active, and lets go of the reactive plot sources afterwards.</summary>
    /// <param name="d">The subscriptions that end when the chart stops being active.</param>
    private void ElementBinding1(ActivationDisposable d)
    {
        _ = new ActionDisposable(DisposeReactivePlotConnection).DisposeWith(d);
        BindRightProperties(d);
        BindChartMetadata(d);
    }

    /// <summary>Shows the series editor when the view model asks for it, and gives it the series that was chosen.</summary>
    /// <param name="disposables">The subscriptions that end when the chart stops being active.</param>
    private void BindRightProperties(ActivationDisposable disposables)
    {
        var viewModel = ViewModel!;
        Follow(
            nameof(LiveChartViewModel.RightPropertyVisibility),
            static source => ((LiveChartViewModel)source).RightPropertyVisibility,
            _ => ShowRightPropertiesPanel(viewModel),
            disposables);

        _ = this.WhenAnyValue(static x => x.ViewModel!.SelectedSetting)
            .Where(static settings => settings is not null)
            .Select(static settings => settings!)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(settings => RightPropertiesViewModel.ShowSettings(RightPropertiesPanel.ViewModel!, settings))
            .DisposeWith(disposables);
    }

    /// <summary>Shows the title, the legend position and the point limit of the view model on the chart.</summary>
    /// <param name="disposables">The subscriptions that end when the chart stops being active.</param>
    private void BindChartMetadata(ActivationDisposable disposables)
    {
        var viewModel = ViewModel!;
        Follow(nameof(LiveChartViewModel.Title), static source => ((LiveChartViewModel)source).Title, ShowTitle, disposables);
        Follow(
            nameof(LiveChartViewModel.LegendPosition),
            static source => ((LiveChartViewModel)source).LegendPosition,
            position => ShowSeriesSelector(position == LegendPosition.Top, position == LegendPosition.Right),
            disposables);

        // An update that waited its turn must not undo a newer one, so each applies what the view model holds now.
        Follow(
            nameof(LiveChartViewModel.UseFixedNumberOfPoints),
            static source => ((LiveChartViewModel)source).UseFixedNumberOfPoints,
            _ => TakePointLimit(viewModel),
            disposables);
        Follow(
            nameof(LiveChartViewModel.NumberPointsPlotted),
            static source => ((LiveChartViewModel)source).NumberPointsPlotted,
            _ => TakePointLimit(viewModel),
            disposables);
    }

    /// <summary>Applies a property of the view model to the chart, now and on the UI thread each time it changes.</summary>
    /// <typeparam name="T">The type of the property.</typeparam>
    /// <param name="property">The name of the property.</param>
    /// <param name="read">Reads the property from the view model.</param>
    /// <param name="apply">Applies the value to the chart.</param>
    /// <param name="disposables">The subscriptions that end when the chart stops being active.</param>
    private void Follow<T>(string property, Func<object, T> read, Action<T> apply, ActivationDisposable disposables) =>
        _ = new PropertyObservable<T>(ViewModel!, property, read, true)
            .ObserveOn(RxSchedulers.MainThreadScheduler)
            .Subscribe(apply)
            .DisposeWith(disposables);

    /// <summary>Opens the editor of a series, or closes it when the series is the one already being edited.</summary>
    /// <param name="setting">The settings of the series.</param>
    private void ToggleSelectedSetting(ChartObjects setting)
    {
        var isShown = ViewModel!.SelectedSetting == setting;
        ViewModel.SelectedSetting = isShown ? null : setting;
        SetRightPropertiesShown(!isShown);
    }

    /// <summary>Turns the values under the pointer on or off.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void ExecuteMarkerOnOff() => SetPointerValues(!ViewModel!.CrossHairEnabled);

    /// <summary>Shows or hides the values under the pointer for every signal series.</summary>
    /// <param name="enabled">Whether the values are shown.</param>
    private void SetPointerValues(bool enabled)
    {
        ViewModel!.CrossHairEnabled = enabled;
        ChartPointerRules.SynchronizePointerValues(ViewModel.SeriesSettings, ViewModel.PlotLinesCollectionUI, enabled);
        ViewModel.PlotView!.Refresh();
    }

    /// <summary>Replaces the Y axes of the chart, once the names and the colors of the axes are both set.</summary>
    private void YAxisSetup()
    {
        if (ViewModel is null || !YAxisName.IsComplete)
        {
            return;
        }

        ViewModel.YAxesSetup(YAxisName);
    }
}
#endif
