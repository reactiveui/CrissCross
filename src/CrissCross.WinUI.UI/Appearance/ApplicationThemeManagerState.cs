// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>The values of a <see cref="ApplicationThemeManager"/> that change.</summary>
internal readonly record struct ApplicationThemeManagerState
{
    /// <summary>Gets the last theme that was applied, or Unknown before that.</summary>
    internal ApplicationTheme CachedApplicationTheme { get; init; }
}
