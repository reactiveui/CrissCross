// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !REACTIVE_SHIM
using ReactiveUI;
#endif
#if REACTIVE_SHIM
using static ReactiveUI.Binding.Reactive.ReactiveUIBindingExtensions;
#else
using static ReactiveUI.Binding.ReactiveUIBindingExtensions;
#endif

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

/// <summary>Stores editable presentation and retention settings for one attached reactive series.</summary>
[System.Diagnostics.DebuggerDisplay("ReactivePlotSeriesSettings: {Color}")]
public sealed class ReactivePlotSeriesSettings : ReactiveObject, IRxObject, ISeriesAppearance
{
    /// <summary>The disposables and display name behind the <see cref="IRxObject"/> members.</summary>
    private RxObjectState _state = RxObjectOperations.CreateState();

    /// <summary>The last style made from the settings, or <see langword="null"/> before the first one.</summary>
    private ReactivePlotSeriesStyle? _style;

    /// <summary>Initializes a new instance of the <see cref="ReactivePlotSeriesSettings"/> class.</summary>
    /// <param name="key">The stable series identity.</param>
    /// <param name="plotType">The rendered chart type.</param>
    /// <param name="color">The initial series color.</param>
    public ReactivePlotSeriesSettings(PlotSeriesKey key, PlotType plotType, string color)
    {
        ArgumentExceptionHelper.ThrowIfNull(color);
        Key = key;
        SeriesLabel = key.Name;
        PlotType = plotType;
        Color = color;
        LineMode = plotType == PlotType.Points ? PlotLineMode.MarkersOnly : PlotLineMode.LineOnly;
    }

