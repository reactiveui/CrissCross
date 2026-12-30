// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>A value to set on a dependency property.</summary>
/// <param name="Property">The property.</param>
/// <param name="Value">The value.</param>
[System.Diagnostics.DebuggerDisplay("PropertyAssignment: {Property}")]
internal readonly record struct PropertyAssignment(DependencyProperty Property, object Value);
