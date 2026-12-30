// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Which theme dictionaries exist.</summary>
/// <param name="Default">The default theme.</param>
/// <param name="Light">The light theme.</param>
/// <param name="HighContrast">The high contrast theme.</param>
[System.Diagnostics.DebuggerDisplay("ThemeKeys: {ToString(),nq}")]
internal readonly record struct ThemeKeys(bool Default, bool Light, bool HighContrast);
