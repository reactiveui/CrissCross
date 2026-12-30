// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decoding;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
namespace CrissCross.WPF.UI.Controls.Decoding;
#endif

/// <summary>The row order of a GIF frame that stores its rows in four passes.</summary>
internal static class GifInterlace
{
    /// <summary>The first row and the row step of each pass.</summary>
    private static readonly InterlacePass[] Passes = [new(0, 8), new(4, 8), new(2, 4), new(1, 2)];

    /// <summary>Maps stored rows to display rows.</summary>
    /// <param name="height">The height of the frame, also when only part of it fits the canvas.</param>
    /// <returns>The display row of each stored row.</returns>
    internal static int[] GetRows(int height)
    {
        var rows = new int[height];
        var stored = 0;
        foreach (var (start, step) in Passes)
        {
            for (var row = start; row < height; row += step)
            {
                rows[stored] = row;
                stored++;
            }
        }

        return rows;
    }
}
