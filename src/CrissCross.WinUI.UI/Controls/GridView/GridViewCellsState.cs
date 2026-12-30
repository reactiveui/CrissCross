// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>What a row presenter observes and whether it is measuring.</summary>
internal readonly record struct GridViewCellsState
{
    /// <summary>Gets the view whose header settings are observed.</summary>
    internal GridView? ObservedView { get; init; }

    /// <summary>Gets the collection whose changes are observed.</summary>
    internal GridViewColumnCollection? ObservedCollection { get; init; }

    /// <summary>Gets the columns whose changes are observed.</summary>
    internal GridViewColumn[]? ObservedColumns { get; init; }

    /// <summary>Gets a value indicating whether a measure pass is running.</summary>
    internal bool IsMeasuring { get; init; }
}
