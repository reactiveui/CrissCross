// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Storage;
#else
namespace CrissCross.Avalonia.UI.Storage;
#endif

/// <summary>
/// The types that a settings file may name. A file is data from outside the application, so a type that it names is created only when
/// the application already knows it.
/// </summary>
internal sealed class StoredTypes
{
    /// <summary>The parts of a type name that change between builds and runtimes, including the names of the core library.</summary>
    private static readonly string[] VariableParts =
        [", Version=", ", Culture=", ", PublicKeyToken=", ", System.Private.CoreLib", ", mscorlib"];

    /// <summary>The known types by their names without the parts that vary.</summary>
    private readonly ConcurrentDictionary<string, Type> _types = new(StringComparer.Ordinal);

    /// <summary>The shortened name of each type, so that a save does not shorten the same name again.</summary>
    private readonly ConcurrentDictionary<Type, string> _names = new();

    /// <summary>Initializes a new instance of the <see cref="StoredTypes"/> class with the plain value types.</summary>
    internal StoredTypes()
    {
        Type[] simple =
        [
            typeof(bool), typeof(char), typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong), typeof(float), typeof(double), typeof(decimal), typeof(string), typeof(DateTime),
            typeof(DateTimeOffset), typeof(DateOnly), typeof(TimeOnly), typeof(TimeSpan), typeof(Guid), typeof(Uri),
            typeof(Version), typeof(IPAddress), typeof(Point), typeof(Size), typeof(Rect), typeof(Thickness), typeof(PixelPoint),
            typeof(PixelSize), typeof(GridLength), typeof(WindowState), typeof(CornerRadius), typeof(Color),
        ];
        foreach (var type in simple)
        {
            Add(type);
        }
    }

    /// <summary>Makes a type one that a file may name, and the value type inside it when it is nullable.</summary>
    /// <param name="type">The type.</param>
    internal void Add(Type type)
    {
        var stored = Nullable.GetUnderlyingType(type) ?? type;
        if (_names.TryGetValue(stored, out var known))
        {
            _types[known] = stored;
            return;
        }

        Add(stored.AssemblyQualifiedName, stored);
    }

    /// <summary>Makes a type known by a name. A generic parameter has no name, and no file can mean it.</summary>
    /// <param name="name">The assembly qualified name.</param>
    /// <param name="type">The type.</param>
    internal void Add(string? name, Type type)
    {
        if (name is null)
        {
            return;
        }

        var simple = Simplify(name);
        _types[simple] = type;
        _names[type] = simple;
    }

    /// <summary>Gets the known type that a name in a file means.</summary>
    /// <param name="name">The assembly qualified name.</param>
    /// <returns>The type, or <see langword="null"/> when it is not known.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal Type? Find(string name) => _types.GetValueOrDefault(Simplify(name));

    /// <summary>Removes the parts that vary from a type name, including those of its type arguments.</summary>
    /// <param name="name">The assembly qualified name.</param>
    /// <returns>The name of the types and their assemblies.</returns>
    private static string Simplify(string name)
    {
        var simple = new StringBuilder(name.Length);
        var index = 0;
        while (index < name.Length)
        {
            if (name[index] == ',' && StartsVariablePart(name.AsSpan(index)))
            {
                var end = name.AsSpan(index + 1).IndexOfAny(',', ']');
                index = end < 0 ? name.Length : index + 1 + end;
                continue;
            }

            _ = simple.Append(name[index]);
            index++;
        }

        return simple.ToString();
    }

    /// <summary>Determines whether text starts with a part that varies.</summary>
    /// <param name="text">The text.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool StartsVariablePart(ReadOnlySpan<char> text)
    {
        foreach (var part in VariableParts)
        {
            if (text.StartsWith(part, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
