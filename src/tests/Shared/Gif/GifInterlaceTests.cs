// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the row order of interlaced GIF frames.</summary>
public sealed class GifInterlaceTests
{
    /// <summary>The passes start at rows 0, 4, 2 and 1.</summary>
    /// <param name="height">The number of rows.</param>
    /// <param name="expected">The expected order.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(0, "")]
    [Arguments(1, "0")]
    [Arguments(3, "0,2,1")]
    [Arguments(10, "0,8,4,2,6,1,3,5,7,9")]
    public async Task GetRows_FollowsThePasses(int height, string expected) =>
        await Assert.That(string.Join(',', GifInterlace.GetRows(height))).IsEqualTo(expected);
}
