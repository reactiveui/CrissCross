// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if CRISSCROSS_WINUI
using System.Threading;
using System.Windows.Input;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Appearance;
#else
using CrissCross.WinUI.UI.Appearance;
#endif
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
#if REACTIVE_SHIM
using ReactiveUI.Reactive;
#else
using ReactiveUI;
#endif
using Windows.System;
#else
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <content>The members that the WPF and WinUI libraries declare the same way.</content>
public partial class NumberPad
{
    /// <summary>The button that supplies input settings and receives the edited value.</summary>
    private readonly INumberPadButton _owner;

    /// <summary>Prevents a second disposal from closing the keypad again.</summary>
    private int _disposedValue;

    /// <summary>Gets or sets a value indicating whether to hide the overlay behind the keypad.</summary>
    /// <value><c>true</c> to hide the overlay; otherwise, <c>false</c>, the default.</value>
    public bool HideMask
    {
        get => (bool)GetValue(HideMaskProperty);
        set => SetValue(HideMaskProperty, BooleanBoxes.Of(value));
    }

    /// <summary>Stops the limits timer, releases event subscriptions and closes the keypad.</summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}
