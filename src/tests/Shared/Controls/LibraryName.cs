// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Names the assembly of the library under test, as pack addresses need it.</summary>
internal static class LibraryName
{
    /// <summary>The assembly name.</summary>
    internal const string Value =
#if REACTIVELIST_REACTIVE
        "CrissCross.WPF.UI.Reactive";
#else
        "CrissCross.WPF.UI";
#endif
}
