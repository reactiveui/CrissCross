// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>One saved setting of a compiled type.</summary>
/// <param name="Name">The property name.</param>
/// <param name="Type">The property type.</param>
/// <param name="HasDefault">Whether it declares a default.</param>
/// <param name="DefaultValue">The declared default.</param>
/// <param name="DefaultFits">Whether the default already has the property's type.</param>
/// <param name="Read">Reads the property directly.</param>
[System.Diagnostics.DebuggerDisplay("GeneratedSetting: {Name}")]
public sealed record GeneratedSetting(string Name, Type Type, bool HasDefault, object? DefaultValue, bool DefaultFits, Func<object, object?> Read)
{
    /// <summary>Describes a setting of a known type.</summary>
    /// <typeparam name="T">The property type.</typeparam>
    /// <param name="name">The property name.</param>
    /// <param name="declared">The attribute the property declares, or <see langword="null"/>.</param>
    /// <param name="read">Reads the property directly.</param>
    /// <returns>The setting.</returns>
    public static GeneratedSetting Of<T>(string name, DefaultValueAttribute? declared, Func<object, T> read) =>
        new(name, typeof(T), declared is not null, declared?.Value, declared?.Value is T, target => read(target));
}
