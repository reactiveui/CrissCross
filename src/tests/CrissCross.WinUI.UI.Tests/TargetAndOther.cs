// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Microsoft.UI.Xaml.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>AnimateInDesignModeAttachedValueIsReadBack</c> and the tests like it compare: target and other.</summary>
/// <param name="Target">The target.</param>
/// <param name="Other">The other.</param>
[System.Diagnostics.DebuggerDisplay("TargetAndOther: {ToString(),nq}")]
internal readonly record struct TargetAndOther(Canvas Target, Canvas Other);
