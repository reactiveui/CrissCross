// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Appearance;
#else
namespace CrissCross.WPF.UI.Appearance;
#endif

/// <summary>Links a Windows theme file to the system theme it selects.</summary>
/// <param name="ThemeFile">The file name, in lower case.</param>
/// <param name="Theme">The theme.</param>
internal readonly record struct ThemeFileMapping(string ThemeFile, SystemTheme Theme);
