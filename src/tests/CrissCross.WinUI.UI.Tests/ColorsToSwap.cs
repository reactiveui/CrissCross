// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Two colours of a picker and the number of times they are swapped.</summary>
/// <param name="First">The main colour.</param>
/// <param name="Second">The second colour.</param>
/// <param name="Swaps">The number of swaps.</param>
internal readonly record struct ColorsToSwap(Windows.UI.Color First, Windows.UI.Color Second, int Swaps);
