// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using NativeButtons = CrissCross.Reactive.WinUI.UI.MessageBoxButton;
#elif CRISSCROSS_WINUI
using NativeButtons = CrissCross.WinUI.UI.MessageBoxButton;
#else
using NativeButtons = System.Windows.MessageBoxButton;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>What a view model asks a standard message box to show.</summary>
/// <param name="Message">The text, which may use BBCode.</param>
/// <param name="Title">The heading.</param>
/// <param name="Buttons">The buttons to offer.</param>
[System.Diagnostics.DebuggerDisplay("{Title}: {Message}")]
public sealed record StandardMessageBoxRequest(
    string Message,
    string Title,
    NativeButtons Buttons);
