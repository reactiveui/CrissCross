// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A virtualizing items control that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedItemsControl: {CacheLengthUnit}")]
public sealed class ExposedItemsControl : VirtualizingItemsControl
{
    /// <summary>Runs the initialization.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnInitialized() => OnInitialized(EventArgs.Empty);
}
