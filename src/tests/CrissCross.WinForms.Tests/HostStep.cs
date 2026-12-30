// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The operations applied to a host.</summary>
internal enum HostStep
{
    /// <summary>Navigate with a resolved view.</summary>
    Resolved = 0,

    /// <summary>Navigate with a resolved view and reset history.</summary>
    ResolvedReset = 1,

    /// <summary>Navigate by compile-time type.</summary>
    Typed = 2,

    /// <summary>Navigate by compile-time type and reset history.</summary>
    TypedReset = 3,

    /// <summary>Navigate by runtime type.</summary>
    Runtime = 4,

    /// <summary>Navigate by runtime type and reset history.</summary>
    RuntimeReset = 5,

    /// <summary>Request back navigation.</summary>
    Back = 6,

    /// <summary>Clear the history.</summary>
    Clear = 7,

    /// <summary>Refresh the host.</summary>
    Refresh = 8,

    /// <summary>Remove the shown control.</summary>
    Empty = 9,

    /// <summary>Change whether back navigation is enabled.</summary>
    Enable = 10,

    /// <summary>Remove or restore the view locator.</summary>
    ToggleLocator = 11,

    /// <summary>Register or unregister a view model in the service locator.</summary>
    ToggleService = 12,

    /// <summary>Dispose the host.</summary>
    Dispose = 13,
}
