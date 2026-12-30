// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="PickerControlBase"/> that change.</summary>
internal readonly record struct PickerControlBaseState
{
    /// <summary>Gets the last reported color, used to report each color once.</summary>
    internal Windows.UI.Color ReportedColor { get; init; }
}
