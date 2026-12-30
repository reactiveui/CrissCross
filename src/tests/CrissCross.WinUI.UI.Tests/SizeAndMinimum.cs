// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A smallest size and a size asked of a window.</summary>
/// <param name="MinWidth">The smallest width.</param>
/// <param name="MinHeight">The smallest height.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
internal readonly record struct SizeAndMinimum(int MinWidth, int MinHeight, int Width, int Height);
