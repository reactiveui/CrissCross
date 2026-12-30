// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="RootLayout">The single layout child, created when the arc first needs it.</param>
/// <param name="IsLargeArc">Whether the larger arc sweep is selected.</param>
internal readonly record struct ArcState(
    System.Windows.Controls.Viewbox? RootLayout,
    bool IsLargeArc);
