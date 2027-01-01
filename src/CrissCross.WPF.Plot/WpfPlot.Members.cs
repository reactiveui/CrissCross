// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using SkiaSharp;
using SkiaSharp.Views.Desktop;
using SkiaSharp.Views.WPF;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotModel = CrissCross.Plot.Plot;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Plot;
#else
namespace CrissCross.WPF.Plot;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class WpfPlot
{
    /// <inheritdoc/>
    public PlotModel Plot { get; internal set; }

    /// <inheritdoc/>
    public IMultiplot Multiplot { get; set; }

    /// <inheritdoc/>
    public float DisplayScale { get; set; }

    /// <inheritdoc/>
    public IPlotMenu? Menu
    {
        get
        {
            if (!IsMenuAssigned)
            {
                Menu = new WpfPlotMenu(this);
            }

            return field;
        }

        set
        {
            field = value;
            IsMenuAssigned = true;
        }
    }

    /// <inheritdoc/>
    public Interactivity.UserInputProcessor UserInputProcessor => _state.InputProcessor ?? CreateInputProcessor();

    /// <inheritdoc/>
    FrameworkElement IWpfPlot.Host => this;

    /// <inheritdoc/>
    FrameworkElement IWpfPlot.Surface => PlotFrameworkElement;

    /// <summary>Gets the handlers of the input of the drawing element.</summary>
    internal WpfPlotInput Input => field ??= new(this);

    /// <summary>Gets the one redraw queued for callers on other threads.</summary>
    internal PendingRedraw Redraw { get; }

    /// <summary>Gets the element that owns the drawing surface.</summary>
    protected virtual FrameworkElement PlotFrameworkElement => _state.RenderElement ?? throw new InvalidOperationException("The plot template has not been applied.");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset() => Reset(new());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Reset(PlotModel plot) => PlotControlOperations.ReplacePlot(this, Multiplot, Plot, plot, static (control, next) => control.Plot = next);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ShowContextMenu(Pixel position) => Menu?.ShowContextMenu(position);

    /// <inheritdoc/>
    public float DetectDisplayScale() => (float)VisualTreeHelper.GetDpi(this).DpiScaleX;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel GetPlotPixelPosition(MouseEventArgs e) => e.ToPixel(PlotFrameworkElement);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Pixel GetCurrentPlotPixelPosition() => PlotFrameworkElement.ToPixel(Mouse.GetPosition(PlotFrameworkElement));

    /// <inheritdoc/>
    public void SetCursor(PlotCursor cursor) => Cursor = cursor.GetCursor();

    /// <inheritdoc/>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        UserInputProcessor.ProcessKeyDown(e);
        base.OnKeyDown(e);
    }

    /// <inheritdoc/>
    protected override void OnKeyUp(KeyEventArgs e)
    {
        UserInputProcessor.ProcessKeyUp(e);
        base.OnKeyUp(e);
    }
}
