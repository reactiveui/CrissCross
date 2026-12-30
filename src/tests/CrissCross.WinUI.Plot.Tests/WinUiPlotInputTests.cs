// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using Microsoft.UI.Input;
using Windows.System;
using Actions = CrissCross.Plot.Interactivity.UserActions;
using PlotCursor = CrissCross.Plot.Cursor;
using PlotKeys = CrissCross.Plot.Interactivity.StandardKeys;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for <see cref="WinUiPlotInput"/>.</summary>
public sealed class WinUiPlotInputTests
{
    /// <summary>A display scale of one and a half.</summary>
    private const float OneAndAHalf = 1.5F;

    /// <summary>A horizontal position in layout units.</summary>
    private const double Left = 10;

    /// <summary>A vertical position in layout units.</summary>
    private const double Top = 20;

    /// <summary>The position of the sample pointer.</summary>
    private static readonly Pixel Pointer = new(1F, 1F);

    /// <summary>Checks a scale that is known and positive is used, and anything else counts as one.</summary>
    /// <param name="scale">The rasterization scale, or <see langword="null"/> when there is no window yet.</param>
    /// <param name="expected">The display scale.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null, 1F)]
    [Arguments(0D, 1F)]
    [Arguments(-2D, 1F)]
    [Arguments(double.NaN, 1F)]
    [Arguments(double.PositiveInfinity, 1F)]
    [Arguments(double.MaxValue, 1F)]
    [Arguments(double.Epsilon, 1F)]
    [Arguments(1.5D, OneAndAHalf)]
    public async Task DisplayScaleOf_UsesAKnownPositiveScale(double? scale, float expected) =>
        await Assert.That(WinUiPlotInput.DisplayScaleOf(scale)).IsEqualTo(expected);

    /// <summary>Checks a layout position is multiplied by the display scale.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPixel_MultipliesByTheDisplayScale()
    {
        Pixel expected = new((float)Left * OneAndAHalf, (float)Top * OneAndAHalf);

        await Assert.That(WinUiPlotInput.ToPixel(Left, Top, OneAndAHalf)).IsEqualTo(expected);
    }

    /// <summary>Checks either key of a modifier pair, and the key with no side, gives the one modifier.</summary>
    /// <param name="key">The WinUI key.</param>
    /// <param name="modifier">The name of the modifier.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(VirtualKey.Control, nameof(PlotKeys.Control))]
    [Arguments(VirtualKey.LeftControl, nameof(PlotKeys.Control))]
    [Arguments(VirtualKey.RightControl, nameof(PlotKeys.Control))]
    [Arguments(VirtualKey.Menu, nameof(PlotKeys.Alt))]
    [Arguments(VirtualKey.LeftMenu, nameof(PlotKeys.Alt))]
    [Arguments(VirtualKey.RightMenu, nameof(PlotKeys.Alt))]
    [Arguments(VirtualKey.Shift, nameof(PlotKeys.Shift))]
    [Arguments(VirtualKey.LeftShift, nameof(PlotKeys.Shift))]
    [Arguments(VirtualKey.RightShift, nameof(PlotKeys.Shift))]
    public async Task ToPlotKey_GivesBothSidesOfAModifierOneKey(VirtualKey key, string modifier)
    {
        var expected = modifier switch
        {
            nameof(PlotKeys.Control) => PlotKeys.Control,
            nameof(PlotKeys.Alt) => PlotKeys.Alt,
            _ => PlotKeys.Shift,
        };

        await Assert.That(WinUiPlotInput.ToPlotKey(key)).IsEqualTo(expected);
    }

    /// <summary>Checks any other key keeps its name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToPlotKey_KeepsTheNameOfOtherKeys()
    {
        CrissCross.Plot.Interactivity.Key expected = new(nameof(VirtualKey.A));

        await Assert.That(WinUiPlotInput.ToPlotKey(VirtualKey.A)).IsEqualTo(expected);
    }

    /// <summary>Checks a button going down gives the action of that button, and anything else an unknown action.</summary>
    /// <param name="kind">What changed about the pointer.</param>
    /// <param name="expected">The type of the action.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PointerUpdateKind.LeftButtonPressed, typeof(Actions.LeftMouseDown))]
    [Arguments(PointerUpdateKind.MiddleButtonPressed, typeof(Actions.MiddleMouseDown))]
    [Arguments(PointerUpdateKind.RightButtonPressed, typeof(Actions.RightMouseDown))]
    [Arguments(PointerUpdateKind.XButton1Pressed, typeof(Actions.Unknown))]
    public async Task ToPressedAction_DependsOnTheButton(PointerUpdateKind kind, Type expected) =>
        await Assert.That(WinUiPlotInput.ToPressedAction(kind, Pointer).GetType()).IsEqualTo(expected);

    /// <summary>Checks a button going up gives the action of that button, and anything else an unknown action.</summary>
    /// <param name="kind">What changed about the pointer.</param>
    /// <param name="expected">The type of the action.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PointerUpdateKind.LeftButtonReleased, typeof(Actions.LeftMouseUp))]
    [Arguments(PointerUpdateKind.MiddleButtonReleased, typeof(Actions.MiddleMouseUp))]
    [Arguments(PointerUpdateKind.RightButtonReleased, typeof(Actions.RightMouseUp))]
    [Arguments(PointerUpdateKind.XButton1Released, typeof(Actions.Unknown))]
    public async Task ToReleasedAction_DependsOnTheButton(PointerUpdateKind kind, Type expected) =>
        await Assert.That(WinUiPlotInput.ToReleasedAction(kind, Pointer).GetType()).IsEqualTo(expected);

    /// <summary>Checks each plot cursor has its system cursor shape.</summary>
    /// <param name="cursor">The plot cursor.</param>
    /// <param name="expected">The shape.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(PlotCursor.Arrow, InputSystemCursorShape.Arrow)]
    [Arguments(PlotCursor.No, InputSystemCursorShape.UniversalNo)]
    [Arguments(PlotCursor.Wait, InputSystemCursorShape.Wait)]
    [Arguments(PlotCursor.Hand, InputSystemCursorShape.Hand)]
    [Arguments(PlotCursor.Cross, InputSystemCursorShape.Cross)]
    [Arguments(PlotCursor.SizeAll, InputSystemCursorShape.SizeAll)]
    [Arguments(PlotCursor.SizeNorthSouth, InputSystemCursorShape.SizeNorthSouth)]
    [Arguments(PlotCursor.SizeWestEast, InputSystemCursorShape.SizeWestEast)]
    public async Task ToCursorShape_GivesTheSystemShape(PlotCursor cursor, InputSystemCursorShape expected) =>
        await Assert.That(WinUiPlotInput.ToCursorShape(cursor)).IsEqualTo(expected);

    /// <summary>Checks a cursor the plot does not define is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToCursorShape_RefusesAnUnknownCursor() =>
        await Assert.That(static () => WinUiPlotInput.ToCursorShape((PlotCursor)int.MaxValue)).Throws<ArgumentOutOfRangeException>();
}
