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

/// <summary>What a snackbar service was asked to show.</summary>
/// <param name="Title">The title.</param>
/// <param name="Message">The message.</param>
/// <param name="Appearance">The appearance.</param>
/// <param name="Timeout">The time it is shown.</param>
[System.Diagnostics.DebuggerDisplay("ShownSnackbar: {ToString(),nq}")]
internal readonly record struct ShownSnackbar(string Title, string Message, ControlAppearance Appearance, TimeSpan Timeout);
