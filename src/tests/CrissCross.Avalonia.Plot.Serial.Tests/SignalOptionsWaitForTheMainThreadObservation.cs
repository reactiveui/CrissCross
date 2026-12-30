// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>SignalOptionsWaitForTheMainThread</c> and the tests like it compare: before and holds.</summary>
/// <param name="Before">The before.</param>
/// <param name="Holds">The holds.</param>
[System.Diagnostics.DebuggerDisplay("SignalOptionsWaitForTheMainThreadObservation: {ToString(),nq}")]
internal readonly record struct SignalOptionsWaitForTheMainThreadObservation(bool Before, bool Holds);
