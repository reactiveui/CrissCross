// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="ContentDialog"/> that change.</summary>
internal readonly record struct ContentDialogState
{
    /// <summary>Gets the body of the dialog.</summary>
    internal FrameworkElement? Dialog { get; init; }

    /// <summary>Gets the buttons of the dialog.</summary>
    internal DialogButtons? Buttons { get; init; }
}