    /// <summary>Gets or sets the series color.</summary>
    public string Color
    {
        get => field;
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            if (!ColorNames.IsColor(value))
            {
                throw new ArgumentException("Enter a named color or hexadecimal color.", nameof(value));
            }

            _ = this.RaiseAndSetIfChanged(ref field, value);
        }
    } = string.Empty;

    /// <summary>Gets or sets the line width.</summary>
    public double LineWidth
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, RequireSize(value));
    } = 2;

    /// <summary>Gets or sets the marker size.</summary>
    public double MarkerSize
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, RequireSize(value));
    } = 5;

    /// <summary>Gets or sets the line and marker mode.</summary>
    public PlotLineMode LineMode
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the area baseline mode.</summary>
    public PlotBaselineMode BaselineMode
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = PlotBaselineMode.Zero;

    /// <summary>Gets or sets the custom area baseline.</summary>
    public double Baseline
    {
        get => field;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Enter a finite number.");
            }

            _ = this.RaiseAndSetIfChanged(ref field, value);
        }
    }

    /// <summary>Gets or sets the legend inclusion.</summary>
    public bool ShowInLegend
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = true;

    /// <summary>Gets or sets the series visibility.</summary>
    public bool IsVisible
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    } = true;

    /// <summary>Gets or sets the pause state.</summary>
    public bool IsPaused
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the optional retained point limit.</summary>
    public int? MaxPoints
    {
        get => field;
        set
        {
            if (value is <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The point limit must be positive or empty.");
            }

            _ = this.RaiseAndSetIfChanged(ref field, value);
        }
    }

    /// <summary>Gets the stable series identity.</summary>
    public PlotSeriesKey Key { get; }

    /// <summary>Gets the logical series name.</summary>
    public string SeriesName => Key.Name;

    /// <summary>Gets or sets the series name displayed in legends and selectors.</summary>
    public string SeriesLabel
    {
        get => field;
        set
        {
            ArgumentExceptionHelper.ThrowIfNull(value);
            _ = this.RaiseAndSetIfChanged(ref field, value);
        }
    } = string.Empty;

    /// <summary>Gets or sets whether nearest-point cursor values are visible.</summary>
    public bool IsCrossHairVisible
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets the rendered chart type.</summary>
    public PlotType PlotType { get; }

    /// <summary>Gets or sets how a fixed-buffer stream advances across the plot.</summary>
    public StreamerViewMode StreamerViewMode
    {
        get => field;
        set => this.RaiseAndSetIfChanged(ref field, value);
    }

    /// <summary>Gets or sets the X-axis interval between streamer samples.</summary>
    public double SamplePeriod
    {
        get => field;
        set
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Enter a finite positive sample interval.");
            }

            _ = this.RaiseAndSetIfChanged(ref field, value);
        }
    } = 1;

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

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public void Dispose() => RxObjectOperations.Dispose(in _state, true);

    /// <inheritdoc/>
    public void WhenNavigatedFrom(IViewModelNavigationEventArgs e)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigatedTo(IViewModelNavigationEventArgs e, CompositeDisposable disposables)
    {
    }

    /// <inheritdoc/>
    public void WhenNavigating(IViewModelNavigatingEventArgs e)
    {
    }

    /// <summary>Gets the effective immutable presentation style.</summary>
    /// <returns>The style of the current settings. The same one is returned until a setting that it holds changes.</returns>
    internal ReactivePlotSeriesStyle CreateStyle()
    {
        if (_style is { } style && IsCurrent(style))
        {
            return style;
        }

        ReactivePlotSeriesStyle created = new()
        {
            Color = Color,
            LineWidth = (float)LineWidth,
            MarkerSize = (float)MarkerSize,
            LineMode = GetShownLineMode(),
            BaselineMode = BaselineMode,
            Baseline = Baseline,
            ShowInLegend = ShowInLegend,
        };
        _style = created;
        return created;
    }

    /// <summary>Initializes settings from a source's first update. A source cannot be asked to correct itself, so
    /// color text that is not a color becomes gray, and a size or baseline that cannot be drawn keeps the current value,
    /// as the settings panels do.</summary>
    /// <param name="update">The source update.</param>
    internal void Initialize(ReactivePlotUpdate update)
    {
        MaxPoints = update.MaxPoints;
        if (update.Style is not { } style)
        {
            return;
        }

        if (style.Color is { } color)
        {
            Color = ColorNames.IsColor(color) ? color : ColorNames.Fallback;
        }

        LineWidth = ChartInputValidation.IsSize(style.LineWidth) ? style.LineWidth : LineWidth;
        MarkerSize = ChartInputValidation.IsSize(style.MarkerSize) ? style.MarkerSize : MarkerSize;
        LineMode = style.LineMode;
        BaselineMode = style.BaselineMode;
        Baseline = double.IsNaN(style.Baseline) || double.IsInfinity(style.Baseline) ? Baseline : style.Baseline;
        ShowInLegend = style.ShowInLegend;
        IsVisible = style.LineMode != PlotLineMode.Hidden;
    }

    /// <summary>Refuses a line width or marker size that cannot be drawn.</summary>
    /// <param name="value">The size.</param>
    /// <returns>The unchanged value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is negative or not finite.</exception>
    private static double RequireSize(double value) =>
        ChartInputValidation.IsSize(value) ? value : throw new ArgumentOutOfRangeException(nameof(value), "Enter a finite non-negative size.");

    /// <summary>Gets the line mode to draw with.</summary>
    /// <returns>The chosen mode, or the hidden mode when the series is not visible.</returns>
    private PlotLineMode GetShownLineMode() => IsVisible ? LineMode : PlotLineMode.Hidden;

    /// <summary>Tells whether a style still holds the current settings.</summary>
    /// <param name="style">The style.</param>
    /// <returns><see langword="true"/> when a new style would be equal to it.</returns>
    private bool IsCurrent(ReactivePlotSeriesStyle style) =>
        style.LineWidth.CompareTo((float)LineWidth) == 0
        && style.MarkerSize.CompareTo((float)MarkerSize) == 0
        && style.LineMode == GetShownLineMode()
        && style.BaselineMode == BaselineMode
        && style.Baseline.CompareTo(Baseline) == 0
        && style.ShowInLegend == ShowInLegend
        && string.Equals(style.Color, Color, StringComparison.Ordinal);
}
