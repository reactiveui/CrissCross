// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>What a registered property of a control ought to be.</summary>
/// <param name="Property">The property.</param>
/// <param name="Name">Its registered name.</param>
/// <param name="Owner">The type it is registered to.</param>
/// <param name="Read">Reads it from a new control.</param>
/// <param name="Default">The value a new control has.</param>
[System.Diagnostics.DebuggerDisplay("RegisteredProperty: {Name}")]
internal readonly record struct RegisteredProperty(AvaloniaProperty Property, string Name, Type Owner, Func<object?> Read, object? Default);
