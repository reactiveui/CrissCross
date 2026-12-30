// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActionResponses;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using UnknownAction = CrissCross.Plot.Interactivity.UserActions.Unknown;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks what the mouse and keyboard say, and what each response does to the plot when it hears them.</summary>
internal static class UserActionCases
{
    /// <summary>The largest coordinate.</summary>
    internal const int Largest = 100;

    /// <summary>The number of kinds of action.</summary>
    internal const int Kinds = 12;

    /// <summary>The shortest drag that counts, in pixels.</summary>
    internal const int Drag = 5;

    /// <summary>The longest drag made, in pixels.</summary>
    internal const int Far = 60;

    /// <summary>The number of halves in one.</summary>
    internal const int Two = 2;

    /// <summary>The longest wait between clicks, in milliseconds.</summary>
    internal const int Wait = 1000;

    /// <summary>The largest rounding error allowed.</summary>
    internal const double Tolerance = 1e-6;

    /// <summary>Backs <see cref="Actions"/>.</summary>
    private static readonly Func<Pixel, DateTime, bool>[] _actions = [
        static (at, when) =>
        {
            var said = new LeftMouseDown(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Left && said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new LeftMouseUp(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Left && !said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new MiddleMouseDown(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Middle && said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new MiddleMouseUp(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Middle && !said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new RightMouseDown(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Right && said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new RightMouseUp(at) { DateTime = when };
            return said.Pixel == at && said.Button == StandardMouseButtons.Right && !said.IsPressed && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new KeyDown(StandardKeys.A) { DateTime = when };
            return said.Key == StandardKeys.A && Told(said.Device, said.Description) && said.DateTime == when && at.X >= 0;
        },
        static (at, when) =>
        {
            var said = new KeyUp(StandardKeys.A) { DateTime = when };
            return said.Key == StandardKeys.A && Told(said.Device, said.Description) && said.DateTime == when && at.X >= 0;
        },
        static (at, when) =>
        {
            var said = new MouseMove(at) { DateTime = when };
            return said.Pixel == at && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new MouseWheelUp(at) { DateTime = when };
            return said.Pixel == at && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var said = new MouseWheelDown(at) { DateTime = when };
            return said.Pixel == at && Told(said.Device, said.Description) && said.DateTime == when;
        },
        static (at, when) =>
        {
            var name = $"device {at.X}";
            var said = new UnknownAction(name, null) { DateTime = when };
            var described = new UnknownAction(name, name);
            return said.Device == name && said.Description.Length == 0
                && described.Description == name && said.DateTime == when;
        },
    ];

    /// <summary>Gets makes each action and reads back everything it says.</summary>
    internal static Func<Pixel, DateTime, bool>[] Actions => [.. _actions];

    /// <summary>Checks the autoscale key brings the data into view, and so does its action.</summary>
    /// <param name="control">The control, showing an empty view.</param>
    /// <param name="far">How far out the data is.</param>
    /// <returns>Whether it did.</returns>
    internal static bool KeyAutoscales(MockPlotControl control, int far)
    {
        var plot = control.Plot;
        var at = control.Center;
        KeyboardState keys = new();
        var response = new KeyboardAutoscale(StandardKeys.A);
        _ = response.Execute(control, new MouseMove(at), keys);
        var answer = response.Execute(control, new KeyDown(StandardKeys.A), keys);
        response.ResetState(control);
        var scaled = plot.Axes.Bottom.Max >= far;
        plot.Axes.SetLimits(-1, 0, -1, 0);
        KeyboardAutoscale.AutoScale(control, at);
        return answer.RefreshNeeded && scaled && plot.Axes.Left.Max >= far;
    }

    /// <summary>Checks the autoscale click brings the data into view, and so does its action.</summary>
    /// <param name="control">The control, showing an empty view.</param>
    /// <param name="far">How far out the data is.</param>
    /// <returns>Whether it did.</returns>
    internal static bool ClickAutoscales(MockPlotControl control, int far)
    {
        var plot = control.Plot;
        var at = control.Center;
        KeyboardState keys = new();
        var response = new SingleClickAutoscale(StandardMouseButtons.Middle);
        _ = response.Execute(control, new MiddleMouseDown(at), keys);
        _ = response.Execute(control, new MiddleMouseUp(at), keys);
        var scaled = plot.Axes.Bottom.Max >= far;
        plot.Axes.SetLimits(-1, 0, -1, 0);
        control.Refresh();
        SingleClickAutoscale.AutoScale(control, at);
        return scaled && plot.Axes.Left.Max >= far;
    }

    /// <summary>Makes a plot control showing a known view.</summary>
    /// <returns>The control.</returns>
    internal static MockPlotControl Open()
    {
        var control = MockPlotControl.Create();
        control.Plot.Axes.SetLimits(0, Largest, 0, Largest);
        control.Refresh();
        return control;
    }

    /// <summary>Checks an action names its device and says something about itself.</summary>
    /// <param name="device">The device.</param>
    /// <param name="description">The description.</param>
    /// <returns>Whether it does.</returns>
    internal static bool Told(string device, string description) => device.Length > 0 && description.Length > 0;

    /// <summary>Checks two numbers are the same.</summary>
    /// <param name="actual">The number found.</param>
    /// <param name="expected">The number wanted.</param>
    /// <returns>Whether they are.</returns>
    internal static bool Near(double actual, double expected) => Math.Abs(actual - expected) < Tolerance;
}
