// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if PLOT_AVALONIA
using Avalonia.Threading;
using Grid = Avalonia.Controls.Grid;
#elif PLOT_WINUI
using Grid = Microsoft.UI.Xaml.Controls.Grid;
#else
using Grid = System.Windows.Controls.Grid;
#endif

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Compares what the binder hands to its adapters with plain models of retention, batching and checking.</summary>
public sealed partial class ReactivePlotBinderPropertyTests
{
    /// <summary>The series name.</summary>
    private const string Name = "Series";

    /// <summary>The largest generated batch.</summary>
    private const int LargestBatch = 5;
}
