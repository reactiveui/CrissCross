// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Stands in where the XAML compiler does not run. The tests run only on Windows.</summary>
internal static class LibraryTypeInfo
{
    /// <summary>Makes no type information.</summary>
    /// <returns>Null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IXamlMetadataProvider? Create() => null;
}
