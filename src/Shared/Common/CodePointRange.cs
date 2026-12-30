// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#elif CRISSCROSS_AVALONIA
namespace CrissCross.Avalonia.UI.Controls;
#elif CRISSCROSS_MAUI && REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#elif CRISSCROSS_MAUI
namespace CrissCross.Maui.UI.Controls;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A run of Unicode code points that includes both of its ends.</summary>
/// <param name="Start">The first code point.</param>
/// <param name="End">The last code point.</param>
internal readonly record struct CodePointRange(int Start, int End)
{
    /// <summary>Determines whether a code point is in the range.</summary>
    /// <param name="codePoint">The code point.</param>
    /// <returns>True when it is in the range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool Contains(int codePoint) => codePoint >= Start && codePoint <= End;
}
