// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>One drawn use of a message box.</summary>
/// <param name="Count">The number of custom buttons.</param>
/// <param name="Press">Picks the button that is pressed.</param>
/// <param name="Command">Picks the command that is run.</param>
/// <param name="Retemplate">Whether the box is given its template again.</param>
[System.Diagnostics.DebuggerDisplay("MessageBoxDraw: {ToString(),nq}")]
internal readonly record struct MessageBoxDraw(int Count, int Press, int Command, bool Retemplate);
