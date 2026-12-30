// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Input;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using Windows.System;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Appearance;
#else
using CrissCross.WinUI.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="NumberPad"/> that change.</summary>
internal readonly record struct NumberPadState
{
    /// <summary>Gets the template part with the keys.</summary>
    internal FrameworkElement? Pad { get; init; }

    /// <summary>Gets the template part that covers the window behind the keys.</summary>
    internal FrameworkElement? Mask { get; init; }

    /// <summary>Gets the template part that shows the number.</summary>
    internal ContentPresenter? ValueHost { get; init; }

    /// <summary>Gets the template part that shows the unit.</summary>
    internal ContentPresenter? UnitHost { get; init; }

    /// <summary>Gets the template part that accepts the number.</summary>
    internal Control? AcceptButton { get; init; }

    /// <summary>Gets the text of the number, with any sign and separator.</summary>
    internal string Entry { get; init; }

    /// <summary>Gets a value indicating whether the user has entered nothing yet. The first digit then replaces the number that the pad started with.</summary>
    internal bool IsNewEntry { get; init; }
}
