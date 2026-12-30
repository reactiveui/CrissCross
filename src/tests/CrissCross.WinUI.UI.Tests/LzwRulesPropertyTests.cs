// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
using CrissCross.Reactive.WinUI.UI.Controls.Decompression;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;
using CrissCross.WinUI.UI.Controls.Decompression;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the rules of <c>LzwRules</c>.</summary>
public sealed class LzwRulesPropertyTests
{
    /// <summary>The largest starting code size accepted.</summary>
    private const int Largest = 8;

    /// <summary>A code size is accepted exactly when it is from 1 to 8.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireCodeSize_AcceptsOneToEight() =>
        await Assert.That(static () => Gen.Int[-300, 300].Sample(static size =>
        {
            var accepted = true;
            try
            {
                LzwRules.RequireCodeSize(size);
            }
            catch (GifDecoderException)
            {
                accepted = false;
            }

            return accepted == size is > 0 and <= Largest;
        })).ThrowsNothing();
}
