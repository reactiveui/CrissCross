// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <summary>Where decoding has got to.</summary>
/// <param name="RemainingBytes">Decoded bytes that did not fit in the caller's last read request.</param>
/// <param name="Reader">The position in the packed codes.</param>
/// <param name="Table">How full the code table is.</param>
/// <param name="PreviousCode">The preceding data code, or -1 before the first data code or after a table reset.</param>
/// <param name="EndOfStream">Whether decoding reached the stop code or the end of the data.</param>
internal readonly record struct LzwDecompressState(
    byte[]? RemainingBytes,
    BitReader Reader,
    CodeTableState Table,
    int PreviousCode,
    bool EndOfStream);
