// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.FontResolvers;

/// <summary>Turns the bold and italic flags of older calls into font style values.</summary>
internal static class LegacyFontStyle
{
    /// <summary>Gets the weight a bold flag asks for.</summary>
    /// <param name="bold">Whether the font is bold.</param>
    /// <returns>The weight.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FontWeight ToWeight(bool bold) => bold ? FontWeight.Bold : FontWeight.Normal;

    /// <summary>Gets the slant an italic flag asks for.</summary>
    /// <param name="italic">Whether the font is italic.</param>
    /// <returns>The slant.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static FontSlant ToSlant(bool italic) => italic ? FontSlant.Italic : FontSlant.Upright;
}
