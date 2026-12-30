// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>Gives WinUI the type information of subclasses of the library controls that no markup names, so they take the themed style.</summary>
/// <remarks>The XAML compiler adds this provider to an application that references the library.
/// An application that implements <see cref="IXamlMetadataProvider"/> by hand asks it after its other providers.</remarks>
public sealed partial class DerivedControlMetadataProvider : IXamlMetadataProvider
{
    /// <inheritdoc/>
    public IXamlType? GetXamlType(Type type)
    {
        ArgumentExceptionHelper.ThrowIfNull(type);
        return DerivedControlTypes.Shared.Describe(type);
    }

    /// <inheritdoc/>
    public IXamlType? GetXamlType(string fullName)
    {
        ArgumentExceptionHelper.ThrowIfNull(fullName);
        return DerivedControlTypes.Shared.Find(fullName);
    }

    /// <inheritdoc/>
    public XmlnsDefinition[] GetXmlnsDefinitions() => [];
}
