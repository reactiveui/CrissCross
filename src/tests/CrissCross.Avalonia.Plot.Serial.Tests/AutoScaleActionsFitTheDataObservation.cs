// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>AutoScaleActionsFitTheData</c> and the tests like it compare: first fitted item, second fitted item and third fitted item.</summary>
/// <param name="FirstFittedItem">The first fitted item.</param>
/// <param name="SecondFittedItem">The second fitted item.</param>
/// <param name="ThirdFittedItem">The third fitted item.</param>
[System.Diagnostics.DebuggerDisplay("AutoScaleActionsFitTheDataObservation: {ToString(),nq}")]
internal readonly record struct AutoScaleActionsFitTheDataObservation(bool FirstFittedItem, bool SecondFittedItem, bool ThirdFittedItem);
