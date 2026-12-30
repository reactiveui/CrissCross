// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
#endif

/// <summary>What is known about the theme of the operating system.</summary>
/// <param name="CachedTheme">The last detected system theme, or Unknown before the first detection.</param>
/// <param name="Watched">The platform settings whose changes are followed, or <see langword="null"/> without them.</param>
internal readonly record struct SystemThemeState(SystemTheme CachedTheme, global::Avalonia.Platform.IPlatformSettings? Watched);
