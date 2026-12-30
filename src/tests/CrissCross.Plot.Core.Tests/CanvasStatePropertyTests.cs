// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Rendering.RenderActions;
using CrissCross.Tests;
using CsCheck;
using SkiaSharp;
using static CrissCross.Plot.Core.Tests.RenderCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>CanvasState</c>.</summary>
public sealed partial class CanvasStatePropertyTests
{
    /// <summary>Checks the canvas state moves, turns and restores the canvas.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanvasState_UndoesItsChanges()
    {
        var number = Gen.Int[-PrimitiveValueCases.Maximum, PrimitiveValueCases.Maximum];

        var checks = PropertyCheck.Holds(Gen.Select(number, number, number, Drawn.Of), static input =>
        {
            var (x, y, turn) = input;
            using var bitmap = new SKBitmap(1, 1);
            using var canvas = new SKCanvas(bitmap);
            var state = new CanvasState(canvas);
            var start = canvas.TotalMatrix;
            state.Save();
            state.Translate(x, y);
            Pixel shift = new(x, y);
            state.Translate(shift);
            var moved = Exactly.Same(canvas.TotalMatrix.TransX, x + x) && Exactly.Same(canvas.TotalMatrix.TransY, y + y);
            Pixel origin = new(0, 0);
            state.RotateDegrees(turn);
            state.RotateDegrees(-turn, origin);
            state.RotateRadians(turn);
            state.RotateRadians(-turn, origin);
            state.Restore();
            var restored = canvas.TotalMatrix.Equals(start) && state.SaveLevels == 0;
            try
            {
                state.Restore();
                return false;
            }
            catch (InvalidOperationException)
            {
                return moved && restored;
            }
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks running every render action in turn draws what the plot draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RenderActions_TogetherDrawThePlot()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Int[1, RenderCases.View], static height =>
        {
            using var expected = new Plot();
            using var actual = new Plot();
            double[] data = [0, height];
            _ = expected.Add.Scatter(data, data);
            _ = actual.Add.Scatter(data, data);
            using var image = expected.GetImage(RenderCases.Side, RenderCases.Side);
            var wanted = image.GetImageBytes();
            IRenderAction[] actions =
            [
                new PreRenderLock(), new ClearCanvas(), new ReplaceNullAxesWithDefaults(), new AutoScaleUnsetAxes(), new ContinuouslyAutoscale(),
                new ExecutePlottableAxisManagers(), new ApplyAxisRulesBeforeLayout(), new CalculateLayout(), new RenderFigureBackground(),
                new ApplyAxisRulesAfterLayout(), new RegenerateTicks(), new RenderStartingEvent(), new RenderDataBackground(), new StoreGLState(),
                new RenderGridsBelowPlottables(), new RestoreGLState(), new RenderPlottables(), new RenderGridsAbovePlottables(), new RenderLegends(),
                new RenderPanels(), new RenderBorders(), new RenderZoomRectangle(), new SyncGLPlottables(), new RenderPlottablesLast(),
            ];

            using var surface = Drawing.CreateSurface(RenderCases.Side, RenderCases.Side);
            using (RenderPack pack = new(actual, new(0, RenderCases.Side, RenderCases.Side, 0), surface.Canvas))
            {
                foreach (var action in actions)
                {
                    pack.CanvasState.Save();
                    action.Render(pack);
                    pack.CanvasState.RestoreAll();
                }

                new RenderBenchmark().Render(pack);
            }

            using Image drawn = new(surface);
            return actions.Length == actual.RenderManager.RenderActions.Count - 1 && drawn.GetImageBytes().AsSpan().SequenceEqual(wanted);
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
