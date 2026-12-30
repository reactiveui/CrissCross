// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>ApplyThenDisposeLeavesNothingBehind</c> and the tests like it compare: action, count and flag.</summary>
/// <param name="Action">The action.</param>
/// <param name="Count">The count.</param>
/// <param name="Flag">The flag.</param>
[System.Diagnostics.DebuggerDisplay("ActionCountAndFlag: {ToString(),nq}")]
internal readonly record struct ActionCountAndFlag(AvaloniaReactivePlotAdapterPropertyTests.Act Action, int Count, bool Flag);
