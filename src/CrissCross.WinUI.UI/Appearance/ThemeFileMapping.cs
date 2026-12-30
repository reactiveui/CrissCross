// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>A theme file of Windows and the theme that it stands for.</summary>
/// <param name="ThemeFile">The name of the theme file.</param>
/// <param name="Theme">The theme.</param>
internal readonly record struct ThemeFileMapping(string ThemeFile, SystemTheme Theme);
