// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>What a new routed view host reports.</summary>
/// <param name="ViewLocator">The locator of the host.</param>
/// <param name="Registered">The registered locator.</param>
/// <param name="HostName">The host name.</param>
/// <param name="NavigateBackIsEnabled">The back setting.</param>
/// <param name="CanNavigateBack">The back state.</param>
[System.Diagnostics.DebuggerDisplay("HostDefaults: {ViewLocator}")]
internal readonly record struct HostDefaults(IViewLocator? ViewLocator, IViewLocator? Registered, string HostName, bool? NavigateBackIsEnabled, bool? CanNavigateBack);
