// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The view model type a navigation targets.</summary>
internal enum HostPage
{
    /// <summary>A view model the locator resolves, which the service locator may also hold.</summary>
    First = 0,

    /// <summary>A second view model the locator resolves.</summary>
    Second = 1,

    /// <summary>A view model the locator has no view for.</summary>
    Unresolvable = 2,
}
