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

/// <summary>The bytes one code stands for: those of an earlier code, and one more.</summary>
/// <param name="Previous">The earlier code. It means nothing when the code stands for one byte.</param>
/// <param name="Length">The number of bytes.</param>
/// <param name="First">The first byte.</param>
/// <param name="Last">The last byte.</param>
internal readonly record struct LzwEntry(ushort Previous, ushort Length, byte First, byte Last);
