// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>The generated arguments of one model based call.</summary>
/// <param name="Count">How many items.</param>
/// <param name="Axis">A Y axis, or a second number.</param>
/// <param name="Flag">A choice.</param>
internal readonly record struct CallArguments(int Count, int Axis, bool Flag);
