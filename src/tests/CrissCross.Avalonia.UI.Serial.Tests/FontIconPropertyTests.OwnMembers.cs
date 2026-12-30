// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FontIcon</c>.</summary>
public sealed partial class FontIconPropertyTests
{
    /// <summary>Checks a glyph icon measures inside its room and can be drawn.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MeasureOverrideAndRender_StayInsideTheRoom() =>
        await Assert.That(static () => Gen.Int[Registration.Least, Registration.Greatest].Sample(
            static room =>
            {
                FontIcon icon = new() { Glyph = "A" };
                using ControlHost host = new(icon);
                icon.Measure(new(room, room));
                var measured = icon.DesiredSize;
                using global::Avalonia.Media.Imaging.RenderTargetBitmap bitmap = new(new PixelSize(room, room));
                bitmap.Render(icon);
                return measured.Width <= room && measured.Height <= room;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
