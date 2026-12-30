// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.Plot.Rendering.RenderActions;
using CsCheck;
using SkiaSharp;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Runs one render action on a laid out plot, so what that action alone does can be seen.</summary>
internal static class RenderActionChecks
{
    /// <summary>The inputs drawn for a rule about one action.</summary>
    private const int Iterations = 30;

    /// <summary>The smallest picture.</summary>
    private const int Smallest = 200;

    /// <summary>The largest amount added to the picture.</summary>
    private const int Larger = 100;

    /// <summary>Gets a picture side and a number for the arrangement to use.</summary>
    internal static Gen<Scene> Scenes => Gen.Select(Gen.Int[Smallest, Smallest + Larger], Gen.Int[1, 20], static (side, amount) => new Scene(side, amount));

    /// <summary>Checks a rule over generated scenes.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The number of scenes checked.</returns>
    internal static long Holds(Func<Scene, bool> rule)
    {
        var count = 0L;
        Scenes.Sample(
            scene =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(scene);
            },
            iter: Iterations,
            threads: 1);
        return count;
    }

    /// <summary>Gives a plot's items their axes and limits, lays it out and then runs an action on a red canvas.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="side">The width and height of the canvas.</param>
    /// <param name="action">The action, or nothing to see the canvas before any.</param>
    /// <returns>The picture.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static byte[] Draw(Plot plot, int side, IRenderAction? action) => Painted(plot, side, action is null ? null : action.Render);

    /// <summary>Lays a plot out on a red canvas and then draws one thing on it.</summary>
    /// <param name="plot">The plot.</param>
    /// <param name="side">The width and height of the canvas.</param>
    /// <param name="draw">What to draw, or nothing to see the canvas before any.</param>
    /// <returns>The picture.</returns>
    internal static byte[] Painted(Plot plot, int side, Action<RenderPack>? draw)
    {
        using var surface = Drawing.CreateSurface(side, side);
        surface.Canvas.Clear(SKColors.Red);
        using (RenderPack pack = new(plot, new(0, side, side, 0), surface.Canvas))
        {
            LayOut(pack);
            pack.CanvasState.Save();
            draw?.Invoke(pack);
            pack.CanvasState.RestoreAll();
        }

        using Image drawn = new(surface);
        return drawn.GetImageBytes();
    }

    /// <summary>Checks an action draws on a plot with a feature, and leaves one without it alone.</summary>
    /// <param name="action">The action.</param>
    /// <param name="arrange">Gives a plot the feature, or takes it away.</param>
    /// <param name="scene">The size and number.</param>
    /// <returns>Whether it does.</returns>
    internal static bool DrawsOnlyWith(IRenderAction action, Action<Plot, Scene, bool> arrange, in Scene scene)
    {
        using var with = new Plot();
        using var without = new Plot();
        arrange(with, scene, true);
        arrange(without, scene, false);
        return !Draw(with, scene.Side, action).AsSpan().SequenceEqual(Draw(with, scene.Side, null))
            && Draw(without, scene.Side, action).AsSpan().SequenceEqual(Draw(without, scene.Side, null));
    }

    /// <summary>Checks every way the catalogue adds a type paints something when drawn by itself, and the same each time.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="draw">Draws one item.</param>
    /// <returns>The number of scenes checked, or nought when the catalogue has no way to add the type.</returns>
    internal static long Paints<T>(Action<T, RenderPack> draw)
        where T : class, IPlottable
    {
        List<Func<Plot, IPlottable>> ways = [];
        foreach (var family in PlottableCatalogue.Items.Values)
        {
            foreach (var way in family)
            {
                using var plot = new Plot();
                if (way(plot).GetType() == typeof(T))
                {
                    ways.Add(way);
                }
            }
        }

        return ways.Count == 0 ? 0 : Holds(scene => PaintsAlone(ways[scene.Amount % ways.Count], draw, scene.Side));
    }

    /// <summary>Checks one added item paints something when drawn by itself, and the same each time.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="way">Adds the item.</param>
    /// <param name="draw">Draws it.</param>
    /// <param name="side">The width and height of the canvas.</param>
    /// <returns>Whether it does.</returns>
    internal static bool PaintsAlone<T>(Func<Plot, IPlottable> way, Action<T, RenderPack> draw, int side)
        where T : class, IPlottable
    {
        using var plot = new Plot();
        var item = (T)way(plot);
        var blank = Painted(plot, side, null);
        var first = Painted(plot, side, pack => draw(item, pack));
        return !first.AsSpan().SequenceEqual(blank) && first.AsSpan().SequenceEqual(Painted(plot, side, pack => draw(item, pack)));
    }

    /// <summary>Runs the actions that come before drawing.</summary>
    /// <param name="pack">The pack.</param>
    internal static void LayOut(RenderPack pack)
    {
        new ReplaceNullAxesWithDefaults().Render(pack);
        new AutoScaleUnsetAxes().Render(pack);
        pack.CalculateLayout();
        new RegenerateTicks().Render(pack);

        // Drawing the items tells their axes where the data area is, which drawing their last part relies on.
        foreach (var plottable in pack.Plot.PlottableList)
        {
            plottable.Axes.DataRect = pack.DataRect;
        }
    }

    /// <summary>A picture side and a number.</summary>
    /// <param name="Side">The width and height.</param>
    /// <param name="Amount">A small number.</param>
    internal readonly record struct Scene(int Side, int Amount);
}
