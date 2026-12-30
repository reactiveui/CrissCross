// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Markup;
#else
namespace CrissCross.WinUI.UI.Markup;
#endif

/// <summary>The values of a <see cref="ThemesDictionary"/> that change.</summary>
internal readonly record struct ThemesDictionaryState
{
    /// <summary>Gets the theme this dictionary was asked for.</summary>
    internal ApplicationTheme Theme { get; init; }
}
