// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>What a snackbar service was asked to show.</summary>
/// <param name="Title">The title.</param>
/// <param name="Message">The message.</param>
/// <param name="Appearance">The appearance.</param>
/// <param name="Icon">The icon.</param>
/// <param name="Timeout">How long it shows.</param>
[System.Diagnostics.DebuggerDisplay("ShownSnackbar: {Title}")]
internal readonly record struct ShownSnackbar(string Title, string Message, ControlAppearance Appearance, IIconElement? Icon, TimeSpan Timeout);
