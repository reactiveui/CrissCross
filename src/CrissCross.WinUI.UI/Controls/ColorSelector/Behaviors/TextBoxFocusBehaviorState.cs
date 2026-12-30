// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Behaviors;
#else
namespace CrissCross.WinUI.UI.Behaviors;
#endif

/// <summary>The values of a <see cref="TextBoxFocusBehavior"/> that change.</summary>
internal readonly record struct TextBoxFocusBehaviorState
{
    /// <summary>Gets the text box that uses the behavior.</summary>
    internal NativeTextBox? TextBox { get; init; }

    /// <summary>Gets a value indicating whether the current click gave focus to the text box, so that its end selects the text.</summary>
    internal bool IsFocusClick { get; init; }
}
