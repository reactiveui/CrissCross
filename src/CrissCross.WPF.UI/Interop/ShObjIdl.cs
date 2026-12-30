// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Interop;
#else
namespace CrissCross.WPF.UI.Interop;
#endif

/// <summary>The Windows Shell types of the taskbar.</summary>
internal static partial class ShObjIdl
{
    /// <summary>Controls how a taskbar button displays progress.</summary>
    internal enum ProgressFlag
    {
        /// <summary>No progress.</summary>
        TBPF_NOPROGRESS = 0,

        /// <summary>Progress without a known amount.</summary>
        TBPF_INDETERMINATE = 1,

        /// <summary>Normal progress.</summary>
        TBPF_NORMAL = 2,

        /// <summary>Progress stopped by an error.</summary>
        TBPF_ERROR = 4,

        /// <summary>Paused progress.</summary>
        TBPF_PAUSED = 8,
    }
}
