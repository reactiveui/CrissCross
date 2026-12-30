// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>What changes in a <see cref="NavigationService"/>.</summary>
/// <param name="NavigationControl">The control that navigates, once set.</param>
/// <param name="PageService">The page service, once set.</param>
internal readonly record struct NavigationServiceState(INavigationView? NavigationControl, IPageService? PageService);
