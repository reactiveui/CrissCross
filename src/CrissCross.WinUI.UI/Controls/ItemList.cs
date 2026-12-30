// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Copies models into a list that WinUI can read in a Native AOT application.</summary>
/// <remarks>
/// WinUI reads an items source through code that is generated for each collection type, and there is none for the
/// collections of the platform-neutral models.
/// </remarks>
internal static class ItemList
{
    /// <summary>Copies the models.</summary>
    /// <param name="items">The models.</param>
    /// <returns>The list, or <see langword="null"/> when there are no models to copy from.</returns>
    internal static List<object>? Create(IEnumerable<object>? items) => items is null ? null : [.. items];
}
