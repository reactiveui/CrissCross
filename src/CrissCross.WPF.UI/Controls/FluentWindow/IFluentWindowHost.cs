// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Shell;
#if REACTIVELIST_REACTIVE
using ApplicationTheme = CrissCross.Reactive.WPF.UI.Appearance.ApplicationTheme;
#else
using ApplicationTheme = CrissCross.WPF.UI.Appearance.ApplicationTheme;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>What <see cref="FluentWindows"/> needs from a window.</summary>
internal interface IFluentWindowHost : IFluentWindow
{
    /// <summary>Applies a new corner preference.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    void ChangeCornerPreference(WindowCornerPreference oldValue, WindowCornerPreference newValue);

    /// <summary>Applies a new backdrop.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    void ChangeBackdropType(WindowBackdropType oldValue, WindowBackdropType newValue);

    /// <summary>Applies a new title bar choice.</summary>
    /// <param name="oldValue">The old value.</param>
    /// <param name="newValue">The new value.</param>
    void ChangeExtendsContentIntoTitleBar(bool oldValue, bool newValue);
}
