// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>What <c>Run</c> and the tests like it compare: received and errors.</summary>
/// <param name="Received">The received.</param>
/// <param name="Errors">The errors.</param>
[System.Diagnostics.DebuggerDisplay("ReceivedAndErrors: {ToString(),nq}")]
internal readonly record struct ReceivedAndErrors(List<ReactivePlotUpdate> Received, int Errors);
