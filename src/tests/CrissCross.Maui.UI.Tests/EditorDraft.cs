// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>The values the editors of a property grid are made with.</summary>
/// <param name="Word">The text value.</param>
/// <param name="Choice">The chosen option.</param>
/// <param name="Flag">The check box value.</param>
/// <param name="Days">The number of days.</param>
/// <param name="Allowed">Whether the setter may run.</param>
[System.Diagnostics.DebuggerDisplay("EditorDraft: {Word}")]
internal readonly record struct EditorDraft(string Word, string Choice, object? Flag, int Days, bool Allowed);
