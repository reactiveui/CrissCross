// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.Interactivity;

/// <summary>Represents a physical button on a mouse.</summary>
/// <param name="Name">The name of the mouse button.</param>
[System.Diagnostics.DebuggerDisplay("MouseButton: {Name}")]
public readonly record struct MouseButton(string Name)
{
    /// <summary>Gets the button's name, which action descriptions show to people.</summary>
    /// <returns>The name.</returns>
    public override string ToString() => Name;
}
