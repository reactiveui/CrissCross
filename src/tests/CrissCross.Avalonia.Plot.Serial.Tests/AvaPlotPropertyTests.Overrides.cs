// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Interactivity;
using CrissCross.Plot.Interactivity.UserActions;
using CsCheck;
using AvaButton = Avalonia.Input.MouseButton;
using AvaKey = Avalonia.Input.Key;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Property checks for what <see cref="AvaPlot"/> passes on from the pointer, the keyboard and the focus.</summary>
public sealed partial class AvaPlotPropertyTests
{
    /// <summary>The most notches the wheel turns at once, either way.</summary>
    private const int MostNotches = 3;

    /// <summary>The most keys pressed, or moves of the focus, in one run.</summary>
    private const int MostMoves = 8;

    /// <summary>The buttons of the mouse.</summary>
    private static readonly AvaButton[] Buttons = [AvaButton.Left, AvaButton.Middle, AvaButton.Right];

    /// <summary>What the chart is told when each button goes down.</summary>
    private static readonly Type[] Downs = [typeof(LeftMouseDown), typeof(MiddleMouseDown), typeof(RightMouseDown)];

    /// <summary>What the chart is told when each button comes up.</summary>
    private static readonly Type[] Ups = [typeof(LeftMouseUp), typeof(MiddleMouseUp), typeof(RightMouseUp)];

    /// <summary>Keys of each kind: a letter, each modifier, a space and a function key.</summary>
    private static readonly AvaKey[] Keys = [AvaKey.A, AvaKey.LeftShift, AvaKey.RightCtrl, AvaKey.LeftAlt, AvaKey.Space, AvaKey.F5];

    /// <summary>Where each of those keys sits on the keyboard.</summary>
    private static readonly PhysicalKey[] PhysicalKeys =
        [PhysicalKey.A, PhysicalKey.ShiftLeft, PhysicalKey.ControlRight, PhysicalKey.AltLeft, PhysicalKey.Space, PhysicalKey.F5];

    /// <summary>Any place inside the chart, along one side.</summary>
    private static readonly Gen<int> Places = Gen.Int[1, Size - 1];

    /// <summary>Checks any button pressed and let go anywhere on the chart reaches it as that button, at that place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerPressedAndOnPointerReleased_ReportTheButtonAndThePlace() =>
        await Assert.That(static () =>
        {
            using var recorded = RecordedPlot.Show();
            Gen.Select(Gen.Int[0, Buttons.Length - 1], Places, Places, Drawn.Of).Sample(
                (button, x, y) =>
                {
                    recorded.Actions.Clear();
                    recorded.Window.MouseDown(new(x, y), Buttons[button]);
                    var isDown = recorded.Has(Downs[button], x, y) && !recorded.Has(Ups[button], x, y);
                    recorded.Window.MouseUp(new(x, y), Buttons[button]);
                    return isDown && recorded.Has(Ups[button], x, y);
                },
                iter: Iterations,
                threads: 1);
        }).ThrowsNothing();

    /// <summary>Checks the pointer moving to any new place on the chart reaches it as a move to that place.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerMoved_ReportsThePlace() =>
        await Assert.That(static () =>
        {
            using var recorded = RecordedPlot.Show();
            var last = new Drawn<int, int>(0, 0);
            Gen.Select(Places, Places, Drawn.Of).Sample(
                place =>
                {
                    recorded.Actions.Clear();
                    recorded.Window.MouseMove(new(place.First, place.Second));

                    // A pointer that is already at the place has not moved.
                    var isReported = place == last || recorded.Has(typeof(MouseMove), place.First, place.Second);
                    last = place;
                    return isReported;
                },
                iter: Iterations,
                threads: 1);
        }).ThrowsNothing();

    /// <summary>Checks the wheel turning either way over the chart reaches it as that direction, and a wheel that did not turn does not reach it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPointerWheelChanged_ReportsTheDirectionAndSkipsAWheelThatDidNotTurn() =>
        await Assert.That(static () =>
        {
            using var recorded = RecordedPlot.Show();
            Gen.Select(Gen.Int[-MostNotches, MostNotches], Places, Places, Drawn.Of).Sample(
                (notches, x, y) =>
                {
                    recorded.Actions.Clear();
                    recorded.Window.MouseWheel(new(x, y), new(0, notches));
                    return recorded.Has(typeof(MouseWheelUp), x, y) == notches > 0
                        && recorded.Has(typeof(MouseWheelDown), x, y) == notches < 0;
                },
                iter: Iterations,
                threads: 1);
        }).ThrowsNothing();

