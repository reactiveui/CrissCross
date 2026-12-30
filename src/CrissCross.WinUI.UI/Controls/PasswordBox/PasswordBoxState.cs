// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using ReactiveUI;
using NativePasswordBox = Microsoft.UI.Xaml.Controls.PasswordBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="PasswordBox"/> that change.</summary>
internal readonly record struct PasswordBoxState
{
    /// <summary>Gets the input that edits the password.</summary>
    internal NativePasswordBox? Input { get; init; }

    /// <summary>Gets the icon of the reveal button.</summary>
    internal SymbolIcon? RevealIcon { get; init; }

    /// <summary>Gets a value indicating whether the pointer is over the control.</summary>
    internal bool IsPointerOver { get; init; }
}
