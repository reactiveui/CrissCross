// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

namespace RichTextBoxParity.WpfDemo;

/// <summary>What a toolbar button does.</summary>
/// <param name="Command">The editor command, or null when the button has none.</param>
/// <param name="Name">The name written to the log.</param>
/// <param name="IsReset">Whether the button resets the text.</param>
[System.Diagnostics.DebuggerDisplay("ToolbarAction: {Name}")]
internal readonly record struct ToolbarAction(RoutedCommand? Command, string Name, bool IsReset);
