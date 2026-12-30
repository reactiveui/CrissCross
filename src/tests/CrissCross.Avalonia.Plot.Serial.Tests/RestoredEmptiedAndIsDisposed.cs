// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>ClearMethodsEmptyTheirCollections</c> and the tests like it compare: restored, emptied and is disposed.</summary>
/// <param name="Restored">The restored.</param>
/// <param name="Emptied">The emptied.</param>
/// <param name="IsDisposed">The is disposed.</param>
[System.Diagnostics.DebuggerDisplay("RestoredEmptiedAndIsDisposed: {ToString(),nq}")]
internal readonly record struct RestoredEmptiedAndIsDisposed(bool Restored, int Emptied, bool IsDisposed);
