// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The operations applied to a form.</summary>
internal enum FormStep
{
    /// <summary>Change whether back navigation is enabled.</summary>
    Enable = 0,

    /// <summary>Change how the frame docks.</summary>
    Dock = 1,

    /// <summary>Change the host name.</summary>
    Rename = 2,

    /// <summary>Raise the load event, once.</summary>
    Load = 3,

    /// <summary>Navigate the frame to a new page.</summary>
    Visit = 4,

    /// <summary>Release unmanaged resources only.</summary>
    Release = 5,

    /// <summary>Dispose the form.</summary>
    Dispose = 6,
}
