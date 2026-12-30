// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>CodePointRange</c>.</summary>
public sealed class CodePointRangePropertyTests
{
    /// <summary>Verifies a range holds both of its ends and everything between, and nothing outside.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Contains_IncludesBothEnds()
    {
        const int LastCodePoint = 0x10FFFF;
        const int LongestRange = 0x1000;
        const int Halves = 2;
        Gen.Select(Gen.Int[1, LastCodePoint], Gen.Int[0, LongestRange], Drawn.Of).Sample(static (start, length) =>
        {
            var range = new CodePointRange(start, start + length);
            return range.Contains(start)
                && range.Contains(start + length)
                && range.Contains(start + (length / Halves))
                && !range.Contains(start - 1)
                && !range.Contains(start + length + 1);
        });

        await Task.CompletedTask;
    }
}
