// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>A chip or segment a state is made with.</summary>
/// <param name="Text">The label.</param>
/// <param name="Enabled">Whether it can be chosen.</param>
[System.Diagnostics.DebuggerDisplay("EntrySpec: {Text}")]
internal readonly record struct EntrySpec(string Text, bool Enabled);
