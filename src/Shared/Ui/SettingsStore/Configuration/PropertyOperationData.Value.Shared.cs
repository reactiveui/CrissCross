// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <summary>Describes a property value before the settings store saves or restores it.</summary>
/// <param name="Property">The storage name of the tracked property.</param>
/// <param name="Value">The property value that the operation will save or restore.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PropertyOperationData"/> class.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial record PropertyOperationData(string Property, object? Value)
;
