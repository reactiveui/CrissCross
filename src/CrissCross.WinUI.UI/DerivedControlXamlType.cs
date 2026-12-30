// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Describes a subclass of a library control to WinUI: its name and what it derives from.</summary>
/// <param name="type">The type.</param>
/// <param name="baseType">The type it derives from.</param>
/// <param name="findBase">Finds the information of the base type.</param>
/// <remarks>Markup cannot create the type or set its members by name. A type that markup names has information from the XAML compiler.</remarks>
internal sealed partial class DerivedControlXamlType(Type type, Type baseType, Func<Type, IXamlType?> findBase) : IXamlType
{
    /// <inheritdoc/>
    public IXamlType? BaseType => findBase(baseType);

    /// <inheritdoc/>
    public IXamlType? BoxedType => null;

    /// <inheritdoc/>
    public IXamlMember? ContentProperty => BaseType?.ContentProperty;

    /// <inheritdoc/>
    public string FullName { get; } = type.FullName!;

    /// <inheritdoc/>
    public bool IsArray => false;

    /// <inheritdoc/>
    public bool IsBindable => false;

    /// <inheritdoc/>
    public bool IsCollection => false;

    /// <inheritdoc/>
    public bool IsConstructible => false;

    /// <inheritdoc/>
    public bool IsDictionary => false;

    /// <inheritdoc/>
    public bool IsMarkupExtension => false;

    /// <inheritdoc/>
    public IXamlType? ItemType => null;

    /// <inheritdoc/>
    public IXamlType? KeyType => null;

    /// <inheritdoc/>
    public Type UnderlyingType => type;

    /// <inheritdoc/>
    public object ActivateInstance() => throw new NotSupportedException($"XAML type information cannot create '{FullName}'.");

    /// <inheritdoc/>
    public void AddToMap(object instance, object key, object value) => throw new NotSupportedException($"'{FullName}' is not a dictionary.");

    /// <inheritdoc/>
    public void AddToVector(object instance, object value) => throw new NotSupportedException($"'{FullName}' is not a collection.");

    /// <inheritdoc/>
    public object CreateFromString(string value) => throw new NotSupportedException($"'{FullName}' cannot be made from text.");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IXamlMember? GetMember(string name) => BaseType?.GetMember(name);

    /// <inheritdoc/>
    public void RunInitializer()
    {
        // Only a type with a static markup registration has something to run.
    }
}
