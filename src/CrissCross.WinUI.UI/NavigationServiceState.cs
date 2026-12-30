// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="NavigationService"/> that change.</summary>
internal readonly record struct NavigationServiceState
{
    /// <summary>Gets the control that represents navigation.</summary>
    internal INavigationView? NavigationControl { get; init; }

    /// <summary>Gets the locally attached page service.</summary>
    internal IPageService? PageService { get; init; }
}
