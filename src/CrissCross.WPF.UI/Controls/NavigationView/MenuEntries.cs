// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Fills a menu from the value of its items source.</summary>
internal static class MenuEntries
{
    /// <summary>Clears a menu and adds the entries of a source.</summary>
    /// <param name="menu">The menu.</param>
    /// <param name="source">A collection, whose items are added, a single entry, which may be text, or <see langword="null"/>.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static void Replace(IList menu, object? source) => ListContents.Replace(menu, source);
}
