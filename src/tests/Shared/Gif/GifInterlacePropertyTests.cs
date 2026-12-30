// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Linq;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls.Decoding;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls.Decoding;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the row order of interlaced GIF frames.</summary>
public sealed class GifInterlacePropertyTests
{
    /// <summary>The tallest generated frame.</summary>
    private const int Tallest = 200;

    /// <summary>Every row of a frame is drawn exactly once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetRows_IsAPermutationOfTheRows() =>
        await Assert.That(static () => Gen.Int[0, Tallest].Sample(static height =>
            GifInterlace.GetRows(height).Order().SequenceEqual(Enumerable.Range(0, height)))).ThrowsNothing();
}
