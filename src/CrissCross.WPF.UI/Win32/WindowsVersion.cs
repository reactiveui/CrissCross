// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if !NETFRAMEWORK
using System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Win32;
#else
namespace CrissCross.WPF.UI.Win32;
#endif

/// <summary>Reads the version of Windows.</summary>
internal static class WindowsVersion
{
    /// <summary>Gets the version of Windows the process runs on.</summary>
    /// <returns>The version.</returns>
    internal static Version Read() => Environment.OSVersion.Version;
}
#endif
