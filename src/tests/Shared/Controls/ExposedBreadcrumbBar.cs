// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using BreadcrumbBar = CrissCross.Reactive.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using BreadcrumbBar = CrissCross.WinUI.UI.Controls.BreadcrumbBar;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using System.Windows;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A breadcrumb bar that lets the tests reach its protected members.</summary>
[DebuggerDisplay("ExposedBreadcrumbBar: {Items.Count} items")]
public sealed class ExposedBreadcrumbBar : BreadcrumbBar
{
    /// <summary>Reports a click.</summary>
    /// <param name="item">The clicked item.</param>
    /// <param name="index">The position of the item.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ExposedOnItemClicked(object item, int index) => OnItemClicked(item, index);

    /// <summary>Asks whether an item is its own container.</summary>
    /// <param name="item">The item.</param>
    /// <returns>True when it is.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool ExposedIsOwnContainer(object item) => IsItemItsOwnContainerOverride(item);

    /// <summary>Creates a container.</summary>
    /// <returns>The container.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal DependencyObject ExposedContainer() => GetContainerForItemOverride();
}
