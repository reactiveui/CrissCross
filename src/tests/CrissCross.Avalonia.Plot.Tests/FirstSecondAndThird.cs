// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>UiOptionsKeepTheirValues</c> and the tests like it compare: first, second and third.</summary>
/// <param name="First">The first.</param>
/// <param name="Second">The second.</param>
/// <param name="Third">The third.</param>
[System.Diagnostics.DebuggerDisplay("FirstSecondAndThird: {ToString(),nq}")]
internal readonly record struct FirstSecondAndThird(bool First, bool Second, bool Third);
