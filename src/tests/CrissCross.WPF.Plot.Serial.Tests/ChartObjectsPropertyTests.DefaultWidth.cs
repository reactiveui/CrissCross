// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot;
using CsCheck;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the series settings over generated input.</summary>
public sealed partial class ChartObjectsPropertyTests
{
    /// <summary>The default line width.</summary>
    private const double DefaultWidth = 3;
}
