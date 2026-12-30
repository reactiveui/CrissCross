// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>The kinds of operation a navigation sequence draws from.</summary>
internal enum HostStep
{
    /// <summary>Navigate forward.</summary>
    Navigate = 0,

    /// <summary>Navigate and replace the history.</summary>
    Reset = 1,

    /// <summary>Navigate back.</summary>
    Back = 2,

    /// <summary>Clear the history.</summary>
    Clear = 3,

    /// <summary>Change whether back navigation is permitted.</summary>
    Permit = 4,

    /// <summary>Refresh the host.</summary>
    Refresh = 5,

    /// <summary>Set the host up again.</summary>
    Setup = 6,
}
