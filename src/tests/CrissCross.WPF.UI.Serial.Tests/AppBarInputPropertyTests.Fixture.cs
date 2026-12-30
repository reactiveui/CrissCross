// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF;
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF;
using CrissCross.WPF.UI;
#endif
#if REACTIVELIST_REACTIVE
using Grid = CrissCross.Reactive.WPF.UI.Controls.Grid;
#else
using Grid = CrissCross.WPF.UI.Controls.Grid;
#endif
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What the parallel and the serial checks of the class both use.</summary>
public sealed partial class AppBarInputPropertyTests
{
    /// <summary>The name of the part of a window's template that grows when its bar opens.</summary>
    private const string BarPart = "BottomAppBar";
}
