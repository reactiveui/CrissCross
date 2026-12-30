// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Makes one control of a named type.</summary>
/// <param name="Name">The name of the type.</param>
/// <param name="Create">Makes a new control.</param>
[System.Diagnostics.DebuggerDisplay("{Name}")]
public sealed record ControlFactory(string Name, Func<Control> Create)
{
    /// <inheritdoc/>
    public override string ToString() => Name;
}
