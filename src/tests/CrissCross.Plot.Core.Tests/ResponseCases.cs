// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CrissCross.Plot.Testing;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Plays generated mouse and keyboard steps to a response, and compares what it does with a plain model.</summary>
internal static class ResponseCases
{
    /// <summary>The inputs drawn for each rule.</summary>
    private const int Iterations = 200;

    /// <summary>The furthest a pointer is from the middle, either way.</summary>
    private const int Wander = 8;

    /// <summary>The distance a release may be from its press and still be a click.</summary>
    private const int ClickDistance = 5;

    /// <summary>The longest wait between steps, in milliseconds.</summary>
    private const int LongestWait = 400;

    /// <summary>The most steps played.</summary>
    private const int MostSteps = 12;

    /// <summary>What a step does.</summary>
    internal enum Kind
    {
        /// <summary>The left button goes down.</summary>
        LeftDown = 0,

        /// <summary>The left button comes up.</summary>
        LeftUp = 1,

        /// <summary>The middle button goes down.</summary>
        MiddleDown = 2,

        /// <summary>The middle button comes up.</summary>
        MiddleUp = 3,

        /// <summary>The pointer moves.</summary>
        Move = 4,

        /// <summary>The response's own key goes down.</summary>
        OwnKey = 5,

        /// <summary>Another key goes down.</summary>
        OtherKey = 6,

        /// <summary>The response is told to start again.</summary>
        Reset = 7,
    }

    /// <summary>Gets up to a dozen steps.</summary>
    internal static Gen<Step[]> Steps => Gen.Select(
        Gen.Enum<Kind>(),
        Gen.Int[-Wander, Wander],
        Gen.Int[-Wander, Wander],
        Gen.Int[0, LongestWait],
        static (kind, x, y, wait) => new Step(kind, x, y, wait)).Array[1, MostSteps];

    /// <summary>Checks a rule over generated steps.</summary>
    /// <param name="rule">The rule.</param>
    /// <returns>The number of sequences checked.</returns>
    internal static long Holds(Func<Step[], bool> rule)
    {
        var count = 0L;
        Steps.Sample(
            steps =>
            {
                _ = Interlocked.Increment(ref count);
                return rule(steps);
            },
            iter: Iterations,
            threads: 1);
        return count;
    }

    /// <summary>Checks a click response runs once for each press and release of its button that stay together.</summary>
    /// <param name="steps">The steps.</param>
    /// <param name="response">The response.</param>
    /// <param name="control">The control it acts on.</param>
    /// <param name="ran">Reads how often the response's effect has happened.</param>
    /// <returns>Whether it matches the model after every step.</returns>
    internal static bool Clicks(Step[] steps, ISingleClickResponse response, MockPlotControl control, Func<int> ran)
    {
        KeyboardState keys = new();
        var expected = 0;
        var at = control.Center;
        var held = Pixel.NaN;
        var down = response.MouseButton == StandardMouseButtons.Left ? Kind.LeftDown : Kind.MiddleDown;
        var up = response.MouseButton == StandardMouseButtons.Left ? Kind.LeftUp : Kind.MiddleUp;
        foreach (var step in steps)
        {
            var pixel = new Pixel(at.X + step.X, at.Y + step.Y);
            if (step.Kind == Kind.Reset)
            {
                response.ResetState(control);
                held = Pixel.NaN;
                continue;
            }

            var clicked = step.Kind == up && Stayed(held, pixel);
            held = Held(held, pixel, step.Kind, down, up);
            expected += clicked ? 1 : 0;
            if (response.Execute(control, ActionOf(step.Kind, pixel, default), keys).RefreshNeeded != clicked || ran() != expected)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks a key response runs for its own key only, at the place the pointer last moved to.</summary>
    /// <param name="steps">The steps.</param>
    /// <param name="response">The response.</param>
    /// <param name="control">The control it acts on.</param>
    /// <param name="ran">Told whether the key should have run, and the place it should have run at.</param>
    /// <returns>Whether it matches the model after every step.</returns>
    internal static bool Presses(Step[] steps, IKeyPressResponse response, MockPlotControl control, Func<bool, Pixel, bool> ran)
    {
        KeyboardState keys = new();
        var last = Pixel.Zero;
        var at = control.Center;
        foreach (var step in steps)
        {
            var pixel = new Pixel(at.X + step.X, at.Y + step.Y);
            if (step.Kind == Kind.Reset)
            {
                response.ResetState(control);
                continue;
            }

            if (step.Kind == Kind.Move)
            {
                last = pixel;
            }

            var own = step.Kind == Kind.OwnKey;
            if (response.Execute(control, ActionOf(step.Kind, pixel, response.Key), keys).RefreshNeeded != own || !ran(own, last))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes the action a step stands for.</summary>
    /// <param name="kind">The step.</param>
    /// <param name="pixel">Where.</param>
    /// <param name="own">The key that counts as the response's own.</param>
    /// <returns>The action.</returns>
    internal static IUserAction ActionOf(Kind kind, Pixel pixel, Key own) => kind switch
    {
        Kind.LeftDown => new LeftMouseDown(pixel),
        Kind.LeftUp => new LeftMouseUp(pixel),
        Kind.MiddleDown => new MiddleMouseDown(pixel),
        Kind.MiddleUp => new MiddleMouseUp(pixel),
        Kind.OwnKey => new KeyDown(own),
        Kind.OtherKey => new KeyDown(new("another key")),
        _ => new MouseMove(pixel),
    };

    /// <summary>Checks a release is near enough to a press to be a click.</summary>
    /// <param name="pressed">Where the button went down, or nowhere.</param>
    /// <param name="released">Where it came up.</param>
    /// <returns>Whether it is.</returns>
    private static bool Stayed(Pixel pressed, Pixel released) =>
        !float.IsNaN(pressed.X) && Math.Max(Math.Abs(pressed.X - released.X), Math.Abs(pressed.Y - released.Y)) < ClickDistance;

    /// <summary>Gets where the button is held after a step.</summary>
    /// <param name="held">Where it was held before, or nowhere.</param>
    /// <param name="pixel">Where the step happens.</param>
    /// <param name="kind">The step.</param>
    /// <param name="down">The step that presses the button.</param>
    /// <param name="up">The step that lets it go.</param>
    /// <returns>Where it is held, or nowhere.</returns>
    private static Pixel Held(Pixel held, Pixel pixel, Kind kind, Kind down, Kind up)
    {
        if (kind == down)
        {
            return pixel;
        }

        return kind == up ? Pixel.NaN : held;
    }

    /// <summary>One thing the user does.</summary>
    /// <param name="Kind">What it is.</param>
    /// <param name="X">How far across from the middle.</param>
    /// <param name="Y">How far down from the middle.</param>
    /// <param name="Wait">The time since the step before, in milliseconds.</param>
    internal readonly record struct Step(Kind Kind, int X, int Y, int Wait);
}
