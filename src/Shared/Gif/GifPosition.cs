// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Where playback of an animation has got to.</summary>
/// <param name="Current">The index of the frame.</param>
/// <param name="Count">The number of complete passes through the frames.</param>
/// <param name="Elapsed">How long frames have been shown.</param>
/// <param name="IsComplete">Whether playback has reached its limit.</param>
internal readonly record struct GifPosition(int Current, int Count, TimeSpan Elapsed, bool IsComplete);
