// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Maui;
#else
using CrissCross.Maui;
#endif

namespace CrissCross.Maui.Tests;

/// <summary>A shell in a window, and the animation flag of each platform navigation it asked for.</summary>
/// <param name="Shell">The shell.</param>
/// <param name="Animated">The recorded animation flags, oldest first.</param>
[System.Diagnostics.DebuggerDisplay("ShownShell: {Shell}")]
internal readonly record struct ShownShell(NavigationShell Shell, List<bool> Animated);
