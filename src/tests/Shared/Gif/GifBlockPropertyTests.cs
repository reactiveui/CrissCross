// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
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

/// <summary>Checks the rules of <c>GifBlock</c>.</summary>
public sealed class GifBlockPropertyTests
{
    /// <summary>A byte that starts no block is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Task ReadAsync_RefusesEveryOtherByte() =>
        Gen.Byte.Where(static value => value is not (0x21 or 0x2C or 0x3B)).SampleAsync(static async value =>
        {
            await using var stream = new MemoryStream([value]);
            try
            {
                _ = await GifBlock.ReadAsync(stream, []);
                return false;
            }
            catch (Exception exception) when (exception.GetType().Name == "UnknownBlockTypeException")
            {
                return true;
            }
        });
}
