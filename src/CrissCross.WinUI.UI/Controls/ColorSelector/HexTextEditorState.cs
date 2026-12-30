// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of a <see cref="HexTextEditor"/> that change.</summary>
internal readonly record struct HexTextEditorState
{
    /// <summary>Gets the text box in the current template.</summary>
    internal NativeTextBox? TextBox { get; init; }

    /// <summary>Gets the color to show.</summary>
    internal Color Color { get; init; }

    /// <summary>Gets a value indicating whether the user is typing the color, so that the text must stay as it is.</summary>
    internal bool IsTyping { get; init; }
}
