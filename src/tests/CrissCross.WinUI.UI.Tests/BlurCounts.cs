// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The number of blur layers and of copies inside them.</summary>
/// <param name="Layers">The layers.</param>
/// <param name="Copies">The copies inside the content.</param>
[System.Diagnostics.DebuggerDisplay("BlurCounts: {ToString(),nq}")]
internal readonly record struct BlurCounts(int Layers, int Copies);
