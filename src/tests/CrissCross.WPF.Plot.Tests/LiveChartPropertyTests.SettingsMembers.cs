// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Threading;
using CrissCross.Plot;
using CrissCross.Plot.Shared.Tests;
using CsCheck;
using ReactiveUI.Primitives.Signals;
#if REACTIVE_SHIM
using AppBarButton = CrissCross.Reactive.WPF.UI.Controls.AppBarButton;
#else
using AppBarButton = CrissCross.WPF.UI.Controls.AppBarButton;
#endif

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks what the settings popup of the live chart offers and what its editors and actions change.</summary>
public sealed partial class LiveChartPropertyTests
{
    /// <summary>The largest generated axis limit or point count.</summary>
    private const int LargestForSettings = 1000;
}
