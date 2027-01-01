// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>What changes as a date and time range picker is used.</summary>
/// <param name="ApplyHandler">The weak handler on the apply command, or <see langword="null"/> when none is attached.</param>
/// <param name="IsUnloaded">Whether the control is unloaded.</param>
/// <param name="IsApplyingState">Whether a range is being shown in the inputs.</param>
/// <param name="IsStoringInputs">Whether the inputs are being stored as the range.</param>
/// <param name="Draft">The range the control shows, built once for each change of the inputs.</param>
internal readonly record struct RangePickerState(EventHandler? ApplyHandler, bool IsUnloaded, bool IsApplyingState, bool IsStoringInputs, DateTimeRange? Draft);
