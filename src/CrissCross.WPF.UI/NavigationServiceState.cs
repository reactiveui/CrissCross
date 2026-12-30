// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="NavigationControl">Control representing navigation.</param>
/// <param name="PageService">Locally attached page service.</param>
internal readonly record struct NavigationServiceState(
    INavigationView? NavigationControl,
    IPageService? PageService);
