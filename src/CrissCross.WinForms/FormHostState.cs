// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>The navigation host name of a form.</summary>
/// <param name="HostName">The name used to route requests, or <see langword="null"/> when there is none yet.</param>
/// <param name="IsRegistered">Whether the frame is registered as a navigation host.</param>
[System.Diagnostics.DebuggerDisplay("FormHostState: {HostName}")]
public readonly record struct FormHostState(string? HostName, bool IsRegistered);
