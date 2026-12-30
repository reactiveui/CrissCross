// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>RatingControl</c>.</summary>
public sealed partial class RatingControlPropertyTests
{
    /// <summary>The greatest rating of the control.</summary>
    private const int Stars = 5;

    /// <summary>The furthest point pressed.</summary>
    private const int FurthestPoint = 200;

    /// <summary>Halves a height to reach its middle.</summary>
    private const int Half = 2;

    /// <summary>Checks arrow keys step the rating inside its scale, and other keys and a read only control leave it.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnKeyUp_StepsInsideTheScale() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Stars], Gen.OneOf(Key.Left, Key.Right, Key.Up, Key.Down, Key.A), Gen.Bool, Drawn.Of).Sample(
            static (value, key, readOnly) =>
            {
                RatingControl control = new() { Value = value, IsReadOnly = readOnly };
                control.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyUpEvent, Key = key });
                var direction = key switch
                {
                    Key.Right or Key.Up => 1,
                    Key.Left or Key.Down => -1,
                    _ => 0,
                };
                var now = control.Value;
                var moved = readOnly || direction == 0 ? Math.Abs(now - value) < double.Epsilon : Math.Sign(now - value) == direction || value == (direction > 0 ? Stars : 0);
                return moved && now is >= 0 and <= Stars;
            },
            iter: Registration.Greatest,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks pressing and dragging keep the rating on the scale.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnPointerPressedAndOnPointerMoved_KeepTheRatingOnTheScale() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, FurthestPoint], Gen.Int[1, FurthestPoint], Gen.Bool, Drawn.Of).Sample(
            static (pressed, dragged, readOnly) =>
            {
                RatingControl control = new() { IsReadOnly = readOnly };
                using ControlHost host = new(control);
                var middle = control.Bounds.Height / Half;
                var start = control.TranslatePoint(new(pressed, middle), host.Window)!.Value;
                var end = control.TranslatePoint(new(dragged, middle), host.Window)!.Value;
                host.Window.MouseDown(start, MouseButton.Left);
                host.Window.MouseMove(end, RawInputModifiers.LeftMouseButton);
                host.Window.MouseUp(end, MouseButton.Left);
                var value = control.Value;
                return readOnly ? value == 0 : value is >= 0 and <= Stars;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
