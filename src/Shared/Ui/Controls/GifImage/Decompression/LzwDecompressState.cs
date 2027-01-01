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
/// <param name="Entries">The bytes each code stands for, or <see langword="null"/> once the stream is disposed.</param>
/// <param name="Given">The bytes of the preceding data code given to the caller when the rest did not fit, or 0 when all were.</param>
/// <param name="Reader">The position in the packed codes.</param>
/// <param name="Table">How full the code table is.</param>
/// <param name="PreviousCode">The preceding data code, or -1 before the first data code or after a table reset.</param>
/// <param name="EndOfStream">Whether decoding reached the stop code or the end of the data.</param>
internal readonly record struct LzwDecompressState(
    LzwEntry[]? Entries,
    int Given,
    BitReader Reader,
    CodeTableState Table,
    int PreviousCode,
    bool EndOfStream);
