// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A date and the kind it is given.</summary>
/// <param name="Date">The date.</param>
/// <param name="Kind">The kind.</param>
[System.Diagnostics.DebuggerDisplay("DateAndKind: {ToString(),nq}")]
internal readonly record struct DateAndKind(DateTime Date, DateTimeKind Kind);
