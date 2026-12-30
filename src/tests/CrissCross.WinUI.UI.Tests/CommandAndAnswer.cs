// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A command of a message box and the answer it gives.</summary>
/// <param name="Command">The command.</param>
/// <param name="Answer">The answer.</param>
[System.Diagnostics.DebuggerDisplay("CommandAndAnswer: {ToString(),nq}")]
internal readonly record struct CommandAndAnswer(ICommand Command, MessageBoxResult Answer);
