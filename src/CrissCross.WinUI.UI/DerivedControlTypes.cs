// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
using LibraryButton = CrissCross.Reactive.WinUI.UI.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI;
#else
using LibraryButton = CrissCross.WinUI.UI.Controls.Button;

namespace CrissCross.WinUI.UI;
#endif

/// <summary>The subclasses of the library controls that were created, and the XAML type information of each.</summary>
/// <remarks>WinUI treats a type that no metadata provider knows as its framework base, which no themed style targets.</remarks>
internal sealed class DerivedControlTypes
{
    /// <summary>The information of each type.</summary>
    private readonly ConcurrentDictionary<Type, DerivedControlXamlType> _types = new();

    /// <summary>The same information by the name of the type, which is how WinUI asks for it.</summary>
    private readonly ConcurrentDictionary<string, DerivedControlXamlType> _names = new(StringComparer.Ordinal);

    /// <summary>Finds the information of a base type.</summary>
    private readonly Func<Type, IXamlType?> _findBase;

    /// <summary>Initializes a new instance of the <see cref="DerivedControlTypes"/> class.</summary>
    /// <param name="findBase">Finds the information of a base type.</param>
    internal DerivedControlTypes(Func<Type, IXamlType?> findBase) => _findBase = findBase;

    /// <summary>Gets the types of the running application.</summary>
    internal static DerivedControlTypes Shared { get; } = new(FindInApplication);

    /// <summary>Records the type of a control that derives from a library control, and returns the style key of the library control.</summary>
    /// <param name="control">The control.</param>
    /// <param name="libraryType">The library control that the control is, or derives from.</param>
    /// <returns>The library type.</returns>
    internal static Type StyleKey(object control, Type libraryType)
    {
        var type = control.GetType();
        if (type != libraryType)
        {
            Shared.Add(type, libraryType);
        }

        return libraryType;
    }

    /// <summary>Asks an application for the information of a type.</summary>
    /// <param name="application">The running application. Only an application with XAML type information answers.</param>
    /// <param name="type">The type.</param>
    /// <returns>The information, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IXamlType? FindInProvider(object? application, Type type) =>
        (application as IXamlMetadataProvider)?.GetXamlType(type);

    /// <summary>Records a type and each type between it and the library control.</summary>
    /// <param name="type">The type.</param>
    /// <param name="libraryType">The library control that the type derives from.</param>
    internal void Add(Type type, Type libraryType)
    {
        for (var current = type; current != libraryType && current.BaseType is { } baseType; current = baseType)
        {
            if (_types.ContainsKey(current))
            {
                return;
            }

            var information = _types.GetOrAdd(current, new DerivedControlXamlType(current, baseType, _findBase));
            _names[information.FullName] = information;
        }
    }

    /// <summary>Finds the information of a recorded type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The information, or <see langword="null"/> when the type was not recorded.</returns>
    internal IXamlType? Find(Type type) => _types.TryGetValue(type, out var found) ? found : null;

    /// <summary>Finds the information of a recorded type by its name.</summary>
    /// <param name="fullName">The name.</param>
    /// <returns>The information, or <see langword="null"/> when no recorded type has the name.</returns>
    internal IXamlType? Find(string fullName) => _names.TryGetValue(fullName, out var found) ? found : null;

    /// <summary>Finds the information of a type, and records it first when it derives from a library control.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The information, or <see langword="null"/> when the type derives from no library control.</returns>
    /// <remarks>
    /// WinUI asks about a type before its first instance when code names it, for example as the target of a style,
    /// and keeps the answer. An unknown answer then holds for every later instance.
    /// </remarks>
    internal IXamlType? Describe(Type type)
    {
        if (_types.TryGetValue(type, out var found))
        {
            return found;
        }

        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (!IsLibraryControl(current))
            {
                continue;
            }

            Add(type, current);
            return Find(type);
        }

        return null;
    }

    /// <summary>Tells whether a type is a control of this library, by the namespaces that hold the controls.</summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for a control of this library.</returns>
    private static bool IsLibraryControl(Type type) =>
        (string.Equals(type.Namespace, typeof(DerivedControlTypes).Namespace, StringComparison.Ordinal)
            || string.Equals(type.Namespace, typeof(LibraryButton).Namespace, StringComparison.Ordinal))
        && typeof(DependencyObject).IsAssignableFrom(type);

    /// <summary>Asks the application for the information of a type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The information, or <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static IXamlType? FindInApplication(Type type) => FindInProvider(Microsoft.UI.Xaml.Application.Current, type);
}
