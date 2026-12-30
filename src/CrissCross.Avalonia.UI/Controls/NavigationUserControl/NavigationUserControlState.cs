// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What changes in a <see cref="NavigationUserControl"/>.</summary>
/// <param name="HostName">The name of the navigation host, or null if no name has been set or chosen.</param>
/// <param name="IsUpdatingContent">True while the control is changing its own content, so that the change is not handled again.</param>
internal readonly record struct NavigationUserControlState(string? HostName, bool IsUpdatingContent);
