// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Text;
using Microsoft.UI.Xaml.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Creates the geometries of the app bar icons.</summary>
/// <remarks>A WinUI geometry can belong to one element only, so the path data is cached and not the geometry.</remarks>
internal static class AppBarIconGeometry
{
    /// <summary>The path data that was already decoded.</summary>
    private static readonly ConcurrentDictionary<AppBarIcons, string> PathData = new();

    /// <summary>Creates the geometry of an icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>A new geometry, or <see langword="null"/> when there is no icon.</returns>
    internal static Geometry? Create(AppBarIcons icon) =>
        icon == AppBarIcons.None ? null : (Geometry)XamlBindingHelper.ConvertValue(typeof(Geometry), GetPathData(icon));

    /// <summary>Gets the path data of an icon.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The path data of all its shapes, filled as one figure.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not an icon.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GetPathData(AppBarIcons icon) => PathData.GetOrAdd(icon, Decode);

    /// <summary>Decodes the path data of an icon from the generated table.</summary>
    /// <param name="icon">The icon.</param>
    /// <returns>The path data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not an icon.</exception>
    private static string Decode(AppBarIcons icon)
    {
        var data = AppBarIconData.Find(icon);
        return data.IsEmpty
            ? throw new ArgumentOutOfRangeException(nameof(icon), icon, "The value is not an app bar icon.")
            : Encoding.UTF8.GetString(data);
    }
}
