// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>Names the Windows libraries that the imports load.</summary>
internal static class Libraries
{
    /// <summary>The Desktop Window Manager library.</summary>
    internal const string Dwmapi = "dwmapi.dll";

    /// <summary>The COM library.</summary>
    internal const string Ole32 = "ole32.dll";

    /// <summary>The window management library.</summary>
    internal const string User32 = "user32.dll";

    /// <summary>The visual styles library.</summary>
    internal const string UxTheme = "uxtheme.dll";
}
