// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="GridViewHeaderRowPresenter"/> that change.</summary>
internal readonly record struct GridViewHeaderRowPresenterState
{
    /// <summary>Gets the gap where the dragged column would be dropped.</summary>
    internal int GapIndex { get; init; }

    /// <summary>Gets the column widths of the last layout step. The array is filled again by each step.</summary>
    internal double[] Widths { get; init; }
}
