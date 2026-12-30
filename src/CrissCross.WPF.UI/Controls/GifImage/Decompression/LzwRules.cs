// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <summary>What this library does with data the shared LZW decoder cannot decode.</summary>
internal static class LzwRules
{
    /// <summary>The largest starting code size that leaves room for the control codes.</summary>
    private const int MaximumCodeSize = 11;

    /// <summary>Refuses a starting code size the code table cannot hold.</summary>
    /// <param name="codeSize">The code size from the GIF frame, in bits.</param>
    /// <exception cref="ArgumentOutOfRangeException">The code size is not from 1 to 11.</exception>
    internal static void RequireCodeSize(int codeSize)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegativeOrZero(codeSize);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(codeSize, MaximumCodeSize);
    }

    /// <summary>Handles a code named before it is defined: the data is damaged.</summary>
    /// <param name="code">The code that was read.</param>
    /// <returns>Never returns.</returns>
    /// <exception cref="InvalidDataException">Always.</exception>
    internal static bool ContinueAfterUndefinedCode(int code) =>
        throw new InvalidDataException($"The GIF image data names the code {code} before it is defined.");
}
