// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.CrissCross_WinUI_UI_Reactive_XamlTypeInfo;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.CrissCross_WinUI_UI_XamlTypeInfo;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The type information that the XAML compiler writes for the library. It exists only in a Windows build.</summary>
internal static class LibraryTypeInfo
{
    /// <summary>Makes the type information of the library.</summary>
    /// <returns>The type information.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IXamlMetadataProvider? Create() => new XamlMetaDataProvider();
}