    /// <summary>Checks any key pressed and let go while the chart has the focus reaches it as that key going down, then up.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnKeyDownAndOnKeyUp_ReportTheKey() =>
        await Assert.That(static () =>
        {
            using var recorded = RecordedPlot.Show();
            _ = recorded.Plot.Focus();
            Gen.Int[0, Keys.Length - 1].Sample(
                key =>
                {
                    var expected = Keys[key].GetKey();
                    recorded.Actions.Clear();
                    recorded.Window.KeyPress(Keys[key], RawInputModifiers.None, PhysicalKeys[key], null);
                    var isDown = recorded.Actions is [KeyDown down] && down.Key == expected;
                    recorded.Window.KeyRelease(Keys[key], RawInputModifiers.None, PhysicalKeys[key], null);
                    return isDown && recorded.Actions is [KeyDown, KeyUp up] && up.Key == expected;
                },
                iter: Iterations,
                threads: 1);
        }).ThrowsNothing();

    /// <summary>Checks the chart is told once each time the focus leaves it, however the focus moves about.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnLostFocus_TellsTheChartEachTimeTheFocusLeaves() =>
        await Assert.That(static () => Gen.Bool.Array[0, MostMoves].Sample(CountsEachLoss, iter: Iterations, threads: 1)).ThrowsNothing();

    /// <summary>Moves the focus between a chart and a button.</summary>
    /// <param name="moves">Each move: onto the chart, or onto the button.</param>
    /// <returns>Whether the chart was told of every time the focus left it, and of nothing else.</returns>
    private static bool CountsEachLoss(bool[] moves)
    {
        var plot = new AvaPlot();
        var other = new Button();
        var losses = 0;
        plot.UserInputProcessor.LostFocusAction = _ => losses++;
        var window = new Window { Content = new StackPanel { Children = { plot, other } }, Width = Size, Height = Size };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        try
        {
            _ = other.Focus();
            losses = 0;
            var expected = 0;
            var isOnChart = false;
            foreach (var toChart in moves)
            {
                _ = toChart ? plot.Focus() : other.Focus();
                expected += isOnChart && !toChart ? 1 : 0;
                isOnChart = toChart;
                if (losses != expected)
                {
                    return false;
                }
            }

            return true;
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>A chart in a window that keeps everything it is told the user did, and does nothing else about it.</summary>
    private sealed class RecordedPlot : IUserActionResponse, IDisposable
    {
        /// <summary>Initializes a new instance of the <see cref="RecordedPlot"/> class.</summary>
        private RecordedPlot() => Window = new() { Content = Plot, Width = Size, Height = Size };

        /// <summary>Gets the chart.</summary>
        public AvaPlot Plot { get; } = new();

        /// <summary>Gets the window that shows the chart.</summary>
        public Window Window { get; }

        /// <summary>Gets what the chart was told, oldest first.</summary>
        public List<IUserAction> Actions { get; } = [];

        /// <summary>Shows a chart whose only response to the user is to keep what it is told.</summary>
        /// <returns>The chart and its record.</returns>
        public static RecordedPlot Show()
        {
            RecordedPlot recorded = new();
            recorded.Window.Show();
            Dispatcher.UIThread.RunJobs();
            recorded.Plot.UserInputProcessor.ClearResponses();
            recorded.Plot.UserInputProcessor.AddResponse(recorded);
            return recorded;
        }

        /// <summary>Gets whether the chart was told of one kind of pointer action at a place.</summary>
        /// <param name="kind">The kind of action.</param>
        /// <param name="x">The place, from the left.</param>
        /// <param name="y">The place, from the top.</param>
        /// <returns>Whether it was told.</returns>
        public bool Has(Type kind, int x, int y)
        {
            foreach (var action in Actions)
            {
                if (action.GetType() == kind && action is IMouseAction mouse && mouse.Pixel.X.CompareTo(x) == 0 && mouse.Pixel.Y.CompareTo(y) == 0)
                {
                    return true;
                }
            }

            return false;
        }

        /// <inheritdoc/>
        public ResponseInfo Execute(IPlotControl plotControl, IUserAction userActions, KeyboardState keys)
        {
            Actions.Add(userActions);
            return ResponseInfo.NoActionRequired;
        }

        /// <inheritdoc/>
        public void ResetState(IPlotControl plotControl)
        {
            // The record is what a test reads, so a reset keeps it.
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Window.Close();
    }
}
