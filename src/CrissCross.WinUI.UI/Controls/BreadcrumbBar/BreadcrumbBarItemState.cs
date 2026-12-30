// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="BreadcrumbBarItem"/> that change.</summary>
internal readonly record struct BreadcrumbBarItemState
{
    /// <summary>Gets the button of the applied template.</summary>
    internal Microsoft.UI.Xaml.Controls.Button? Button { get; init; }

    /// <summary>Gets the bar that shows this item, or null before the bar adds it.</summary>
    internal BreadcrumbBar? Owner { get; init; }
}
