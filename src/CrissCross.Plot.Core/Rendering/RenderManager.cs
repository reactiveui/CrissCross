// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Rendering;

/// <summary>Coordinates the render actions and events for a plot.</summary>
/// <param name="plot">The plot rendered by this manager.</param>
[System.Diagnostics.DebuggerDisplay("RenderManager: {RenderActions}")]
public class RenderManager(Plot plot)
{
    /// <summary>What has been drawn.</summary>
    private RenderManagerState _state;

    /// <summary>Gets the ordered actions used to render a plot; callers may add custom actions.</summary>
    public List<IRenderAction> RenderActions { get; } = [
        new RenderActions.PreRenderLock(),
        new RenderActions.ClearCanvas(),
        new RenderActions.ReplaceNullAxesWithDefaults(),
        new RenderActions.AutoScaleUnsetAxes(),
        new RenderActions.ContinuouslyAutoscale(),
        new RenderActions.ExecutePlottableAxisManagers(),
        new RenderActions.ApplyAxisRulesBeforeLayout(),
        new RenderActions.CalculateLayout(),
        new RenderActions.RenderFigureBackground(),
        new RenderActions.ApplyAxisRulesAfterLayout(),
        new RenderActions.RegenerateTicks(),
        new RenderActions.RenderStartingEvent(),
        new RenderActions.RenderDataBackground(),
        new RenderActions.StoreGLState(),
        new RenderActions.RenderGridsBelowPlottables(),
        new RenderActions.RestoreGLState(),
        new RenderActions.RenderPlottables(),
        new RenderActions.RenderGridsAbovePlottables(),
        new RenderActions.RenderLegends(),
        new RenderActions.RenderPanels(),
        new RenderActions.RenderBorders(),
        new RenderActions.RenderZoomRectangle(),
        new RenderActions.SyncGLPlottables(),
        new RenderActions.RenderPlottablesLast(),
        new RenderActions.RenderBenchmark(),
    ];

    /// <summary>Gets information about the previous render.</summary>
    public RenderDetails LastRender => _state.LastRender;

    /// <summary>Gets or sets the callback invoked before any render action begins.</summary>
    public EventHandler PreRenderLock { get; set; } = static (_, _) => { };

    /// <summary>Gets or sets the callback invoked just before each render.</summary>
    public EventHandler<RenderPack> RenderStarting { get; set; } = static (_, _) => { };

    /// <summary>Gets or sets the callback invoked after each render.</summary>
    public EventHandler<RenderDetails> RenderFinished { get; set; } = static (_, _) => { };

    /// <summary>Gets or sets the callback invoked when the figure size changes.</summary>
    public EventHandler<RenderDetails> SizeChanged { get; set; } = static (_, _) => { };

    /// <summary>Gets or sets the callback invoked when axis limits change.</summary>
    public EventHandler<RenderDetails> AxisLimitsChanged { get; set; } = static (_, _) => { };

    /// <summary>Gets or sets whether to suppress the next axis-limits-changed event.</summary>
    public bool DisableAxisLimitsChangedEventOnNextRender { get; set; }

    /// <summary>Gets whether this plot is in the process of rendering.</summary>
    public bool IsRendering => _state.IsRendering;

    /// <summary>Gets or sets whether calls to <see cref="Render(SKCanvas, PixelRect)"/> are enabled.</summary>
    public bool EnableRendering { get; set; } = true;

    /// <summary>Gets or sets whether render events are invoked.</summary>
    public bool EnableEvents { get; set; } = true;

    /// <summary>Gets or sets whether to clear the canvas before each render.</summary>
    public bool ClearCanvasBeforeEachRender { get; set; } = true;

    /// <summary>Gets the total number of renders completed.</summary>
    public int RenderCount => _state.RenderCount;

    /// <summary>Gets the plot rendered by this manager.</summary>
    private Plot Plot { get; } = plot;

    /// <summary>Renders the plot to the specified canvas and rectangle.</summary>
    /// <param name="canvas">The canvas to render to.</param>
    /// <param name="rect">The pixel rectangle to render within.</param>
    public void Render(SKCanvas canvas, PixelRect rect)
    {
        canvas.Scale(Plot.ScaleFactorF);
        const int maxRenderCount = 5;
        for (int i = 0; i < maxRenderCount; i++)
        {
            using var before = HeldAxisRanges.Of(Plot.Axes);
            RenderOnce(canvas, rect);

            // Another pass is for axes that moved while this one was drawn, and for rules, which look at what was drawn last.
            // Axes that were moved beforehand and kept still would only give the same picture again.
            if (!LastRender.AxisLimitsChanged || (Plot.Axes.Rules.Count == 0 && HeldAxisRanges.AreCurrent(in before, Plot.Axes)))
            {
                return;
            }
        }
    }

    /// <summary>Clears the details recorded for the previous render.</summary>
    public void ForgetLastRender() => _state = _state with { LastRender = new() };

    /// <summary>Gets whether a figure background lets the last drawing show through.</summary>
    /// <param name="background">The background, or <see langword="null"/> for none.</param>
    /// <returns><see langword="true"/> when there is none, or it is not opaque.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static bool IsSeeThrough(BackgroundStyle? background) => background is null || background.Color.A < byte.MaxValue;

    /// <summary>Performs one render pass and records its timing and results.</summary>
    /// <param name="canvas">The canvas to render to.</param>
    /// <param name="rect">The pixel rectangle to render within.</param>
    private void RenderOnce(SKCanvas canvas, PixelRect rect)
    {
        if (!EnableRendering)
        {
            return;
        }

        _state = _state with { IsRendering = true };

        // If the figure background is semi-transparent, clear early in the render pipeline
        // to compensate for WinUI issues.
        if (ClearCanvasBeforeEachRender && IsSeeThrough(Plot.FigureBackground))
        {
            canvas.Clear();
        }

        // The list of actions cannot change while it is walked, so there is one time for each.
        var actionTimes = new TimedAction[RenderActions.Count];
        var timed = 0;

        using RenderPack rp = new(Plot, rect, canvas);

        foreach (var action in RenderActions)
        {
            var started = Stopwatch.GetTimestamp();
            rp.CanvasState.Save();
            action.Render(rp);
            rp.CanvasState.RestoreAll();
            actionTimes[timed] = new(string.Concat((object)action), ElapsedTime.Since(started));
            timed++;
        }

        _state = new(new(rp, actionTimes, LastRender), RenderCount + 1, false);

        if (EnableEvents)
        {
            RenderFinished.Invoke(Plot, LastRender);

            if (LastRender.SizeChanged)
            {
                SizeChanged.Invoke(Plot, LastRender);
            }

            if (!DisableAxisLimitsChangedEventOnNextRender && LastRender.AxisLimitsChanged)
            {
                AxisLimitsChanged.Invoke(Plot, LastRender);
                Plot.Axes.ApplyLinkedAxisRules();
            }
        }

        DisableAxisLimitsChangedEventOnNextRender = false;

        // TODO: event for when layout changes
    }
}
