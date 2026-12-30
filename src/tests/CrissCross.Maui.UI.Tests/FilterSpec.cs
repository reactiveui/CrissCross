// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>A filter a search state is made with.</summary>
/// <param name="Text">The label.</param>
/// <param name="Removable">Whether the user may remove it.</param>
[System.Diagnostics.DebuggerDisplay("FilterSpec: {Text}")]
internal readonly record struct FilterSpec(string Text, bool Removable);
