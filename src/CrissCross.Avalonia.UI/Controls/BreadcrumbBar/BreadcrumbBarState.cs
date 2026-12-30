// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What changes in a <see cref="BreadcrumbBar"/>.</summary>
/// <param name="HostName">The name of the navigation host, or <see langword="null"/> before <see cref="BreadcrumbBar.SetupNavigation"/> is called.</param>
internal readonly record struct BreadcrumbBarState(string? HostName);
