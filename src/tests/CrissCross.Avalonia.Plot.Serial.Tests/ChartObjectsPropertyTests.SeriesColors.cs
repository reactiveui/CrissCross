// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the settings of a series.</summary>
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>Line colors, by name and by code.</summary>
    private static readonly Gen<string> Color = Gen.OneOf("Red", "Green", "#0000FF", "#80402010", "nonsense");
}
