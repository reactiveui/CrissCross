// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>The kinds of operation a browser history sequence draws from.</summary>
internal enum BrowserStep
{
    /// <summary>Set the address to a different page.</summary>
    Load = 0,

    /// <summary>Go back.</summary>
    Back = 1,

    /// <summary>Go forward.</summary>
    Forward = 2,

    /// <summary>Reload the current page.</summary>
    Reload = 3,
}
