// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>DisposeStopsFollowingThePointer</c> and the tests like it compare: unmoved and is disposed.</summary>
/// <param name="Unmoved">The unmoved.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("UnmovedAndIsDisposed: {ToString(),nq}")]
internal readonly record struct UnmovedAndIsDisposed(Coordinates Unmoved, bool IsDisposed);
