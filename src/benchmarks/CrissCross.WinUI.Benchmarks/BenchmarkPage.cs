// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.Benchmarks;

/// <summary>A page with nothing to draw.</summary>
[System.Diagnostics.DebuggerDisplay("BenchmarkPage: {ViewModel}")]
public sealed partial class BenchmarkPage : UserControl, IViewFor
{
    /// <inheritdoc/>
    public object? ViewModel { get; set; }
}
