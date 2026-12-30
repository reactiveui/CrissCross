// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Palettes;

/// <summary>Provides a palette constructed from caller-supplied colors.</summary>
[System.Diagnostics.DebuggerDisplay("Custom: {Colors}")]
public class Custom : IPalette
{
    /// <summary>Initializes a new instance of the <see cref="Custom"/> class from color values.</summary>
    /// <param name="colors">The colors in the palette.</param>
    /// <param name="name">The optional palette name.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Custom(IEnumerable<Color> colors, string? name)
        : this(colors, name, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Custom"/> class from color values.</summary>
    /// <param name="colors">The colors in the palette.</param>
    /// <param name="name">The optional palette name.</param>
    /// <param name="description">The optional palette description.</param>
    public Custom(IEnumerable<Color> colors, string? name, string? description)
    {
        Colors = [.. colors];
        Name = name ?? "unnamed";
        Description = description ?? "no description";
    }

    /// <summary>Initializes a new instance of the <see cref="Custom"/> class from hex color values.</summary>
    /// <param name="hex">The hex color values.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Custom(string[] hex)
        : this(hex, null, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Custom"/> class from hex color values.</summary>
    /// <param name="hex">The hex color values.</param>
    /// <param name="name">The optional palette name.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public Custom(string[] hex, string? name)
        : this(hex, name, null)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="Custom"/> class from hex color values.</summary>
    /// <param name="hex">The hex color values.</param>
    /// <param name="name">The optional palette name.</param>
    /// <param name="description">The optional palette description.</param>
    public Custom(string[] hex, string? name, string? description)
        : this(Color.FromHex(hex), name, description)
    {
    }

    /// <summary>Gets the palette colors.</summary>
    public Color[] Colors { get; }

    /// <summary>Gets the palette name.</summary>
    public string Name { get; }

    /// <summary>Gets the palette description.</summary>
    public string Description { get; }

    /// <summary>Gets the palette color at the specified index, wrapping at the end.</summary>
    /// <param name="index">The color index.</param>
    /// <returns>The color at the requested index.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(int index) => Colors[index % Colors.Length];
}
