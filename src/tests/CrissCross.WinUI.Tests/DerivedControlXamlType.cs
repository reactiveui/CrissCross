// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>
/// Describes a control derived from a WinUI control, as the XAML compiler does for one used in markup, so that the
/// loader gives it the base control's style.
/// </summary>
/// <param name="type">The derived control.</param>
/// <param name="baseType">The description of the WinUI control it derives from.</param>
internal sealed class DerivedControlXamlType(Type type, IXamlType baseType) : IXamlType
{
    /// <inheritdoc/>
    public IXamlType BaseType => baseType;

    /// <inheritdoc/>
    public IXamlType BoxedType => null!;

    /// <inheritdoc/>
    public IXamlMember ContentProperty => baseType.ContentProperty;

    /// <inheritdoc/>
    public string FullName => type.FullName!;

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
    public IXamlType ItemType => null!;

    /// <inheritdoc/>
    public IXamlType KeyType => null!;

    /// <inheritdoc/>
    public Type UnderlyingType => type;

    /// <inheritdoc/>
    public object ActivateInstance() => throw new NotSupportedException("Markup never creates this control.");

    /// <inheritdoc/>
    public void AddToMap(object instance, object key, object value) => throw new NotSupportedException("The control is no dictionary.");

    /// <inheritdoc/>
    public void AddToVector(object instance, object value) =>throw new NotSupportedException("The control is no collection.");

    /// <inheritdoc/>
    public object CreateFromString(string value) => throw new NotSupportedException("The control has no text form.");

    /// <inheritdoc/>
    public IXamlMember GetMember(string name) => null!;

    /// <inheritdoc/>
    public void RunInitializer()
    {
        // There are no static members that markup needs.
    }
}
