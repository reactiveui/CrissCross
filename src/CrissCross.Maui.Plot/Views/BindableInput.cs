// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui.Plot;
#else
namespace CrissCross.Maui.Plot;
#endif

/// <summary>How one bindable input of the chart is applied.</summary>
/// <param name="IsSource">Whether the input owns subscriptions, and is applied again after a new attach.</param>
/// <param name="Apply">Applies the input to a chart.</param>
[System.Diagnostics.DebuggerDisplay("BindableInput: {ToString(),nq}")]
internal readonly record struct BindableInput(bool IsSource, Action<LiveChart> Apply);
