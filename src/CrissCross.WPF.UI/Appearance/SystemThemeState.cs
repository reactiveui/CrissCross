// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>The values that change after start up.</summary>
/// <param name="CachedTheme">The most recent Windows theme detected from the registry.</param>
internal readonly record struct SystemThemeState(SystemTheme CachedTheme);
