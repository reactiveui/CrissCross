// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.InteractionCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using KeyboardPanAndZoom = CrissCross.Plot.Interactivity.UserActionResponses.KeyboardPanAndZoom;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>KeyboardPanAndZoom</c>.</summary>
public sealed class KeyboardPanAndZoomPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<KeyboardPanAndZoom>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks the arrow keys pan by a step, and zoom while the zoom key is held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowKeys_PanOrZoom()
    {
        var checks = PropertyCheck.HoldsForSlowRule(Gen.Select(Gen.Int[0, UserActionCases.Drag - UserActionCases.Two], Gen.Bool, Drawn.Of), static input =>
        {
            var (which, zoom) = input;
            var control = UserActionCases.Open();
            KeyboardPanAndZoom response = new() { ZoomModifierKey = StandardKeys.A };
            Key[] arrows = [response.PanLeftKey, response.PanRightKey, response.PanDownKey, response.PanUpKey];
            KeyboardState keys = new();
            if (zoom)
            {
                keys.Add(response.ZoomModifierKey);
            }

            _ = response.Execute(control, new MouseMove(control.Plot.RenderManager.LastRender.DataRect.Center), keys);
            var answer = response.Execute(control, new KeyDown(arrows[which]), keys);
            response.ResetState(control);
            var after = control.Plot.Axes.GetLimits();
            var across = which < UserActionCases.Two;
            var kept = across ? UserActionCases.Near(after.Bottom, 0) && UserActionCases.Near(after.Top, UserActionCases.Largest) : UserActionCases.Near(after.Left, 0)
                && UserActionCases.Near(after.Right, UserActionCases.Largest);
            var span = across ? after.HorizontalSpan : after.VerticalSpan;
            return response.ZoomModifierKey == StandardKeys.A && answer.RefreshNeeded && kept && UserActionCases.Near(span, UserActionCases.Largest) != zoom;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks an arrow key pans by its step, and zooms one axis while the zoom key is held.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ArrowKeys_PanAndZoom()
    {
        var inputs = Gen.Select(Gen.Int[0, UpArrow], Gen.Int[0, FineStep], Gen.Bool, Drawn.Of);

        var checks = PropertyCheck.HoldsForSlowRule(inputs, static input =>
        {
            var (arrow, size, zoom) = input;
            var control = InteractionCases.Open();
            var response = new KeyboardPanAndZoom();
            var plot = control.Plot;
            var key = new[] { response.PanLeftKey, response.PanRightKey, response.PanDownKey, response.PanUpKey }[arrow];
            var across = arrow < DownArrow;
            var forward = arrow is RightArrow or UpArrow;
            var before = plot.Axes.GetLimits();
            if (zoom)
            {
                control.PressCtrl();
                control.TapKey(key);
                var after = plot.Axes.GetLimits();
                var factor = forward ? response.DeltaZoomOut : response.DeltaZoomIn;
                return across
                    ? InteractionCases.Near(after.HorizontalSpan, before.HorizontalSpan / factor) && InteractionCases.Near(after.VerticalSpan, before.VerticalSpan)
                    : InteractionCases.Near(after.VerticalSpan, before.VerticalSpan / factor) && InteractionCases.Near(after.HorizontalSpan, before.HorizontalSpan);
            }

            var step = Hold(control, response, size);
            var width = plot.LastRender.DataRect.Width;
            var height = plot.LastRender.DataRect.Height;
            control.TapKey(key);
            var moved = plot.Axes.GetLimits();
            var shift = (forward ? step : -step) * (across ? before.HorizontalSpan / width : before.VerticalSpan / height);
            return across
                ? InteractionCases.Near(moved.Left, before.Left + shift) && InteractionCases.Near(moved.Bottom, before.Bottom)
                : InteractionCases.Near(moved.Bottom, before.Bottom + shift) && InteractionCases.Near(moved.Left, before.Left);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>KeyboardPanAndZoom</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(KeyboardPanAndZoom o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "KeyboardPanAndZoom.StepDistance", AsSingle(values), x => o.StepDistance = x, () => o.StepDistance);
        Expect(problems, "KeyboardPanAndZoom.LargeStepDistance", AsSingle(values), x => o.LargeStepDistance = x, () => o.LargeStepDistance);
        Expect(problems, "KeyboardPanAndZoom.FineStepDistance", AsSingle(values), x => o.FineStepDistance = x, () => o.FineStepDistance);
        Expect(problems, "KeyboardPanAndZoom.DeltaZoomIn", AsNumber(values), x => o.DeltaZoomIn = x, () => o.DeltaZoomIn);
        Expect(problems, "KeyboardPanAndZoom.DeltaZoomOut", AsNumber(values), x => o.DeltaZoomOut = x, () => o.DeltaZoomOut);
    }
}
