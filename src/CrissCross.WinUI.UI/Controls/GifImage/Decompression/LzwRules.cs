// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Controls.Decompression;
#endif

/// <summary>What this library does with data the shared LZW decoder cannot decode.</summary>
internal static class LzwRules
{
    /// <summary>The largest starting code size a GIF of eight-bit indices can use.</summary>
    private const int MaximumCodeSize = 8;

    /// <summary>Refuses a starting code size no GIF can use.</summary>
    /// <param name="codeSize">The code size from the GIF frame, in bits.</param>
    /// <exception cref="GifDecoderException">The code size is not from 1 to 8.</exception>
    internal static void RequireCodeSize(int codeSize)
    {
        if (codeSize is >= 1 and <= MaximumCodeSize)
        {
            return;
        }

        throw new GifDecoderException($"Invalid LZW code size: {codeSize}");
    }

    /// <summary>Handles a code named before it is defined: the data is damaged, so decoding stops there.</summary>
    /// <param name="code">The code that was read.</param>
    /// <returns>False, so that decoding stops and keeps what it has.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool ContinueAfterUndefinedCode(int code) => false;
}
