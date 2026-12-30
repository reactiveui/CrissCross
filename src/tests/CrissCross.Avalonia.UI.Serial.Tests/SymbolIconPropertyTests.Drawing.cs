// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Headless;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>The largest font size tried.</summary>
    private const int LargestFont = 40;

    /// <summary>Checks an icon of any size is initialized and draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task OnInitializedAndRender_DrawTheGlyph() =>
        await Assert.That(static () => Gen.Select(Gen.Int[1, LargestFont], Gen.Bool, Drawn.Of).Sample(
            static (size, filled) =>
            {
                SymbolIcon icon = new() { FontSize = size, Filled = filled };
                using ControlHost host = new(icon);
                using var frame = host.Window.CaptureRenderedFrame();
                return icon.IsInitialized && icon.DesiredSize.Width >= 0;
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
