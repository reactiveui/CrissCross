// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WinUI.Benchmarks;

/// <summary>A view model with nothing to do, so that navigation itself is measured.</summary>
[System.Diagnostics.DebuggerDisplay("BenchmarkViewModel: {Name}")]
public sealed class BenchmarkViewModel : RxObject;
