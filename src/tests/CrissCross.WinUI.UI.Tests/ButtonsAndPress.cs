// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The buttons of a request and the button that is pressed.</summary>
/// <param name="Buttons">The buttons.</param>
/// <param name="Press">The index of the pressed button.</param>
[System.Diagnostics.DebuggerDisplay("ButtonsAndPress: {ToString(),nq}")]
internal readonly record struct ButtonsAndPress(MessageBoxButton Buttons, int Press);
