// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.NamedColors;

/// <summary>A base for a color table of your own. Override <see cref="GetAllColors"/> to supply its colors.</summary>
public class NamedColorsBase : INamedColors
{
    /// <summary>Gets every color of the table. The base table holds none.</summary>
    /// <returns>An array of the colors.</returns>
    public virtual Color[] GetAllColors() => [];

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    Color[] INamedColors.GetAllColors() => GetAllColors();
}
