// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp.Views.Maui;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Tests of <see cref="MauiPlotExtensions"/>.</summary>
public sealed class MauiPlotExtensionsTests
{
    /// <summary>Verifies the action of each button for a press and a release.</summary>
    /// <param name="button">The mouse button.</param>
    /// <param name="pressed">Whether the button went down.</param>
    /// <param name="expected">The name of the action type.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(SKMouseButton.Left, true, "LeftMouseDown")]
    [Arguments(SKMouseButton.Middle, true, "MiddleMouseDown")]
    [Arguments(SKMouseButton.Right, true, "RightMouseDown")]
    [Arguments(SKMouseButton.Left, false, "LeftMouseUp")]
    [Arguments(SKMouseButton.Middle, false, "MiddleMouseUp")]
    [Arguments(SKMouseButton.Right, false, "RightMouseUp")]
    [Arguments(SKMouseButton.Unknown, true, "Unknown")]
    [Arguments(SKMouseButton.Unknown, false, "Unknown")]
    public async Task ToAction_ChoosesTheActionOfTheButton(SKMouseButton button, bool pressed, string expected)
    {
        var action = button.ToAction(pressed, new(1, 1));

        await Assert.That(action.GetType().Name).IsEqualTo(expected);
    }
}
