// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_MAUI
namespace CrissCross.Maui.Plot.Tests;
#elif PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>A generated update: what it does and the values it carries.</summary>
/// <param name="Kind">What the update does.</param>
/// <param name="Values">The values.</param>
internal readonly record struct GeneratedUpdate(ReactivePlotUpdateKind Kind, double[] Values);
