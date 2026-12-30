// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>One row of the table of styled properties.</summary>
/// <param name="Property">The registration.</param>
/// <param name="Owner">The control registering it.</param>
/// <param name="Create">Makes a new control.</param>
/// <param name="Read">Reads the property through its CLR property.</param>
/// <param name="Default">How the value of a new control is written.</param>
/// <param name="Remeasures">Whether a change asks for a new measure, or nothing when it cannot be set.</param>
internal sealed record StyledPropertyRow(
    AvaloniaProperty Property,
    Type Owner,
    Func<AvaloniaObject> Create,
    Func<AvaloniaObject, object?> Read,
    string? Default,
    bool? Remeasures);
