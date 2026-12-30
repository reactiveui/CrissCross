// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>ActionIconFollowsTheLabel</c> and the tests like it compare: label and icon.</summary>
/// <param name="Label">The label.</param>
/// <param name="Icon">The icon.</param>
[System.Diagnostics.DebuggerDisplay("LabelAndIcon: {ToString(),nq}")]
internal readonly record struct LabelAndIcon(string Label, AppBarIcons Icon);
