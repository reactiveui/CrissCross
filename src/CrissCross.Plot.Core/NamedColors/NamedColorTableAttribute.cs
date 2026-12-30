// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot.NamedColors;

/// <summary>Marks a partial class whose public static colors the source generator lists at compile time.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
internal sealed class NamedColorTableAttribute : Attribute
{
    /// <summary>Initializes a new instance of the <see cref="NamedColorTableAttribute"/> class for a table that declares its own colors.</summary>
    public NamedColorTableAttribute()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="NamedColorTableAttribute"/> class for a table that shows another table's colors.</summary>
    /// <param name="source">The class whose colors are forwarded.</param>
    public NamedColorTableAttribute(Type source) => Source = source;

    /// <summary>Gets the class whose colors are forwarded, or null.</summary>
    public Type? Source { get; }
}
